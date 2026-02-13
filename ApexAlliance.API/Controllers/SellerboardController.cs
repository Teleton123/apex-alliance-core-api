using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using ApexAlliance.Sellerboard;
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
    [Route("api/{controller}")]
    public class SellerboardController : ControllerBase
    {
        public SellerboardDb SellerboardDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public SellerboardController(SellerboardDb sellerboardDb, ApiErrorsDb apiErrorsDb)
        {
            SellerboardDb = sellerboardDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("ParseAndSaveSellerboardData")]
        public async Task<IActionResult> ParseAndSaveSellerboardData(ParseAndSaveSellerboardDataModel model)
        {
            model.ASIN = model.ASIN.Trim();
            model.AccountId = model.AccountId.Trim();
            DateTime errorDateTime;

            try
            {
                var cookieString = Sellerboard.Helpers.LoginHelpers.Login(model.Username, model.Password, model.AccountId);
                var productId = Sellerboard.Helpers.ProductHelpers.GetProductIdByAsin(model.ASIN, cookieString);

                var startDate = DateTime.Parse(model.StartDate);
                if (model.LastDateInDb != null)
                {
                    startDate = DateTime.Parse(model.LastDateInDb).AddDays(1);
                }
                var endDate = DateTime.Now;

                var dataToInsert = new List<SellerboardData>();
                var amazonFeesToInsert = new List<SellerboardAmazonFee>();
                var refundCostsToInsert = new List<SellerboardRefundCost>();

                while (new DateTime(startDate.Year, startDate.Month, startDate.Day) < new DateTime(endDate.Year, endDate.Month, endDate.Day))
                {
                    var dateToParse = (Int32)(new DateTime(startDate.Year, startDate.Month, startDate.Day, 0, 0, 0).Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

                    var status = "preparing";
                    while (status == "preparing")
                    {
                        var client = new RestClient("https://app.sellerboard.com/en/dashboard/periods");
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        request.AddHeader("Cookie", cookieString);
                        request.AlwaysMultipartFormData = true;
                        request.AddParameter("viewType", "table");
                        request.AddParameter("compare", "");
                        request.AddParameter("groupByAsi", "");
                        request.AddParameter("groupBy", "");
                        request.AddParameter("loadBy", "rangeTable");
                        request.AddParameter("rangeStart", dateToParse.ToString());
                        request.AddParameter("rangeEnd", dateToParse.ToString());
                        request.AddParameter("rangePeriodicity", "day");
                        request.AddParameter("standard", "0");
                        request.AddParameter("products[]", productId);
                        IRestResponse response = client.Execute(request);

                        var data = JsonConvert.DeserializeObject<List<SellerboardDataItemResponse>>(response.Content);
                        if (data.Any(x => x.status == "preparing"))
                        {
                            status = "preparing";
                        }
                        else
                        {
                            status = data.First().status;
                            if (data != null)
                            {
                                foreach (var item in data)
                                {
                                    if (!item.is_totals)
                                    {
                                        var ref_id = Guid.NewGuid().ToString();

                                        var advertising_sp = item.advertisingDetails.FirstOrDefault(x => x.name == "Sponsored Products");
                                        var advertising_sbv = item.advertisingDetails.FirstOrDefault(x => x.name == "Sponsored Brands Video");
                                        var advertising_sd = item.advertisingDetails.FirstOrDefault(x => x.name == "Sponsored Display");
                                        var advertising_sb = item.advertisingDetails.FirstOrDefault(x => x.name == "Sponsored Brands");

                                        dataToInsert.Add(new SellerboardData()
                                        {
                                            ref_id = ref_id,
                                            advertising_cost = item.advertising == "-" ? 0 : decimal.Parse(item.advertising),
                                            advertising_cost_sb = advertising_sb != null ? advertising_sb.amount : null,
                                            advertising_cost_sbv = advertising_sbv != null ? advertising_sbv.amount : null,
                                            advertising_cost_sd = advertising_sd != null ? advertising_sd.amount : null,
                                            advertising_cost_sp = advertising_sp != null ? advertising_sp.amount : null,
                                            amazon_fees = item.amazonFeesTotal == "-" ? 0 : decimal.Parse(item.amazonFeesTotal),
                                            asin = model.ASIN,
                                            cost_of_goods = item.productCosts == "-" ? 0 : decimal.Parse(item.productCosts),
                                            estimated_payout = item.estimatedPayOut == "-" ? 0 : decimal.Parse(item.estimatedPayOut),
                                            expenses = item.expensesTotal == "-" ? 0 : decimal.Parse(item.expensesTotal),
                                            gross_profit = item.grossProfit == "-" ? 0 : decimal.Parse(item.grossProfit),
                                            margin = item.margin == "-" ? 0 : decimal.Parse(item.margin),
                                            net_profit = item.netProfit == "-" ? 0 : decimal.Parse(item.netProfit),
                                            promo = item.promotionValue == "-" ? 0 : decimal.Parse(item.promotionValue),
                                            real_acos = item.realACOS == "-" ? 0 : decimal.Parse(item.realACOS),
                                            refunds = item.refunds == "-" ? 0 : int.Parse(item.refunds),
                                            refund_cost = item.refundCostsTotal == "-" ? 0 : decimal.Parse(item.refundCostsTotal),
                                            refunds_percent = item.refundsAmountPercent == "-" ? 0 : decimal.Parse(item.refundsAmountPercent),
                                            roi = item.roi == "-" ? 0 : decimal.Parse(item.roi),
                                            sales = item.sales == "-" ? 0 : decimal.Parse(item.sales),
                                            sales_organic = item.salesOrganic == "-" ? 0 : decimal.Parse(item.salesOrganic),
                                            sales_ppc = item.salesPpc == "-" ? 0 : decimal.Parse(item.salesPpc),
                                            sellable_returns = item.SellableReturns == "-" ? 0 : decimal.Parse(item.SellableReturns),
                                            shipping = item.shippingCost == "-" ? 0 : decimal.Parse(item.shippingCost),
                                            units = item.units == "-" ? 0 : int.Parse(item.units),
                                            units_organic = item.unitsOrganic == "-" ? 0 : int.Parse(item.unitsOrganic),
                                            units_ppc = item.unitsPpc == "-" ? 0 : int.Parse(item.unitsPpc),
                                            vat = item.vatCosts == "-" ? 0 : decimal.Parse(item.vatCosts),
                                            user_id = model.UserId,
                                            date = UnixTimeStampToDateTime(item.start).ToString("yyyy-MM-dd").Substring(0, 10)
                                        });

                                        if (item.amazonFees != null && item.amazonFees.Count() > 0)
                                        {
                                            item.amazonFees.ForEach((amazonFee) =>
                                            {
                                                amazonFeesToInsert.Add(new SellerboardAmazonFee()
                                                {
                                                    ref_id = ref_id,
                                                    date = UnixTimeStampToDateTime(item.start).ToString("yyyy-MM-dd").Substring(0, 10),
                                                    asin = model.ASIN,
                                                    user_id = model.UserId,
                                                    amount = amazonFee.amount,
                                                    hint = amazonFee.hint,
                                                    hint_name = amazonFee.hint_name,
                                                    name = amazonFee.name
                                                });
                                            });
                                        }

                                        if (item.refundCosts != null && item.refundCosts.Count() > 0)
                                        {
                                            item.refundCosts.ForEach((refundCost) =>
                                            {
                                                refundCostsToInsert.Add(new SellerboardRefundCost()
                                                {
                                                    ref_id = ref_id,
                                                    date = UnixTimeStampToDateTime(item.start).ToString("yyyy-MM-dd").Substring(0, 10),
                                                    asin = model.ASIN,
                                                    user_id = model.UserId,
                                                    amount = refundCost.amount,
                                                    hint = refundCost.hint,
                                                    key = refundCost.key,
                                                    name = refundCost.name
                                                });
                                            });
                                        }
                                    }
                                }

                                startDate = startDate.AddDays(1);
                                errorDateTime = startDate;
                            }
                        }
                    }
                }

                await SellerboardDb.Connection.OpenAsync();
                if (dataToInsert.Count() > 0)
                {
                    await new SellerboardData(SellerboardDb).BulkInsertAsync(dataToInsert);
                }
                if (amazonFeesToInsert.Count() > 0)
                {
                    await new SellerboardAmazonFee(SellerboardDb).BulkInsertAsync(amazonFeesToInsert);
                }
                if (refundCostsToInsert.Count() > 0)
                {
                    await new SellerboardRefundCost(SellerboardDb).BulkInsertAsync(refundCostsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                { 
                    controller_name = nameof(SellerboardController), 
                    action_name = nameof(ParseAndSaveSellerboardData), 
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp);
            return dateTime;
        }
    }
}
