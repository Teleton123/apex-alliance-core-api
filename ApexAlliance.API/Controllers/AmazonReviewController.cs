using ApexAlliance.Amazon.Review;
using ApexAlliance.Amazon.Review.DTOs;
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
    public class AmazonReviewController : ControllerBase
    {
        public AmazonReviewsDb AmazonReviewsDb { get; }
        public TccDb TccDb { get; }
        public ApiErrorsDb ApiErrorsDb { get; }

        public AmazonReviewController(AmazonReviewsDb amazonReviewsDb, TccDb tccDb, ApiErrorsDb apiErrorsDb)
        {
            AmazonReviewsDb = amazonReviewsDb;
            TccDb = tccDb;
            ApiErrorsDb = apiErrorsDb;
        }

        [HttpGet("Review/GetReviewsInfo/{asin}/{marketplace}")]
        public async Task<IActionResult> GetReviewsInfo(string asin, string marketplace)
        {
            try
            {
                await AmazonReviewsDb.Connection.OpenAsync();
                var query = new AmazonReviewQuery(AmazonReviewsDb);
                var result = await query.GetReviewsInfo(asin, marketplace);
                return new OkObjectResult(result);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonReviewController),
                    action_name = nameof(GetReviewsInfo),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpGet("Review/Latest/{asin}/{marketplace}")]
        public async Task<IActionResult> GetLatest(string asin, string marketplace)
        {
            try
            {
                await AmazonReviewsDb.Connection.OpenAsync();
                var query = new AmazonReviewQuery(AmazonReviewsDb);
                var result = await query.LatestAmazonReviewsByAsinAsync(asin, marketplace);
                if (result is null)
                    return new NotFoundResult();
                return new OkObjectResult(result);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonReviewController),
                    action_name = nameof(GetLatest),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("Review/BulkInsert")]
        public async Task<IActionResult> BulkInsertReviews([FromBody]BulkInsertReviewsDto body)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<ReviewDto> reviews = js.Deserialize<ReviewDto[]>(body.Data).ToList();
                List<AmazonReview> reviewsToInsert = new List<AmazonReview>();
                reviews.ForEach((review) =>
                {
                    reviewsToInsert.Add(new AmazonReview
                    {
                        asin = review.Asin,
                        author = review.Author,
                        author_id = review.AuthorId,
                        date = review.Date,
                        marketplace = review.Marketplace,
                        rating = review.Rating,
                        review_id = review.ReviewId,
                        text = review.Text,
                        text_length = review.TextLength,
                        title = review.Title,
                        url = review.Url,
                        verified = review.Verified
                    });
                });

                if (reviewsToInsert.Count() > 0)
                {
                    await AmazonReviewsDb.Connection.OpenAsync();
                    var review = new AmazonReview();
                    review.Db = AmazonReviewsDb;
                    await review.DeleteReviews(reviewsToInsert.First().asin, reviewsToInsert.First().marketplace);
                    await review.BulkInsertAsync(reviewsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonReviewController),
                    action_name = nameof(BulkInsertReviews),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("RatingByFeature/BulkInsert")]
        public async Task<IActionResult> BulkInsertRatingsByFeature([FromBody]BulkInsertRatingsByFeatureDto body)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<RatingByFeatureDto> ratings = js.Deserialize<RatingByFeatureDto[]>(body.Data).ToList();
                List<RatingByFeature> ratingsToInsert = new List<RatingByFeature>();
                ratings.ForEach((rating) =>
                {
                    ratingsToInsert.Add(new RatingByFeature
                    {
                        asin = rating.Asin,
                        marketplace = rating.Marketplace,
                        feature = rating.Feature,
                        rating = rating.Rating
                    });
                });

                if (ratingsToInsert.Count() > 0)
                {
                    await AmazonReviewsDb.Connection.OpenAsync();
                    var rating = new RatingByFeature();
                    rating.Db = AmazonReviewsDb;
                    await rating.BulkInsertAsync(ratingsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonReviewController),
                    action_name = nameof(BulkInsertRatingsByFeature),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpPost("RatingByStar/BulkInsert")]
        public async Task<IActionResult> BulkInsertRatingsByStar([FromBody]BulkInsertRatingsByStarDto body)
        {
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<RatingByStarDto> ratings = js.Deserialize<RatingByStarDto[]>(body.Data).ToList();
                List<RatingByStar> ratingsToInsert = new List<RatingByStar>();
                ratings.ForEach((rating) =>
                {
                    ratingsToInsert.Add(new RatingByStar
                    {
                        asin = rating.Asin,
                        marketplace = rating.Marketplace,
                        star_level = rating.StarLevel,
                        global_ratings_cnt = rating.GlobalRatingsCount,
                        global_reviews_cnt = rating.GlobalReviewsCount
                    });
                });

                if (ratingsToInsert.Count() > 0)
                {
                    await AmazonReviewsDb.Connection.OpenAsync();
                    var rating = new RatingByStar();
                    rating.Db = AmazonReviewsDb;
                    await rating.BulkInsertAsync(ratingsToInsert);
                }

                return Ok();
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonReviewController),
                    action_name = nameof(BulkInsertRatingsByStar),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }

        [HttpGet("GetAsinsToParse")]
        public async Task<IActionResult> GetAsinsToParse()
        {
            try
            {
                await TccDb.Connection.OpenAsync();
                var query = new AsinToParseQuery(TccDb);
                var result = await query.GetAsinsToParse();
                return new OkObjectResult(result);
            }
            catch (Exception e)
            {
                await ApiErrorsDb.Connection.OpenAsync();
                await new ErrorLog(ApiErrorsDb).InserAsync(new ErrorLog()
                {
                    controller_name = nameof(AmazonReviewController),
                    action_name = nameof(GetAsinsToParse),
                    message = e.Message,
                    stack_trace = e.StackTrace
                });
                return BadRequest(e.Message);
            }
        }
    }
}
