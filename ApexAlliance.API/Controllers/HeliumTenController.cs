using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using ApexAlliance.HeliumTen;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class HeliumTenController : ControllerBase
    {
        public HeliumTenDb HeliutmTenDb { get; set; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public HeliumTenController(HeliumTenDb heliutmTenDb, ApiErrorsDb apiErrorsDb)
        {
            HeliutmTenDb = heliutmTenDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("GetKeywordTrackerData")]
        public async Task<bool> GetKeywordTrackerData([FromBody] KeywordTrackerPostModel model)
        {
            try
            {
                var client = new RestClient("https://members.helium10.com/keyword-tracker/export?accountId=1494052514");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Cookie", model.Cookie);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddHeader("x-csrf-token", model.Csrf);
                request.AddParameter("dateStart", model.DateStart);
                request.AddParameter("dateEnd", model.DateEnd);
                request.AddParameter("asin", model.Asin);
                request.AddParameter("filters", "{\"star\":[],\"phrase\":\"\"}");
                request.AddParameter("productId", model.ProductId);
                IRestResponse response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var csv = response.Content;
                    var lines = csv.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Skip(1);
                    var data = new List<KeywordTracker>();
                    foreach (var line in lines)
                    {
                        var values = new List<string>();
                        line.Split("\",\"").ToList().ForEach(x => values.Add(x.Trim('"')));

                        var newRow = new KeywordTracker();
                        newRow.asin = values[1];
                        newRow.keyword_sales = values[2].StartsWith("-") ? (int?)null : int.Parse(values[2]);
                        newRow.keyword = values[3];
                        newRow.market = values[4];
                        newRow.mo_volume = values[5].StartsWith("-") ? (int?)null : int.Parse(values[5]);
                        newRow.organic_rank = values[6].StartsWith(">") ? (int?)null : int.Parse(values[6]);
                        newRow.sponsored_position = values[7].StartsWith("-") ? (int?)null : int.Parse(values[7]);
                        newRow.date_added = values[8];

                        data.Add(newRow);
                    }

                    if(data.Count() > 0)
                    {
                        await HeliutmTenDb.Connection.OpenAsync();
                        var kw = new KeywordTracker();
                        kw.Db = HeliutmTenDb;
                        await kw.BulkInsertAsync(data);
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(HeliumTenController),
                    action_name = nameof(GetKeywordTrackerData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return false;
            }
        }

        [HttpPost("ParseAndSaveAmazonChoiceKeywords")]
        public async Task<ActionResult> GetAndSaveAmazonChoiceKeywords([FromBody] ParseAmazonChoiceKeywordsPostModel model)
        {
            if(string.IsNullOrEmpty(model.Asin) || string.IsNullOrEmpty(model.BearerToken))
            {
                return BadRequest();
            }

            var searchId = GetCerebroSearchId(model.BearerToken, model.Asin);

            if(searchId == null)
            {
                return BadRequest();
            }

            var keywords = GetAmazonChoiceKeywords(model.BearerToken, searchId);

            if(keywords == null)
            {
                return BadRequest();
            }

            try
            {
                if(keywords.Count() > 0)
                {
                    var keywordsToInsert = keywords.Select(x => new AmazonChoiceKeyword()
                    {
                        keyword_phrase = x.phrase,
                        organic_rank = x.organicPosition,
                        search_volume = x.impressionExact30,
                        title_density = x.exactTitleMatchProductsCount,
                        asin = x.currentAsin
                    }).ToList();

                    await HeliutmTenDb.Connection.OpenAsync();
                    var ackw = new AmazonChoiceKeyword();
                    ackw.Db = HeliutmTenDb;
                    await ackw.BulkInsertAsync(keywordsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(HeliumTenController),
                    action_name = nameof(GetAndSaveAmazonChoiceKeywords),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        public string GetCerebroSearchId(string bearerToken, string asin)
        {
            var client = new RestClient("https://research-tools.helium10.com/api/cerebro/v1/amazon/search/single?accountId=1494052514");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("authorization", bearerToken);
            request.AddHeader("content-type", "application/json");
            var body = @"{""marketplace"":""ATVPDKIKX0DER"",""productId"":""" + asin + @""",""adminSearch"":false,""exactProduct"":false}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            if(response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                SearchResponse res = JsonConvert.DeserializeObject<SearchResponse>(response.Content);
                string searchId = res.data.id.ToString();
                return searchId;
            }
            else
            {
                return null;
            }
        }

        public List<CerebroResultsResponseTableData> GetAmazonChoiceKeywords(string bearerToken, string searchId)
        {
            List<CerebroResultsResponseTableData> keywords = new List<CerebroResultsResponseTableData>();

            bool allPagesParsed = false;
            int pageToParse = 1;

            while(allPagesParsed == false)
            {
                var client = new RestClient("https://research-tools.helium10.com/api/cerebro/v1/amazon/search/single/" + searchId + "/data?accountId=1494052514&amazonOnly%5B%5D=1&include-all=0&include-any=1&page=" + pageToParse.ToString() + "&per_page=50&sort=default");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/json");
                request.AddHeader("authorization", bearerToken);
                IRestResponse response = client.Execute(request);

                if(response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    keywords = null;
                    break;
                }

                CerebroResultsResponse res = JsonConvert.DeserializeObject<CerebroResultsResponse>(response.Content);

                keywords.AddRange(res.data.tableData);

                if (res.meta.current_page == res.meta.last_page)
                {
                    allPagesParsed = true;
                }
                else
                {
                    pageToParse = res.meta.current_page.Value + 1;
                }
            }

            return keywords;
        }
    }

    public class KeywordTrackerPostModel
    {
        public string Cookie { get; set; }
        public string Csrf { get; set; }
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public string Asin { get; set; }
        public string ProductId { get; set; }
    }

    public class SearchResponse
    {
        public SearchResponseData data { get; set; }
    }

    public class SearchResponseData
    {
        public long id { get; set; }
    }

    public class CerebroResultsResponse
    {
        public CerebroResultsResponseData data { get; set; }
        public CerebroResultsResponseMeta meta { get; set; }
    }

    public class CerebroResultsResponseData
    {
        public List<CerebroResultsResponseTableData> tableData { get; set; }
    }

    public class CerebroResultsResponseMeta
    {
        public int? current_page { get; set; }
        public int? last_page { get; set; }
        public int? from { get; set; }
        public int? per_page { get; set; }
        public int? to { get; set; }
        public int? total { get; set; }
    }

    public class CerebroResultsResponseTableData
    {
        public string phrase { get; set; }
        public string amazonChoice { get; set; }
        public string currentAsin { get; set; }
        public int? impressionExact30 { get; set; }
        public int? exactTitleMatchProductsCount { get; set; }
        public int? organicPosition { get; set; }
    }

    public class ParseAmazonChoiceKeywordsPostModel
    {
        public string BearerToken { get; set; }
        public string Asin { get; set; }
    }
}