using ApexAlliance.API.Attributes;
using ApexAlliance.BrandAnalytics;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/[controller]")]
    public class BrandAnalyticsController : ControllerBase
    {
        public ReferenceDb ReferenceDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public BrandAnalyticsController(ReferenceDb referenceDb, ApiErrorsDb apiErrorsDb)
        {
            ReferenceDb = referenceDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("ParseAndSaveBaWeeklyData")]
        public async Task<ActionResult> ParseAndSaveWeeklyData([FromBody] ParseAndSaveBaWeeklyDataModel model)
        {
            try
            {
                if (!model.Year.HasValue)
                {
                    model.Year = DateTime.Now.Year;
                }

                if (!model.WeekNumber.HasValue)
                {
                    DateTime dateTime = DateTime.Now.AddDays(-7);
                    model.WeekNumber = ISOWeek.GetWeekOfYear(dateTime);
                }

                var dateForCalculation = FirstDateOfWeekISO8601(model.Year.Value, model.WeekNumber.Value);
                DateTime startDateOfWeek = dateForCalculation.AddDays(-1);
                DateTime endDateOfWeek = dateForCalculation.AddDays(5);
                string endDateOfweekString = endDateOfWeek.ToString("yyyy-MM-dd");

                List<BaWeeklyData> dataToInsert = new List<BaWeeklyData>();
                List<ReportsV2Row> allRows = new List<ReportsV2Row>();

                bool tryToGetReponse;

                foreach (var asin in model.ASINs)
                {
                    tryToGetReponse = true;

                    while (tryToGetReponse)
                    {
                        Thread.Sleep(3000);

                        //Get first page data
                        var firstPageRes = GetFirstPageData(model, asin, endDateOfweekString);
                        if (firstPageRes.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            var errorMessage = "Error while getting data for PageNumber: 1, ASIN: " + asin
                                                + ", WeekNumber: " + model.WeekNumber.ToString()
                                                + " and Year: " + model.Year.ToString() + "."
                                                + " StatusCode: " + firstPageRes.StatusCode.ToString() + ".";
                            if (!string.IsNullOrEmpty(firstPageRes.ErrorMessage))
                            {
                                errorMessage += " ErrorMessage: " + firstPageRes.ErrorMessage + ".";
                            }

                            throw new Exception(errorMessage);
                        }

                        BaWeeklyDataResponse firstPageResponse = JsonConvert.DeserializeObject<BaWeeklyDataResponse>(firstPageRes.Content);

                        if (firstPageResponse != null)
                        {
                            if (firstPageResponse.reports.Count() > 0)
                            {
                                var reports = firstPageResponse.reports.First();
                                var pageNumber = reports.page_number;
                                var pageSize = reports.page_size;
                                var totalItems = reports.total_items;
                                var rows = reports.rows;
                                var totalPages = (int)Math.Ceiling((float)totalItems / (float)pageSize);

                                if (totalItems == 0)
                                {
                                    tryToGetReponse = false;
                                    continue;
                                }

                                allRows.AddRange(rows);

                                pageNumber++;

                                while (pageNumber <= totalPages)
                                {
                                    Thread.Sleep(3000);

                                    //Get next page data
                                    var nextPageRes = GetNextPageData(model, asin, endDateOfweekString, pageNumber);
                                    if (nextPageRes.StatusCode != System.Net.HttpStatusCode.OK)
                                    {
                                        var errorMessage = "Error while getting data for PageNumber: " + pageNumber.ToString()
                                                            + ", ASIN: " + asin
                                                            + ", WeekNumber: " + model.WeekNumber.ToString()
                                                            + " and Year: " + model.Year.ToString() + "."
                                                            + " StatusCode: " + nextPageRes.StatusCode.ToString() + ".";
                                        if (!string.IsNullOrEmpty(nextPageRes.ErrorMessage))
                                        {
                                            errorMessage += " ErrorMessage: " + nextPageRes.ErrorMessage + ".";
                                        }

                                        throw new Exception(errorMessage);
                                    }

                                    BaWeeklyDataResponse nextPageResponse = JsonConvert.DeserializeObject<BaWeeklyDataResponse>(nextPageRes.Content);

                                    if (nextPageResponse.reports.Count() > 0)
                                    {
                                        var rows1 = nextPageResponse.reports.First().rows;
                                        allRows.AddRange(rows1);
                                    }

                                    pageNumber++;
                                }
                            }

                            foreach (var row in allRows)
                            {
                                dataToInsert.Add(new BaWeeklyData()
                                {
                                    asin = asin,
                                    end_date_of_week = endDateOfWeek,
                                    cart_adds = row.cart_adds == "-" ? (int?)null : int.Parse(row.cart_adds),
                                    cart_add_rate_percentage = row.cart_add_rate == "-" ? (float?)null : float.Parse(row.cart_add_rate),
                                    clicks = row.clicks == "-" ? (int?)null : int.Parse(row.clicks),
                                    click_rate_percentage = row.click_rate == "-" ? (float?)null : float.Parse(row.click_rate),
                                    count_cart_adds = row.count_cart_adds == "-" ? (int?)null : int.Parse(row.count_cart_adds),
                                    count_clicks = row.count_clicks == "-" ? (int?)null : int.Parse(row.count_clicks),
                                    count_impressions = row.count_impressions == "-" ? (int?)null : int.Parse(row.count_impressions),
                                    count_purchases = row.count_purchases == "-" ? (int?)null : int.Parse(row.count_purchases),
                                    impressions = row.impressions == "-" ? (int?)null : int.Parse(row.impressions),
                                    purchases = row.purchases == "-" ? (int?)null : int.Parse(row.purchases),
                                    purchase_rate_percentage = row.purchase_rate == "-" ? (float?)null : float.Parse(row.purchase_rate),
                                    query = row.query,
                                    query_rank = row.query_rank == "-" ? (int?)null : int.Parse(row.query_rank),
                                    query_volume = row.query_volume == "-" ? (int?)null : int.Parse(row.query_volume),
                                    share_cart_adds_percentage = row.share_cart_adds == "-" ? (float?)null : float.Parse(row.share_cart_adds),
                                    share_clicks_percentage = row.share_clicks == "-" ? (float?)null : float.Parse(row.share_clicks),
                                    share_impressions_percentage = row.share_impressions == "-" ? (float?)null : float.Parse(row.share_impressions),
                                    share_purchases_percentage = row.share_purchases == "-" ? (float?)null : float.Parse(row.share_purchases),
                                    week_number = model.WeekNumber.Value.ToString(),
                                    year = model.Year.Value.ToString()
                                });
                            }

                            allRows = new List<ReportsV2Row>();

                            tryToGetReponse = false;
                        }
                        else
                        {
                            model.WeekNumber = model.WeekNumber - 1;
                            dateForCalculation = FirstDateOfWeekISO8601(model.Year.Value, model.WeekNumber.Value);
                            startDateOfWeek = dateForCalculation.AddDays(-1);
                            endDateOfWeek = dateForCalculation.AddDays(5);
                            endDateOfweekString = endDateOfWeek.ToString("yyyy-MM-dd");
                            tryToGetReponse = true;
                        }
                    }
                }

                if (dataToInsert.Count() > 0)
                {
                    await ReferenceDb.Connection.OpenAsync();
                    var baWeeklyData = new BaWeeklyData();
                    baWeeklyData.Db = ReferenceDb;
                    await baWeeklyData.BulkInserOrDuplicateKeyUpdateAsync(dataToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(BrandAnalyticsController),
                    action_name = nameof(ParseAndSaveWeeklyData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        public static DateTime FirstDateOfWeekISO8601(int year, int weekOfYear)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;

            DateTime firstThursday = jan1.AddDays(daysOffset);
            var cal = CultureInfo.CurrentCulture.Calendar;
            int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            var weekNum = weekOfYear;
            if (firstWeek == 1)
            {
                weekNum -= 1;
            }

            var result = firstThursday.AddDays(weekNum * 7);

            return result.AddDays(-3);
        }

        private static IRestResponse GetFirstPageData(ParseAndSaveBaWeeklyDataModel model, string asin, string endDateOfweekString)
        {
            var client = new RestClient("https://sellercentral.amazon.com/api/brand-analytics/v1/dashboard/query-performance/reports");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("accept", "application/json");
            request.AddHeader("cookie", model.Cookie);
            request.AddHeader("Content-Type", "application/json");
            var body = @"{
            " + "\n" +
                        @"    ""viewId"":""query-performance-asin-view"",
            " + "\n" +
                        @"    ""filterSelections"":
            " + "\n" +
                        @"    [
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""id"":""asin"",
            " + "\n" +
                        @"            ""value"":""" + asin + @""",
            " + "\n" +
                        @"            ""valueType"":""ASIN""
            " + "\n" +
                        @"        },
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""id"":""reporting-range"",
            " + "\n" +
                        @"            ""value"":""weekly"",
            " + "\n" +
                        @"            ""valueType"":null
            " + "\n" +
                        @"        },
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""id"":""weekly-week"",
            " + "\n" +
                        @"            ""value"":""" + endDateOfweekString + @""",
            " + "\n" +
                        @"            ""valueType"":""weekly""
            " + "\n" +
                        @"        }
            " + "\n" +
                        @"    ]
            " + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            return response;
        }

        private static IRestResponse GetNextPageData(ParseAndSaveBaWeeklyDataModel model, string asin, string endDateOfweekString, int pageNumber)
        {
            var client = new RestClient("https://sellercentral.amazon.com/api/brand-analytics/v1/dashboard/query-performance/reports");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("accept", "application/json");
            request.AddHeader("cookie", model.Cookie);
            request.AddHeader("Content-Type", "application/json");
            var body = @"{
            " + "\n" +
                        @"    ""viewId"":""query-performance-asin-view"",
            " + "\n" +
                        @"    ""filterSelections"":
            " + "\n" +
                        @"    [
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""id"":""asin"",
            " + "\n" +
                        @"            ""value"":""" + asin + @""",
            " + "\n" +
                        @"            ""valueType"":""ASIN""
            " + "\n" +
                        @"        },
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""id"":""reporting-range"",
            " + "\n" +
                        @"            ""value"":""weekly"",
            " + "\n" +
                        @"            ""valueType"":null
            " + "\n" +
                        @"        },
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""id"":""weekly-week"",
            " + "\n" +
                        @"            ""value"":""" + endDateOfweekString + @""",
            " + "\n" +
                        @"            ""valueType"":""weekly""
            " + "\n" +
                        @"        }
            " + "\n" +
                        @"    ],
            " + "\n" +
                        @"    ""reportOperations"":
            " + "\n" +
                        @"    [
            " + "\n" +
                        @"        {
            " + "\n" +
                        @"            ""reportId"":""query-performance-asin-report-table"",
            " + "\n" +
                        @"            ""reportType"":""TABLE"",
            " + "\n" +
                        @"            ""pageNumber"":" + pageNumber.ToString() + @",
            " + "\n" +
                        @"            ""pageSize"":25,
            " + "\n" +
                        @"            ""sortByColumnId"":""qp-asin-query-rank"",
            " + "\n" +
                        @"            ""ascending"":true
            " + "\n" +
                        @"        }
            " + "\n" +
                        @"    ]
            " + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
