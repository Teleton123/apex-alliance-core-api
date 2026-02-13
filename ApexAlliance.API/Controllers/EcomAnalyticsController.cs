using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using ApexAlliance.API.Attributes;
using ApexAlliance.EcomAnalytics;
using ApexAlliance.EcomAnalytics.Helpers;
using ApexAlliance.DBs;
using ApexAlliance.Errors;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/{controller}")]
    public class EcomAnalyticsController : ControllerBase
    {
        public EcomAnalyticsDb EcomAnalyticsDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public EcomAnalyticsController(EcomAnalyticsDb ecomAnalyticsDb, ApiErrorsDb apiErrorsDb)
        {
            EcomAnalyticsDb = ecomAnalyticsDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("ParseAndSaveKeywordTrendData")]
        public async Task<ActionResult> ParseAndSaveKeywordTrendData(ParseAndSaveKeywordTrendDataModel model)
        {
            try
            {
                await EcomAnalyticsDb.Connection.OpenAsync();
                var accessToken = LoginHelpers.LoginAndGetToken(model.Username, model.Password);
                var keywordTrendDataToInsert = new List<KeywordTrend>();
                var keywordTrendWeeklyDataToInsert = new List<KeywordTrendWeekly>();

                foreach (var keyword in model.Keywords)
                {
                    var client = new RestClient("https://api.datarova.com/records/record?keyword=" + HttpUtility.UrlPathEncode(keyword.Keyword) + "&startDate=2022-01-01&endDate=2022-10-29&rangeType=weekly");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.GET);
                    request.AddHeader("authorization", "Bearer " + accessToken);
                    IRestResponse response = client.Execute(request);
                    var keywordTrendResponse = JsonConvert.DeserializeObject<KeywordTrendDataResponse>(response.Content);

                    if (keywordTrendResponse != null && keywordTrendResponse.data != null && keywordTrendResponse.data.arr_dates.Count() > 0)
                    {
                        for (int i = 0; i < keywordTrendResponse.data.arr_dates.Count(); i++)
                        {
                            keywordTrendDataToInsert.Add(new KeywordTrend()
                            {
                                date = keywordTrendResponse.data.arr_dates.ElementAt(i),
                                clicks = keywordTrendResponse.data.arr_clicks.ElementAt(i),
                                sales = keywordTrendResponse.data.arr_sales.ElementAt(i),
                                keyword = keyword.Keyword,
                                asin = keyword.Asin
                            });
                        }
                    }

                    if (keywordTrendResponse != null && keywordTrendResponse.data != null && keywordTrendResponse.data.tableData != null && keywordTrendResponse.data.tableData.Count() > 0)
                    {
                        keywordTrendResponse.data.tableData.ForEach((weeklyItem) =>
                        {
                            string start_date_of_week = weeklyItem.date;
                            string end_date_of_week = DateTime.Parse(weeklyItem.date).AddDays(6).ToString("yyyy-MM-dd");
                            int total_clicks = weeklyItem.total_clicks != null ? (int)weeklyItem.total_clicks : 0;
                            int total_sales = weeklyItem.total_conversions != null ? (int)weeklyItem.total_conversions : 0;
                            int asin_1_clicks = weeklyItem.asin_1_clicks != null ? (int)weeklyItem.asin_1_clicks : 0;
                            int asin_1_sales = weeklyItem.asin_1_conversions != null ? (int)weeklyItem.asin_1_conversions : 0;
                            int asin_2_clicks = weeklyItem.asin_2_clicks != null ? (int)weeklyItem.asin_2_clicks : 0;
                            int asin_2_sales = weeklyItem.asin_2_conversions != null ? (int)weeklyItem.asin_2_conversions : 0;
                            int asin_3_clicks = weeklyItem.asin_3_clicks != null ? (int)weeklyItem.asin_3_clicks : 0;
                            int asin_3_sales = weeklyItem.asin_3_conversions != null ? (int)weeklyItem.asin_3_conversions : 0;

                            decimal total_conversion = 0;
                            if(total_clicks > 0)
                            {
                                total_conversion = (decimal)total_sales / (decimal)total_clicks * 100m;
                            }
                            
                            decimal asin_1_conversion = 0;
                            if(asin_1_clicks > 0)
                            {
                                asin_1_conversion = (decimal)asin_1_sales / (decimal)asin_1_clicks * 100m;
                            }

                            decimal asin_2_conversion = 0;
                            if(asin_2_clicks > 0)
                            {
                                asin_2_conversion = (decimal)asin_2_sales / (decimal)asin_2_clicks * 100m;
                            }

                            decimal asin_3_conversion = 0;
                            if(asin_3_clicks > 0)
                            {
                                asin_3_conversion = (decimal)asin_3_sales / (decimal)asin_3_clicks * 100m;
                            }

                            keywordTrendWeeklyDataToInsert.Add(new KeywordTrendWeekly()
                            {
                                start_date_of_week = start_date_of_week,
                                end_date_of_week = end_date_of_week,
                                keyword = keyword.Keyword,
                                total_clicks = total_clicks,
                                total_sales = total_sales,
                                total_conversion = total_conversion,
                                asin_1 = weeklyItem.asin_1  != null ? weeklyItem.asin_1 : "",
                                asin_1_clicks = asin_1_clicks,
                                asin_1_sales = asin_1_sales,
                                asin_1_conversion = asin_1_conversion,
                                asin_2 = weeklyItem.asin_2 != null ? weeklyItem.asin_2 : "",
                                asin_2_clicks = asin_2_clicks,
                                asin_2_sales = asin_2_sales,
                                asin_2_conversion = asin_2_conversion,
                                asin_3 = weeklyItem.asin_3 != null ? weeklyItem.asin_3 : "",
                                asin_3_clicks = asin_3_clicks,
                                asin_3_sales = asin_3_sales,
                                asin_3_conversion = asin_3_conversion,
                                asin = keyword.Asin
                            });
                        });
                    }
                }

                if (keywordTrendDataToInsert.Count() > 0)
                {
                    await new KeywordTrend(EcomAnalyticsDb).BulkInserOrDuplicateKeyUpdateAsync(keywordTrendDataToInsert);
                }

                if (keywordTrendWeeklyDataToInsert.Count() > 0)
                {
                    await new KeywordTrendWeekly(EcomAnalyticsDb).BulkInserOrDuplicateKeyUpdateAsync(keywordTrendWeeklyDataToInsert);
                }

                var lastDatesInDatabase = new KeywordTrendQuery(EcomAnalyticsDb).GetLastDatesInDatabase();

                return Ok(lastDatesInDatabase);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(EcomAnalyticsController),
                    action_name = nameof(ParseAndSaveKeywordTrendData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
