using ApexAlliance.Amazon.Feedback;
using ApexAlliance.Amazon.Feedback.DTOs;
using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using Microsoft.AspNetCore.Mvc;
using Nancy.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        public BizrepDb BizrepDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public FeedbackController(BizrepDb bizrepDb, ApiErrorsDb apiErrorsDb)
        {
            BizrepDb = bizrepDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("BulkInsert")]
        public async Task<IActionResult> BulkInsert([FromBody]BulkInsertFeedbackDto body)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<FeedbackDto> data = js.Deserialize<FeedbackDto[]>(body.Data).ToList();
                List<Feedback> dataToInsert = new List<Feedback>();
                data.ForEach((item) =>
                {
                    var addedDate = DateTime.Now;
                    dataToInsert.Add(new Feedback
                    {
                        added_on = addedDate,
                        user_id = item.UserId.ToString(),
                        response_comments = item.ResponseComments,
                        comments = item.Comments,
                        date = item.Date,
                        order_id = item.OrderId,
                        rating = item.Rating
                    });
                });

                if (dataToInsert.Count() > 0)
                {
                    await BizrepDb.Connection.OpenAsync();
                    var feedback = new Feedback();
                    feedback.Db = BizrepDb;
                    await feedback.DeleteFeedbackData(dataToInsert.First().user_id);
                    await feedback.BulkInsertAsync(dataToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(FeedbackController),
                    action_name = nameof(BulkInsert),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}