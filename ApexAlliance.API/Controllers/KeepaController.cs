using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using ApexAlliance.Keepa;
using ApexAlliance.Keepa.Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/{controller}")]
    public class KeepaController : ControllerBase
    {
        public ApiErrorsDb ApiErrorsDb { get; }
        public ReferenceDb ReferenceDb { get; }

        public KeepaController(ApiErrorsDb apiErrorsDb, ReferenceDb referenceDb)
        {
            ApiErrorsDb = apiErrorsDb;
            ReferenceDb = referenceDb;
        }

        [HttpPost("ParseProducts")]
        public async Task<ActionResult> ParseProducts(KeepaParseProductsModel model)
        {
            try
            {
                var preparedDataForInsert = KeepaProductsHelper.GetProductsToInsert(model);
                if(preparedDataForInsert.Products.Count() > 0 || preparedDataForInsert.FbtItems.Count() > 0)
                {
                    await ReferenceDb.Connection.OpenAsync();
                }

                if(preparedDataForInsert.Products.Count() > 0)
                {
                    await new KeepaProductDbModel(ReferenceDb).BulkInsertAsync(preparedDataForInsert.Products);
                }

                if (preparedDataForInsert.FbtItems.Count() > 0)
                {
                    await new KeepaProductFrequentlyBoughtTogether(ReferenceDb).BulkInsertAsync(preparedDataForInsert.FbtItems);
                }

                if (preparedDataForInsert.Promotions.Count() > 0)
                {
                    await new KeepaProductPromotionDbModel(ReferenceDb).BulkInsertAsync(preparedDataForInsert.Promotions);
                }

                if (preparedDataForInsert.Variations.Count() > 0)
                {
                    await new KeepaProductVariationDbModel(ReferenceDb).BulkInsertAsync(preparedDataForInsert.Variations);
                }

                if (preparedDataForInsert.EanList.Count() > 0)
                {
                    await new KeepaProductEanListDbModel(ReferenceDb).BulkInsertAsync(preparedDataForInsert.EanList);
                }

                if (preparedDataForInsert.UpcList.Count() > 0)
                {
                    await new KeepaProductUpcListDbModel(ReferenceDb).BulkInsertAsync(preparedDataForInsert.UpcList);
                }

                return Ok();
            }
            catch(Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(KeepaController),
                    action_name = nameof(ParseProducts),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
