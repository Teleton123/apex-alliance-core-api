using ApexAlliance.API.Attributes;
using ApexAlliance.CogsBySubShipment;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/{controller}")]
    public class CogsBySubShipmentController : ControllerBase
    {
        public ApiErrorsDb ApiErrorsDb { get; }
        public ReferenceDb ReferenceDb { get; }

        public CogsBySubShipmentController(ApiErrorsDb apiErrorsDb, ReferenceDb referenceDb)
        {
            ApiErrorsDb = apiErrorsDb;
            ReferenceDb = referenceDb;
        }

        [HttpPost("BulkInsert")]
        public async Task<ActionResult> BulkInsert(BulkInsertModel model)
        {
            try
            {
                if(model != null && model.DataToInsert != null && model.DataToInsert.Count() > 0)
                {
                    await ReferenceDb.Connection.OpenAsync();
                    await new CogsBySubShipment.CogsBySubShipment(ReferenceDb).BulkInserOrDuplicateKeyUpdateAsync(model.DataToInsert);
                }

                return Ok();
            }
            catch(Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(CogsBySubShipmentController),
                    action_name = nameof(BulkInsert),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
