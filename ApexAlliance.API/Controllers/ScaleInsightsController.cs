using ApexAlliance.API.Attributes;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
using ApexAlliance.ScaleInsights;
using ApexAlliance.ScaleInsights.Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.API.Controllers
{
    [ApiKey]
    [ApiController]
    [Route("api/{controller}")]
    public class ScaleInsightsController : ControllerBase
    {
        public ScaleInsightsDb ScaleInsightsDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public ScaleInsightsController(ScaleInsightsDb scaleInsightsDb, ApiErrorsDb apiErrorsDb)
        {
            ScaleInsightsDb = scaleInsightsDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("ParseAndSaveData")]
        public async Task<ActionResult> ParseAndSaveData(ParseAndSaveScaleInsightsDataModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                await ScaleInsightsDb.Connection.OpenAsync();
                var performanceKeywordsToInsert = new List<PerformanceKeyword>();
                var searchTermsToInsert = new List<SearchTerm>();
                var salesTrendsToInsert = new List<SalesTrend>();
                var placementsToInsert = new List<Placement>();
                var campaignsToInsert = new List<Campaign>();

                model.Items.ForEach((item) =>
                {
                    var preparedPerformanceKeywordsForInsert = PerformanceKeywordHelpers.PreparePerformanceKeywordsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    performanceKeywordsToInsert.AddRange(preparedPerformanceKeywordsForInsert);

                    var preparedSearchTermsForInsert = SearchTermHelpers.PrepareSearchTermsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    searchTermsToInsert.AddRange(preparedSearchTermsForInsert);

                    var preparedSalesTrendsForInsert = SalesTrendHelpers.PrepareSalesTrendsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    salesTrendsToInsert.AddRange(preparedSalesTrendsForInsert);

                    var preparedPlacementsForInsert = PlacementHelpers.PreparePlacementsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    placementsToInsert.AddRange(preparedPlacementsForInsert);

                    var preparedCampaignsForInsert = CampaignHelpers.PrepareCampaignsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    campaignsToInsert.AddRange(preparedCampaignsForInsert);
                });

                if (performanceKeywordsToInsert.Count() > 0 || searchTermsToInsert.Count() > 0 || salesTrendsToInsert.Count() > 0 || placementsToInsert.Count() > 0 || campaignsToInsert.Count() > 0)
                {
                    if (performanceKeywordsToInsert.Count() > 0)
                    {
                        var performanceKeywords = new PerformanceKeyword();
                        performanceKeywords.Db = ScaleInsightsDb;
                        await performanceKeywords.BulkInsertAsync(performanceKeywordsToInsert);
                    }

                    if (searchTermsToInsert.Count() > 0)
                    {
                        var searchTerms = new SearchTerm();
                        searchTerms.Db = ScaleInsightsDb;
                        await searchTerms.BulkInsertAsync(searchTermsToInsert);

                        Task.Run(() =>
                        {
                            try
                            {
                                List<List<string>> dataToPrepare = new List<List<string>>();
                                searchTermsToInsert.ToList().ForEach((searchTerm) =>
                                {
                                    dataToPrepare.Add(new List<string>() { searchTerm.search_term, searchTerm.asin, searchTerm.date });
                                });

                                var searchTermDetailsToInsert = SearchTermDetailHelpers.PrepareSearchTermDetailsForInsert(cookieString, model.StoreId, dataToPrepare);
                                if (searchTermDetailsToInsert.Count() > 0)
                                {
                                    var db = new ScaleInsightsDb("server=45.76.60.233;user id=tempUser;password=i^Iz7a!e;port=3306;database=ScaleInsights;Allow User Variables=True;");
                                    db.Connection.Open();
                                    var searchTermDetails = new SearchTermDetail();
                                    searchTermDetails.Db = db;
                                    searchTermDetails.BulkInserOrDuplicateKeyUpdate(searchTermDetailsToInsert);
                                    db.Connection.Close();
                                    db.Dispose();
                                }
                            }
                            catch (Exception e)
                            {
                                var apidb = new ScaleInsightsDb("server=45.76.60.233;user id=tempUser;password=i^Iz7a!e;port=3306;database=apierrors;Allow User Variables=True;");
                                apidb.Connection.Open();
                                new ErrorLog(ApiErrorsDb).Insert(new ErrorLog()
                                {
                                    controller_name = "ScaleInsightsController",
                                    action_name = "ParseAndSaveSearchTermDetails",
                                    message = e.Message,
                                    stack_trace = e.StackTrace
                                });
                                apidb.Connection.Close();
                                apidb.Dispose();
                            }
                        });
                    }

                    if (salesTrendsToInsert.Count() > 0)
                    {
                        var salesTrends = new SalesTrend();
                        salesTrends.Db = ScaleInsightsDb;
                        await salesTrends.BulkInsertAsync(salesTrendsToInsert);
                    }

                    if (placementsToInsert.Count() > 0)
                    {
                        var placements = new Placement();
                        placements.Db = ScaleInsightsDb;
                        await placements.BulkInsertAsync(placementsToInsert);
                    }

                    if (campaignsToInsert.Count() > 0)
                    {
                        var campaings = new Campaign();
                        campaings.Db = ScaleInsightsDb;
                        await campaings.BulkInsertAsync(campaignsToInsert);
                    }
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveKeywords")]
        public async Task<ActionResult> ParseAndSaveKeywords(ParseAndSaveScaleInsightsDataModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                await ScaleInsightsDb.Connection.OpenAsync();
                var performanceKeywordsToInsert = new List<PerformanceKeyword>();

                model.Items.ForEach((item) =>
                {
                    var preparedPerformanceKeywordsForInsert = PerformanceKeywordHelpers.PreparePerformanceKeywordsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    performanceKeywordsToInsert.AddRange(preparedPerformanceKeywordsForInsert);
                });

                if (performanceKeywordsToInsert.Count() > 0)
                {
                    var performanceKeywords = new PerformanceKeyword();
                    performanceKeywords.Db = ScaleInsightsDb;
                    await performanceKeywords.BulkInsertAsync(performanceKeywordsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveKeywords),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveSearchTerms")]
        public async Task<ActionResult> ParseAndSaveSearchTerms(ParseAndSaveScaleInsightsDataModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                await ScaleInsightsDb.Connection.OpenAsync();
                var searchTermsToInsert = new List<SearchTerm>();

                model.Items.ForEach((item) =>
                {
                    var preparedSearchTermsForInsert = SearchTermHelpers.PrepareSearchTermsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    searchTermsToInsert.AddRange(preparedSearchTermsForInsert);
                });

                if (searchTermsToInsert.Count() > 0)
                {
                    var searchTerms = new SearchTerm();
                    searchTerms.Db = ScaleInsightsDb;
                    await searchTerms.BulkInsertAsync(searchTermsToInsert);

                    Task.Run(() =>
                    {
                        try
                        {
                            List<List<string>> dataToPrepare = new List<List<string>>();
                            searchTermsToInsert.ToList().ForEach((searchTerm) =>
                            {
                                dataToPrepare.Add(new List<string>() { searchTerm.search_term, searchTerm.asin, searchTerm.date });
                            });

                            var searchTermDetailsToInsert = SearchTermDetailHelpers.PrepareSearchTermDetailsForInsert(cookieString, model.StoreId, dataToPrepare);
                            if (searchTermDetailsToInsert.Count() > 0)
                            {
                                var db = new ScaleInsightsDb("server=45.76.60.233;user id=tempUser;password=i^Iz7a!e;port=3306;database=ScaleInsights;Allow User Variables=True;");
                                db.Connection.Open();
                                var searchTermDetails = new SearchTermDetail();
                                searchTermDetails.Db = db;
                                searchTermDetails.BulkInserOrDuplicateKeyUpdate(searchTermDetailsToInsert);
                                db.Connection.Close();
                                db.Dispose();
                            }
                        }
                        catch (Exception e)
                        {
                            var apidb = new ScaleInsightsDb("server=45.76.60.233;user id=tempUser;password=i^Iz7a!e;port=3306;database=apierrors;Allow User Variables=True;");
                            apidb.Connection.Open();
                            new ErrorLog(ApiErrorsDb).Insert(new ErrorLog()
                            {
                                controller_name = "ScaleInsightsController",
                                action_name = "ParseAndSaveSearchTermDetails",
                                message = e.Message,
                                stack_trace = e.StackTrace
                            });
                            apidb.Connection.Close();
                            apidb.Dispose();
                        }
                    });
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveSearchTerms),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveSalesTrends")]
        public async Task<ActionResult> ParseAndSaveSalesTrends(ParseAndSaveScaleInsightsDataModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                await ScaleInsightsDb.Connection.OpenAsync();
                var salesTrendsToInsert = new List<SalesTrend>();

                model.Items.ForEach((item) =>
                {
                    var preparedSalesTrendsForInsert = SalesTrendHelpers.PrepareSalesTrendsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    salesTrendsToInsert.AddRange(preparedSalesTrendsForInsert);
                });

                if (salesTrendsToInsert.Count() > 0)
                {
                    var salesTrends = new SalesTrend();
                    salesTrends.Db = ScaleInsightsDb;
                    await salesTrends.BulkInsertAsync(salesTrendsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveSalesTrends),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSavePlacements")]
        public async Task<ActionResult> ParseAndSavePlacements(ParseAndSaveScaleInsightsDataModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                await ScaleInsightsDb.Connection.OpenAsync();
                var placementsToInsert = new List<Placement>();

                model.Items.ForEach((item) =>
                {
                    var preparedPlacementsForInsert = PlacementHelpers.PreparePlacementsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    placementsToInsert.AddRange(preparedPlacementsForInsert);
                });

                if (placementsToInsert.Count() > 0)
                {
                    var placements = new Placement();
                    placements.Db = ScaleInsightsDb;
                    await placements.BulkInsertAsync(placementsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSavePlacements),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveCampaigns")]
        public async Task<ActionResult> ParseAndSaveCampaigns(ParseAndSaveScaleInsightsDataModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                await ScaleInsightsDb.Connection.OpenAsync();
                var campaignsToInsert = new List<Campaign>();

                model.Items.ForEach((item) =>
                {
                    var preparedCampaignsForInsert = CampaignHelpers.PrepareCampaignsForInsert(ScaleInsightsDb, item, cookieString, model.StoreId);
                    campaignsToInsert.AddRange(preparedCampaignsForInsert);
                });

                if (campaignsToInsert.Count() > 0)
                {
                    var campaings = new Campaign();
                    campaings.Db = ScaleInsightsDb;
                    await campaings.BulkInsertAsync(campaignsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveCampaigns),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveChangeLogs")]
        public async Task<ActionResult> ParseAndSaveChangeLogs(ParseAndSaveChangeLogsModel model)
        {
            try
            {
                await ScaleInsightsDb.Connection.OpenAsync();

                if (model.Accounts.Count() > 0)
                {
                    foreach (var account in model.Accounts)
                    {
                        string userName = account.ScaleInsightsUserName;
                        string password = account.ScaleInsightsPassword;
                        string requestVerificationToken = "";

                        var loginPageGetResponse = LoginHelpers.GetLoginPage();
                        if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                            if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                            {
                                errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                            }
                            throw new Exception(errorMessage);
                        }

                        var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                        if (splittedStrings.Length == 2)
                        {
                            requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                        }

                        string cookie = "";
                        var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                        if (setCookie != null)
                        {
                            cookie = setCookie.Value.ToString();
                        }

                        var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                        if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                            if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                            {
                                errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                            }
                            throw new Exception(errorMessage);
                        }

                        var cookies = loginPagePostResponse.Cookies.ToList();
                        var cookieString = "";
                        for (var i = 0; i < cookies.Count(); i++)
                        {
                            if (i > 0)
                            {
                                cookieString += " ";
                            }

                            var cookieItem = cookies[i];
                            cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                        }

                        var changeLogsToInsert = new List<ChangeLog>();
                        var preparedChangeLogsForInsert = ChangeLogHelpers.PrepareChangeLogsForInsert(ScaleInsightsDb, account.StartDate, cookieString, account.ScaleInsightsUserName, account.StoreId);
                        changeLogsToInsert.AddRange(preparedChangeLogsForInsert);

                        if (changeLogsToInsert.Count() > 0)
                        {
                            var totalItems = changeLogsToInsert.Count();
                            var pageSize = 20000;
                            var page = 1;
                            var totalPages = (int)Math.Ceiling((float)totalItems / (float)pageSize);
                            while (page <= totalPages)
                            {
                                var itemsToInsert = changeLogsToInsert.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                                var changeLogs = new ChangeLog();
                                changeLogs.Db = ScaleInsightsDb;
                                await changeLogs.BulkInsertAsync(itemsToInsert);
                                page++;
                            }
                        }
                    }
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveChangeLogs),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ParseAndSaveHistoriralSearchTermDetailsAsync")]
        public async Task<ActionResult> ParseAndSaveHistoriralSearchTermDetailsAsync(ParseAndSaveHistoriralSearchTermDetailsModel model)
        {
            try
            {
                string userName = model.ScaleInsightsUserName;
                string password = model.ScaleInsightsPassword;
                string requestVerificationToken = "";

                var loginPageGetResponse = LoginHelpers.GetLoginPage();
                if (loginPageGetResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "GET login page error. StatusCode: " + loginPageGetResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPageGetResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPageGetResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var splittedStrings = loginPageGetResponse.Content.Split("<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"");
                if (splittedStrings.Length == 2)
                {
                    requestVerificationToken = splittedStrings[1].Split("\" /><input name=\"Input.RememberMe\" type=\"hidden\" value=\"false\" />")[0];
                }

                string cookie = "";
                var setCookie = loginPageGetResponse.Headers.FirstOrDefault(x => x.Name == "Set-Cookie");
                if (setCookie != null)
                {
                    cookie = setCookie.Value.ToString();
                }

                var loginPagePostResponse = LoginHelpers.PostLoginPage(userName, password, requestVerificationToken, cookie);
                if (loginPagePostResponse.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var errorMessage = "POST login page error. StatusCode: " + loginPagePostResponse.StatusCode.ToString() + ".";
                    if (!string.IsNullOrEmpty(loginPagePostResponse.ErrorMessage))
                    {
                        errorMessage += " ErrorMessage: " + loginPagePostResponse.ErrorMessage + ".";
                    }
                    throw new Exception(errorMessage);
                }

                var cookies = loginPagePostResponse.Cookies.ToList();
                var cookieString = "";
                for (var i = 0; i < cookies.Count(); i++)
                {
                    if (i > 0)
                    {
                        cookieString += " ";
                    }

                    var cookieItem = cookies[i];
                    cookieString += string.Format("{0}={1};", cookieItem.Name, cookieItem.Value);
                }

                ScaleInsightsDb.Connection.Open();

                var searchTerms = new SearchTermQuery(ScaleInsightsDb).GetHistoricalData(model.FromDate, model.StoreId);
                List<List<string>> dataToPrepare = new List<List<string>>();
                searchTerms.ToList().ForEach((searchTerm) =>
                {
                    dataToPrepare.Add(new List<string>() { searchTerm.search_term, searchTerm.asin, searchTerm.date });
                });

                var searchTermDetailsToInsert = await SearchTermDetailHelpers.PrepareSearchTermDetailsForInsertAsync(cookieString, model.StoreId, dataToPrepare.ToList());
                if (searchTermDetailsToInsert.Count() > 0)
                {
                    var searchTermDetails = new SearchTermDetail();
                    searchTermDetails.Db = ScaleInsightsDb;
                    searchTermDetails.BulkInserOrDuplicateKeyUpdate(searchTermDetailsToInsert);
                    ScaleInsightsDb.Connection.Close();
                    ScaleInsightsDb.Dispose();
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(ScaleInsightsController),
                    action_name = nameof(ParseAndSaveHistoriralSearchTermDetailsAsync),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
