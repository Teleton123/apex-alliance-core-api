using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using ApexAlliance.PPC;
using ApexAlliance.PPC.DTOs;
using ApexAlliance.PPC.Enums;
using ExcelDataReader;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/[controller]")]
    public class PPCReportController : ControllerBase
    {
        public BizrepDb BizrepDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public PPCReportController(BizrepDb bizrepDb, ApiErrorsDb apiErrorsDb)
        {
            BizrepDb = bizrepDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpGet("Accounts")]
        public async Task<IActionResult> GetAccountsToParse()
        {
            try
            {
                await BizrepDb.Connection.OpenAsync();
                var query = new PPCAccountToParseQuery(BizrepDb);
                var result = await query.GetAll();
                return new OkObjectResult(result);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(PPCReportController),
                    action_name = nameof(GetAccountsToParse),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("DeleteDataForLastWeek/{userId}")]
        public async Task<IActionResult> DeleteDataForLastWeek(int userId)
        {
            try
            {
                await BizrepDb.Connection.OpenAsync();
                await new PPCDailySpAdvertisedProduct(BizrepDb).DeleteDataForLastWeek(userId);
                await new PPCDailySbCampaign(BizrepDb).DeleteDataForLastWeek(userId);
                await new PPCDailySbVideoCampaign(BizrepDb).DeleteDataForLastWeek(userId);
                await new PPCDailySdCampaign(BizrepDb).DeleteDataForLastWeek(userId);

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(PPCReportController),
                    action_name = nameof(DeleteDataForLastWeek),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpGet("{userId}/LastInsertedDates")]
        public async Task<IActionResult> GetLastInsertedDates(int userId)
        {
            try
            {
                await BizrepDb.Connection.OpenAsync();

                //Sponsored Products - Advertised Product
                var queryAdvertisedProduct = new PPCDailySpAdvertisedProductQuery(BizrepDb);
                var resultAdvertisedProducts = await queryAdvertisedProduct.GetLastInsertedDateByUserId(userId);

                //Sponsored Brands - Campaign
                var queryBrandsCampaign = new PPCDailySbCampaignQuery(BizrepDb);
                var resultBrandsCampaign = await queryBrandsCampaign.GetLastInsertedDateByUserId(userId);

                //Sponsored Brands Video - Campaign
                var queryBrandsVideoCampaign = new PPCDailySbVideoCampaignQuery(BizrepDb);
                var resultBrandsVideoCampaign = await queryBrandsVideoCampaign.GetLastInsertedDateByUserId(userId);

                //Sponsored Display - Campaign
                var queryDisplayCampaign = new PPCDailySdCampaignQuery(BizrepDb);
                var resultDisplayCampaign = await queryDisplayCampaign.GetLastInsertedDateByUserId(userId);

                return new OkObjectResult(new
                {
                    advertisedProductDate = resultAdvertisedProducts,
                    brandsCampaignDate = resultBrandsCampaign,
                    brandsVideoCampaignDate = resultBrandsVideoCampaign,
                    displayCampaignDate = resultDisplayCampaign
                });
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(PPCReportController),
                    action_name = nameof(GetLastInsertedDates),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("SaveReportData")]
        public async Task<bool> GetReportData([FromBody] PPCSaveReportDto body)
        {
            string fileWithExtension = body.ReportFileName + ".xlsx";
            var pathToFile = Path.Combine(Environment.CurrentDirectory, @"Reports\" + fileWithExtension);

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.DownloadFile(
                        new Uri(body.FileUrl),
                        pathToFile
                    );
                }

                switch (body.ReportType)
                {
                    case PPCReportType.SponsoredProducts_AdvertisedProduct:
                        var spapData = Parse_SponsoredProducts_AdvertisedProduct_Report(pathToFile, body.UserId);
                        if(spapData.Count > 0)
                        {
                            await BizrepDb.Connection.OpenAsync();
                            var spap = new PPCDailySpAdvertisedProduct();
                            spap.Db = BizrepDb;
                            await spap.BulkInsertAsync(spapData);
                        }
                        break;

                    case PPCReportType.SponsoredBrands_Campaign:
                        var sbcData = Parse_SponsoredBrands_Campaign_Report(pathToFile, body.UserId);
                        if(sbcData.Count > 0)
                        {
                            await BizrepDb.Connection.OpenAsync();
                            var sbc = new PPCDailySbCampaign();
                            sbc.Db = BizrepDb;
                            await sbc.BulkInsertAsync(sbcData);
                        }
                        break;

                    case PPCReportType.SponsoredBrandsVideo_Campaign:
                        var sbvcData = Parse_SponsoredBrandsVideo_Campaign_Report(pathToFile, body.UserId);
                        if(sbvcData.Count > 0)
                        {
                            await BizrepDb.Connection.OpenAsync();
                            var sbvc = new PPCDailySbVideoCampaign();
                            sbvc.Db = BizrepDb;
                            await sbvc.BulkInsertAsync(sbvcData);
                        }
                        break;

                    case PPCReportType.SponsoredDisplay_Campaign:
                        var sdcData = Parse_SponsoredDisplay_Campaign_Report(pathToFile, body.UserId);
                        if(sdcData.Count > 0)
                        {
                            await BizrepDb.Connection.OpenAsync();
                            var sdc = new PPCDailySdCampaign();
                            sdc.Db = BizrepDb;
                            await sdc.BulkInsertAsync(sdcData);
                        }
                        break;

                    default:
                        break;
                }

                if (System.IO.File.Exists(pathToFile))
                {
                    System.IO.File.Delete(pathToFile);
                }
                return true;
            }
            catch (Exception e)
            {
                if (System.IO.File.Exists(pathToFile))
                {
                    System.IO.File.Delete(pathToFile);
                }
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(PPCReportController),
                    action_name = nameof(GetReportData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return false;
            }
        }

        private List<PPCDailySpAdvertisedProduct> Parse_SponsoredProducts_AdvertisedProduct_Report(string pathToFile, int userId)
        {
            List<PPCDailySpAdvertisedProduct> data = new List<PPCDailySpAdvertisedProduct>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (var stream = System.IO.File.Open(pathToFile, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    DateTime date_added = DateTime.Now;
                    int index = 0;
                    while (reader.Read())
                    {
                        if (index > 0)
                        {
                            var item = new PPCDailySpAdvertisedProduct()
                            {
                                date = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0),
                                portfolio_name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                currency = reader.IsDBNull(2) ? null : reader.GetString(2),
                                campaign_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                                ad_group_name = reader.IsDBNull(4) ? null : reader.GetString(4),
                                advertised_sku = reader.IsDBNull(5) ? null : reader.GetString(5),
                                advertised_asin = reader.IsDBNull(6) ? null : reader.GetString(6),
                                impressions = reader.IsDBNull(7) ? (int?)null : Convert.ToInt32(reader.GetDouble(7)),
                                clicks = reader.IsDBNull(8) ? (int?)null : Convert.ToInt32(reader.GetDouble(8)),
                                click_thru_rate_ctr = reader.IsDBNull(9) ? (float?)null : (float)reader.GetDouble(9),
                                cost_per_click_cpc = reader.IsDBNull(10) ? (float?)null : (float)reader.GetDouble(10),
                                spend = reader.IsDBNull(11) ? (float?)null : (float)reader.GetDouble(11),
                                seven_day_total_sales = reader.IsDBNull(12) ? (float?)null : (float)reader.GetDouble(12),
                                total_advertising_cost_of_sales_acos = reader.IsDBNull(13) ? (float?)null : (float)reader.GetDouble(13),
                                total_return_on_advertising_spend_roas = reader.IsDBNull(14) ? (float?)null : (float)reader.GetDouble(14),
                                seven_day_total_orders = reader.IsDBNull(15) ? (int?)null : Convert.ToInt32(reader.GetDouble(15)),
                                seven_day_total_units = reader.IsDBNull(16) ? (int?)null : Convert.ToInt32(reader.GetDouble(16)),
                                seven_day_conversion_rate = reader.IsDBNull(17) ? (float?)null : (float)reader.GetDouble(17),
                                seven_day_advertised_sku_units = reader.IsDBNull(18) ? (int?)null : Convert.ToInt32(reader.GetDouble(18)),
                                seven_day_other_sku_units = reader.IsDBNull(19) ? (int?)null : Convert.ToInt32(reader.GetDouble(19)),
                                seven_day_advertised_sku_sales = reader.IsDBNull(20) ? (float?)null : (float)reader.GetDouble(20),
                                seven_day_other_sku_sales = reader.IsDBNull(21) ? (float?)null : (float)reader.GetDouble(21),
                                user_id = userId,
                                date_added = date_added
                            };

                            data.Add(item);
                        }
                        index++;
                    }
                }
            }

            return data;
        }

        private List<PPCDailySbCampaign> Parse_SponsoredBrands_Campaign_Report(string pathToFile, int userId)
        {
            List<PPCDailySbCampaign> data = new List<PPCDailySbCampaign>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (var stream = System.IO.File.Open(pathToFile, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    DateTime date_added = DateTime.Now;
                    int index = 0;
                    while (reader.Read())
                    {
                        if (index > 0)
                        {
                            var item = new PPCDailySbCampaign
                            {
                                date = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0),
                                portfolio_name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                currency = reader.IsDBNull(2) ? null : reader.GetString(2),
                                campaign_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                                impressions = reader.IsDBNull(4) ? (int?)null : Convert.ToInt32(reader.GetDouble(4)),
                                clicks = reader.IsDBNull(5) ? (int?)null : Convert.ToInt32(reader.GetDouble(5)),
                                click_thru_rate_ctr = reader.IsDBNull(6) ? (float?)null : (float)reader.GetDouble(6),
                                cost_per_click_cpc = reader.IsDBNull(7) ? (float?)null : (float)reader.GetDouble(7),
                                spend = reader.IsDBNull(8) ? (float?)null : (float)reader.GetDouble(8),
                                total_advertising_cost_of_sales_acos = reader.IsDBNull(9) ? (float?)null : (float)reader.GetDouble(9),
                                total_return_on_advertising_spend_roas = reader.IsDBNull(10) ? (float?)null : (float)reader.GetDouble(10),
                                fourteen_day_total_sales = reader.IsDBNull(11) ? (float?)null : (float)reader.GetDouble(11),
                                fourteen_day_total_orders = reader.IsDBNull(12) ? (int?)null : Convert.ToInt32(reader.GetDouble(12)),
                                fourteen_day_total_units = reader.IsDBNull(13) ? (int?)null : Convert.ToInt32(reader.GetDouble(13)),
                                fourteen_day_conversion_rate = reader.IsDBNull(14) ? (float?)null : (float)reader.GetDouble(14),
                                fourteen_day_new_to_brand_orders = reader.IsDBNull(15) ? (int?)null : Convert.ToInt32(reader.GetDouble(15)),
                                fourteen_day_of_orders_new_to_brand = reader.IsDBNull(16) ? (float?)null : (float)reader.GetDouble(16),
                                fourteen_day_new_to_brand_sales = reader.IsDBNull(17) ? (float?)null : (float)reader.GetDouble(17),
                                fourteen_day_of_sales_new_to_brand = reader.IsDBNull(18) ? (float?)null : (float)reader.GetDouble(18),
                                fourteen_day_new_to_brand_units = reader.IsDBNull(19) ? (int?)null : Convert.ToInt32(reader.GetDouble(19)),
                                fourteen_day_of_units_new_to_brand = reader.IsDBNull(20) ? (float?)null : (float)reader.GetDouble(20),
                                fourteen_day_new_to_brand_order_rate = reader.IsDBNull(21) ? (float?)null : (float)reader.GetDouble(21),
                                user_id = userId,
                                date_added = date_added
                            };
                            data.Add(item);
                        }

                        index++;
                    }
                }
            }

            return data;
        }

        private List<PPCDailySbVideoCampaign> Parse_SponsoredBrandsVideo_Campaign_Report(string pathToFile, int userId)
        {
            List<PPCDailySbVideoCampaign> data = new List<PPCDailySbVideoCampaign>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (var stream = System.IO.File.Open(pathToFile, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    DateTime date_added = DateTime.Now;
                    int index = 0;
                    while (reader.Read())
                    {
                        if (index > 0)
                        {
                            var item = new PPCDailySbVideoCampaign
                            {
                                date = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0),
                                portfolio_name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                currency = reader.IsDBNull(2) ? null : reader.GetString(2),
                                campaign_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                                impressions = reader.IsDBNull(4) ? (int?)null : Convert.ToInt32(reader.GetDouble(4)),
                                clicks = reader.IsDBNull(5) ? (int?)null : Convert.ToInt32(reader.GetDouble(5)),
                                click_thru_rate_ctr = reader.IsDBNull(6) ? (float?)null : (float)reader.GetDouble(6),
                                cost_per_click_cpc = reader.IsDBNull(7) ? (float?)null : (float)reader.GetDouble(7),
                                spend = reader.IsDBNull(8) ? (float?)null : (float)reader.GetDouble(8),
                                total_advertising_cost_of_sales_acos = reader.IsDBNull(9) ? (float?)null : (float)reader.GetDouble(9),
                                total_return_on_advertising_spend_roas = reader.IsDBNull(10) ? (float?)null : (float)reader.GetDouble(10),
                                fourteen_day_total_sales = reader.IsDBNull(11) ? (float?)null : (float)reader.GetDouble(11),
                                fourteen_day_total_orders = reader.IsDBNull(12) ? (int?)null : Convert.ToInt32(reader.GetDouble(12)),
                                fourteen_day_total_units = reader.IsDBNull(13) ? (int?)null : Convert.ToInt32(reader.GetDouble(13)),
                                fourteen_day_conversion_rate = reader.IsDBNull(14) ? (float?)null : (float)reader.GetDouble(14),
                                user_id = userId,
                                date_added = date_added
                            };

                            data.Add(item);
                        }

                        index++;
                    }
                }
            }

            return data;
        }

        private List<PPCDailySdCampaign> Parse_SponsoredDisplay_Campaign_Report(string pathToFile, int userId)
        {
            List<PPCDailySdCampaign> data = new List<PPCDailySdCampaign>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (var stream = System.IO.File.Open(pathToFile, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    DateTime date_added = DateTime.Now;
                    int index = 0;
                    while (reader.Read())
                    {
                        if(index > 0)
                        {
                            var item = new PPCDailySdCampaign
                            {
                                date = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0),
                                status = reader.IsDBNull(1) ? null : reader.GetString(1),
                                currency = reader.IsDBNull(2) ? null : reader.GetString(2),
                                budget = reader.IsDBNull(3) ? (float?)null : (float)reader.GetDouble(3),
                                campaign_name = reader.IsDBNull(4) ? null : reader.GetString(4),
                                cost_type = reader.IsDBNull(5) ? null : reader.GetString(5),
                                impressions = reader.IsDBNull(6) ? (int?)null : Convert.ToInt32(reader.GetDouble(6)),
                                viewable_impressions = reader.IsDBNull(7) ? (int?)null : Convert.ToInt32(reader.GetDouble(7)),
                                clicks = reader.IsDBNull(8) ? (int?)null : Convert.ToInt32(reader.GetDouble(8)),
                                click_thru_rate_ctr = reader.IsDBNull(9) ? (float?)null : (float)reader.GetDouble(9),
                                spend = reader.IsDBNull(10) ? (float?)null : (float)reader.GetDouble(10),
                                cost_per_click_cpc = reader.IsDBNull(11) ? (float?)null : (float)reader.GetDouble(11),
                                cost_per_1000_viewable_impressions_vcpm = reader.IsDBNull(12) ? (float?)null : (float)reader.GetDouble(12),
                                total_advertising_cost_of_sales_acos = reader.IsDBNull(13) ? (float?)null : (float)reader.GetDouble(13),
                                total_return_on_advertising_spend_roas = reader.IsDBNull(14) ? (float?)null : (float)reader.GetDouble(14),
                                fourteen_day_total_orders = reader.IsDBNull(15) ? (int?)null : Convert.ToInt32(reader.GetDouble(15)),
                                fourteen_day_total_units = reader.IsDBNull(16) ? (int?) null : Convert.ToInt32(reader.GetDouble(16)),
                                fourteen_day_total_sales = reader.IsDBNull(17) ? (float?)null : (float)reader.GetDouble(17),
                                fourteen_day_conversion_rate = reader.IsDBNull(18) ? (float?)null : (float)reader.GetDouble(18),
                                fourteen_day_new_to_brand_orders = reader.IsDBNull(19) ? (int?)null : Convert.ToInt32(reader.GetDouble(19)),
                                fourteen_day_new_to_brand_sales = reader.IsDBNull(20) ? (float?)null : (float)reader.GetDouble(20),
                                fourteen_day_new_to_brand_units = reader.IsDBNull(21) ? (int?)null : Convert.ToInt32(reader.GetDouble(21)),
                                user_id = userId,
                                date_added = date_added
                            };

                            data.Add(item);
                        }

                        index++;
                    }
                }
            }

            return data;
        }
    }
}