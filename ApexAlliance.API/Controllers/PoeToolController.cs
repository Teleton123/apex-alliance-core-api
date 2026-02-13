using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using RestSharp;
using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PoeToolController : ControllerBase
    {
        public ApiErrorsDb ApiErrorsDb { get; }

        public PoeToolController(ApiErrorsDb apiErrorsDb)
        {
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("GetData")]
        public async Task<string> GetData([FromBody]PoeToolGetDataModel model)
        {
            try
            {
                var client = new RestClient("https://sellercentral.amazon.com/ox-api/graphql");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Cookie", model.Cookie);
                request.AddHeader("Content-Type", "text/plain");
                var body = @"{""operationName"":""getNiche"",""variables"":{""nicheInput"":{""nicheId"": """ + model.NicheId + @""",""obfuscatedMarketplaceId"":""ATVPDKIKX0DER""}},""query"":""query getNiche($nicheInput: NicheInput!) {\n  niche(request: $nicheInput) {\n    nicheId\n    obfuscatedMarketplaceId\n    nicheTitle\n    referenceAsinImageUrl\n    currency\n    nicheSummary {\n      searchVolumeT90\n      searchVolumeGrowthT90\n      minimumUnitsSoldT90\n      maximumUnitsSoldT90\n      productCount\n      avgPrice\n      __typename\n    }\n    launchPotential {\n      productCount {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      sponsoredProductsPercentage {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      primeProductsPercentage {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      top5ProductsClickShare {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      top5BrandsClickShare {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      top20ProductsClickShare {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      top20BrandsClickShare {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgBestSellerRank {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgProductPrice {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgReviewCount {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgReviewRating {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      brandCount {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      sellingPartnerCount {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgBrandAge {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgSellingPartnerAge {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      newProductsLaunchedT180 {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      successfulLaunchesT90 {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      successfulLaunchesT180 {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      newProductsLaunchedT360 {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      successfulLaunchesT360 {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgOOSRate {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      avgDetailPageQuality {\n        currentValue\n        qoq\n        yoy\n        __typename\n      }\n      __typename\n    }\n    asinMetrics(request: $nicheInput) {\n      asin\n      asinTitle\n      asinImageUrl\n      avgPrice\n      brand\n      category\n      launchDate\n      clickCount\n      clickShareT90\n      currency\n      customerRating\n      bestSellersRanking\n      avgSellerVendorCount\n      totalReviews\n      __typename\n    }\n    searchTermMetrics(request: $nicheInput) {\n      searchTermId\n      searchTerm\n      searchConversionRate\n      searchVolumeT90\n      searchVolumeQoq\n      searchVolumeYoy\n      clickShare\n      topClickedProducts {\n        asin\n        asinTitle\n        asinImageUrl\n        obfuscatedMarketplaceId\n        __typename\n      }\n      __typename\n    }\n    lastUpdatedTimeISO8601\n    __typename\n  }\n}\n""}";
                request.AddParameter("text/plain", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                var content = response.Content;

                return content;
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(PoeToolController),
                    action_name = nameof(GetData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return e.Message;
            }
        }
    }

    public class PoeToolGetDataModel
    {
        public string Cookie { get; set; }
        public string NicheId { get; set; }
    }
}