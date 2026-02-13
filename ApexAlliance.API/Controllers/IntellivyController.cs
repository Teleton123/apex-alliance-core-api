using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using ApexAlliance.Intellivy;
using ApexAlliance.Intellivy.Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Test_API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/{controller}")]
    public class IntellivyController : ControllerBase
    {
        public ReferenceDb ReferenceDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public IntellivyController(ReferenceDb referenceDb, ApiErrorsDb apiErrorsDb)
        {
            ReferenceDb = referenceDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("ParseCampaigns")]
        public async Task<ActionResult> ParseCampaigns(ParseCampaignsModel model)
        {
            try
            {
                var bearerToken = LoginHelpers.Login(model.Username, model.Password);
                List<int?> campaignIds = new List<int?>();

                await ReferenceDb.Connection.OpenAsync();
                var campaignsToInsert = CampaignHelpers.PrepareCampaignsForInsert(ReferenceDb, bearerToken, model.StoreId);

                if (campaignsToInsert.Count() > 0)
                {
                    var campaigns = new Campaign();
                    campaigns.Db = ReferenceDb;
                    await campaigns.BulkInsertAsync(campaignsToInsert);
                    campaignIds = campaignsToInsert.Select(x => x.data_id).Distinct().ToList();
                }

                return Ok(campaignIds);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(IntellivyController),
                    action_name = nameof(ParseCampaigns),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseOrders")]
        public async Task<ActionResult> ParseOrders(ParseOrdersModel model)
        {
            try
            {
                if (model.CampaignIds != null && model.CampaignIds.Count() > 0)
                {
                    var bearerToken = LoginHelpers.Login(model.Username, model.Password);

                    await ReferenceDb.Connection.OpenAsync();
                    var ordersToInsert = OrderAndWalletHelpers.PrepareOrdersForInsert(ReferenceDb, bearerToken, model.CampaignIds);

                    if (ordersToInsert.Count() > 0)
                    {
                        var orders = new Order();
                        orders.Db = ReferenceDb;
                        await orders.BulkInsertAsync(ordersToInsert);
                    }
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(IntellivyController),
                    action_name = nameof(ParseOrders),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseWallets")]
        public async Task<ActionResult> ParseWallets(ParseWalletsModel model)
        {
            try
            {
                if (model.CampaignIds != null && model.CampaignIds.Count() > 0)
                {
                    var bearerToken = LoginHelpers.Login(model.Username, model.Password);

                    await ReferenceDb.Connection.OpenAsync();
                    var walletsToInsert = OrderAndWalletHelpers.PrepareWalletsForInsert(ReferenceDb, bearerToken, model.CampaignIds, model.StoreId);

                    if (walletsToInsert.Count() > 0)
                    {
                        var wallets = new Wallet();
                        wallets.Db = ReferenceDb;
                        await wallets.BulkInsertAsync(walletsToInsert);
                    }
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(IntellivyController),
                    action_name = nameof(ParseWallets),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseVipCampaigns")]
        public async Task<ActionResult> ParseVipCampaigns(ParseVipCampaignsModel model)
        {
            try
            {
                var bearerToken = LoginHelpers.Login(model.Username, model.Password);
                await ReferenceDb.Connection.OpenAsync();

                var vipCampaingsToInsert = VipCampaignHelpers.PrepareVipCampaignsForInsert(ReferenceDb, bearerToken, model.StoreId);
                if (vipCampaingsToInsert.Count() > 0)
                {
                    var vipCampaigns = new VipCampaign();
                    vipCampaigns.Db = ReferenceDb;
                    await vipCampaigns.BulkInsertAsync(vipCampaingsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(IntellivyController),
                    action_name = nameof(ParseVipCampaigns),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveData")]
        public async Task<ActionResult> ParseAndSaveData(ParseAndSaveDataModel model)
        {
            try
            {
                var bearerToken = LoginHelpers.Login(model.Username, model.Password);

                await ReferenceDb.Connection.OpenAsync();
                var campaignsToInsert = CampaignHelpers.PrepareCampaignsForInsert(ReferenceDb, bearerToken, model.StoreId);

                if (campaignsToInsert.Count() > 0)
                {
                    var campaigns = new Campaign();
                    campaigns.Db = ReferenceDb;
                    await campaigns.BulkInsertAsync(campaignsToInsert);

                    var campaignIds = campaignsToInsert.Select(x => x.data_id).Distinct().ToList();
                    var ordersAndWallets = OrderAndWalletHelpers.PrepareOrdersAndWalletsForInsert(ReferenceDb, bearerToken, campaignIds, model.StoreId);
                    var ordersToInsert = ordersAndWallets.Orders;
                    var walletsToInsert = ordersAndWallets.Wallets;


                    if (ordersToInsert.Count() > 0)
                    {
                        var orders = new Order();
                        orders.Db = ReferenceDb;
                        await orders.BulkInsertAsync(ordersToInsert);
                    }

                    if (walletsToInsert.Count() > 0)
                    {
                        var wallets = new Wallet();
                        wallets.Db = ReferenceDb;
                        await wallets.BulkInsertAsync(walletsToInsert);
                    }
                }

                var vipCampaingsToInsert = VipCampaignHelpers.PrepareVipCampaignsForInsert(ReferenceDb, bearerToken, model.StoreId);
                if (vipCampaingsToInsert.Count() > 0)
                {
                    var vipCampaigns = new VipCampaign();
                    vipCampaigns.Db = ReferenceDb;
                    await vipCampaigns.BulkInsertAsync(vipCampaingsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(IntellivyController),
                    action_name = nameof(ParseAndSaveData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
