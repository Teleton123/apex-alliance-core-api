using ApexAlliance.API.Attributes;
using ApexAlliance.DataRova;
using ApexAlliance.DataRova.Helpers;
using ApexAlliance.DBs;
using ApexAlliance.Errors;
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
    public class DataRovaController : ControllerBase
    {
        public DataRovaDb DataRovaDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public DataRovaController(DataRovaDb dataRovaDb, ApiErrorsDb apiErrorsDb)
        {
            DataRovaDb = dataRovaDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpPost("KeywordsParseAndSaveData")]
        public async Task<ActionResult> KeywordsParseAndSaveData(DataRovaParseAndSaveDataModel model)
        {
            try
            {
                var token = LoginHelpers.LoginAndGetToken(model.Username, model.Password);
                var projectsToInsert = ProjectHelpers.GetAndPrepareProjectsForInsert(token);
                var keywordsToInsert = KeywordHelpers.GetAndPrepareKeywordsForInsert(token, projectsToInsert.Select(x => x.project_id).Distinct().ToList());

                if (projectsToInsert.Count() > 0 || keywordsToInsert.Count() > 0)
                {
                    await DataRovaDb.Connection.OpenAsync();
                }

                if (projectsToInsert.Count() > 0)
                {
                    await new DataRovaProjectDbModel(DataRovaDb).BulkInserOrDuplicateKeyUpdateAsync(projectsToInsert);
                }

                if (keywordsToInsert.Count() > 0)
                {
                    await new DataRovaKeywordDbModel(DataRovaDb).BulkInserOrDuplicateKeyUpdateAsync(keywordsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(DataRovaController),
                    action_name = nameof(KeywordsParseAndSaveData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("RanksParseAndSaveData")]
        public async Task<ActionResult> RanksParseAndSaveData(DataRovaParseAndSaveDataModel model)
        {
            try
            {
                var token = LoginHelpers.LoginAndGetToken(model.Username, model.Password);
                var projectsToInsert = ProjectHelpers.GetAndPrepareProjectsForInsert(token);
                var ranksToInsert = RankHelpers.GetAndPrepareRanksForInsert(token, projectsToInsert.Select(p => new KeyValuePair<int, string>(p.project_id, p.primary_asin)).ToList());

                if (ranksToInsert.Count() > 0)
                {
                    await DataRovaDb.Connection.OpenAsync();
                }

                if (ranksToInsert.Count() > 0)
                {
                    var totalRankItems = ranksToInsert.Count();
                    var pageSize = 20000;
                    var page = 1;
                    var totalPages = (int)Math.Ceiling((float)totalRankItems / (float)pageSize);
                    while (page <= totalPages)
                    {
                        var rankItemsToInsert = ranksToInsert.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                        await new DataRovaRankDbModel(DataRovaDb).BulkInserOrDuplicateKeyUpdateAsync(rankItemsToInsert);
                        page++;
                    }
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(DataRovaController),
                    action_name = nameof(RanksParseAndSaveData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("SeasonalityParseAndSaveData")]
        public async Task<ActionResult> SeasonalityParseAndSaveData(DataRovaParseAndSaveDataModel model)
        {
            try
            {
                var token = LoginHelpers.LoginAndGetToken(model.Username, model.Password);
                var projectsToInsert = ProjectHelpers.GetAndPrepareProjectsForInsert(token);
                var seasonalityDataForInsert = SeasonalityHelpers.GetAndPrepareSeasonalityDataForInsert(token, projectsToInsert.Select(x => x.project_id).Distinct().ToList());

                if (seasonalityDataForInsert.Count() > 0)
                {
                    await DataRovaDb.Connection.OpenAsync();
                }

                if (seasonalityDataForInsert.Count() > 0)
                {
                    await new DataRovaSeasonalityDbModel(DataRovaDb).BulkInserOrDuplicateKeyUpdateAsync(seasonalityDataForInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(DataRovaController),
                    action_name = nameof(SeasonalityParseAndSaveData),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
