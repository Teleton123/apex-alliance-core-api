using ApexAlliance.Amazon.Profile;
using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/[controller]")]
    public class AmazonProfileController : ControllerBase
    {
        public TccDb TccDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public AmazonProfileController(TccDb tccDb, ApiErrorsDb apiErrorsDb)
        {
            TccDb = tccDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                await TccDb.Connection.OpenAsync();
                var query = new AmazonProfileQuery(TccDb);
                var result = await query.GetAll();
                return new OkObjectResult(result);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonProfileController),
                    action_name = nameof(GetAll),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}