using ApexAlliance.API.Attributes;
using ApexAlliance.BusinessReport;
using ApexAlliance.BusinessReport.DTOs;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using Microsoft.AspNetCore.Mvc;
using Nancy.Json;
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
    public class BusinessReportController : ControllerBase
    {
        public BizrepDb BizrepDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public BusinessReportController(BizrepDb bizrepDb, ApiErrorsDb apiErrorsDb)
        {
            BizrepDb = bizrepDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpGet("{userId}/LastInsertedReportDate")]
        public async Task<IActionResult> GetReviewsInfo(int userId)
        {
            try
            {
                await BizrepDb.Connection.OpenAsync();
                var query = new BusinessReportQuery(BizrepDb);
                var result = await query.GetLastInsertedReportDateByUserId(userId);
                return new OkObjectResult(result);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(BusinessReportController),
                    action_name = nameof(GetReviewsInfo),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("BulkInsert")]
        public async Task<IActionResult> BulkInsert([FromBody]BulkInsertBusinessReportDto body)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<BusinessReportDto> data = js.Deserialize<BusinessReportDto[]>(body.Data).ToList();
                List<ApexAlliance.BusinessReport.BusinessReport> dataToInsert = new List<ApexAlliance.BusinessReport.BusinessReport>();
                data.ForEach((item) =>
                {
                    var addedDate = DateTime.Now;
                    var splittedTime = item.Time.Split("-");
                    dataToInsert.Add(new ApexAlliance.BusinessReport.BusinessReport
                    {
                        added_date = addedDate,
                        buy_box_percentage = item.BuyBoxPercentage,
                        child_asin = item.ChildAsin,
                        ordered_product_sales = item.OrderedProductSales,
                        ordered_product_sales_b2b = item.OrderedProductSalesB2B,
                        page_views = item.PageViews,
                        page_views_percentage = item.PageViewsPercentage,
                        parent_asin = item.ParentAsin,
                        sessions = item.Sessions,
                        session_percentage = item.SessionPercentage,
                        time = new DateTime(int.Parse(splittedTime[0]), int.Parse(splittedTime[1]), int.Parse(splittedTime[2])),
                        title = item.Title,
                        total_order_items = item.TotalOrderItems,
                        total_order_items_b2b = item.TotalOrderItemsB2B,
                        units_ordered = item.UnitsOrdered,
                        units_ordered_b2b = item.UnitsOrderedB2B,
                        unit_session_percentage = item.UnitSessionPercentage,
                        unit_session_percentage_b2b = item.UnitSessionPercentageB2B,
                        user_id = item.UserId
                    });
                });

                if (dataToInsert.Count() > 0)
                {
                    await BizrepDb.Connection.OpenAsync();
                    var report = new ApexAlliance.BusinessReport.BusinessReport();
                    report.Db = BizrepDb;
                    await report.BulkInsertAsync(dataToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(BusinessReportController),
                    action_name = nameof(BulkInsert),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("BulkInsertOrDuplicateKeyUpdate")]
        public async Task<IActionResult> BulkInsertOrDuplicateKeyUpdate([FromBody] BulkInsertBusinessReportDto body)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<BusinessReportDto> data = js.Deserialize<BusinessReportDto[]>(body.Data).ToList();
                List<ApexAlliance.BusinessReport.BusinessReport> dataToInsert = new List<ApexAlliance.BusinessReport.BusinessReport>();
                data.ForEach((item) =>
                {
                    var addedDate = DateTime.Now;
                    var splittedTime = item.Time.Split("-");
                    dataToInsert.Add(new ApexAlliance.BusinessReport.BusinessReport
                    {
                        added_date = addedDate,
                        buy_box_percentage = item.BuyBoxPercentage,
                        child_asin = item.ChildAsin,
                        ordered_product_sales = item.OrderedProductSales,
                        ordered_product_sales_b2b = item.OrderedProductSalesB2B,
                        page_views = item.PageViews,
                        page_views_percentage = item.PageViewsPercentage,
                        parent_asin = item.ParentAsin,
                        sessions = item.Sessions,
                        session_percentage = item.SessionPercentage,
                        time = new DateTime(int.Parse(splittedTime[0]), int.Parse(splittedTime[1]), int.Parse(splittedTime[2])),
                        title = item.Title,
                        total_order_items = item.TotalOrderItems,
                        total_order_items_b2b = item.TotalOrderItemsB2B,
                        units_ordered = item.UnitsOrdered,
                        units_ordered_b2b = item.UnitsOrderedB2B,
                        unit_session_percentage = item.UnitSessionPercentage,
                        unit_session_percentage_b2b = item.UnitSessionPercentageB2B,
                        user_id = item.UserId
                    });
                });

                if (dataToInsert.Count() > 0)
                {
                    await BizrepDb.Connection.OpenAsync();
                    var report = new ApexAlliance.BusinessReport.BusinessReport();
                    report.Db = BizrepDb;
                    await report.BulkInsertOrDuplicateKeyUpdateAsync(dataToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(BusinessReportController),
                    action_name = nameof(BulkInsertOrDuplicateKeyUpdate),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("DeleteDataForLastWeek")]
        public async Task<IActionResult> DeleteDataForLastWeek()
        {
            try
            {
                await BizrepDb.Connection.OpenAsync();
                var report = new ApexAlliance.BusinessReport.BusinessReport();
                report.Db = BizrepDb;
                await report.DeleteDataForLastWeekAsync();
                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(BusinessReportController),
                    action_name = nameof(DeleteDataForLastWeek),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("GetReportData")]
        public async Task<string> GetReportData([FromBody]GetReportDataDto body)
        {
            try
            {
                var client = new RestClient(body.Url);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                IRestResponse response = client.Execute(request);
                return response.Content;
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(BusinessReportController),
                    action_name = nameof(GetReportData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return e.Message;
            }
        }
    }
}