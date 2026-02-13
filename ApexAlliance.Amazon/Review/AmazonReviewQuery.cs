using ApexAlliance.Amazon.Review;
using ApexAlliance.Amazon.Review.DTOs;
using ApexAlliance.DBs;
using MySqlConnector;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace ApexAlliance.API
{
    public class AmazonReviewQuery
    {
        public AmazonReviewsDb Db { get; }

        public AmazonReviewQuery(AmazonReviewsDb db)
        {
            Db = db;
        }

        public async Task<ReviewsInfoDto> GetReviewsInfo(string asin, string marketplace)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM `outputData` WHERE `asin` = @asin AND `marketplace` = @marketplace ORDER BY `date` DESC";
            cmd.Parameters.Add(new MySqlParameter
            {
                ParameterName = "@asin",
                DbType = DbType.String,
                Value = asin,
            });
            cmd.Parameters.Add(new MySqlParameter
            {
                ParameterName = "@marketplace",
                DbType = DbType.String,
                Value = marketplace,
            });
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            return new ReviewsInfoDto() { 
                Count = result.Count,
                ReviewIdsFromLastDate = result.Where((x) => { return x.date == result[0].date; }).Select((y) => { return y.review_id; }).ToArray()
            };
        }

        public async Task<List<AmazonReview>> LatestAmazonReviewsByAsinAsync(string asin, string marketplace)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"SELECT 
                                `id`, 
                                `review_id`, 
                                `asin`,
                                `marketplace`,
                                `date`,
                                `rating`,
                                `title`,
                                `text`,
                                `verified`,
                                `author`,
                                `url`,
                                `author_id`,
                                `text_length`,
                                `added_date`
                                FROM `outputData` 
                                WHERE `asin` = @asin AND `date` = (SELECT MAX(od.`date`) from outputData od WHERE od.`asin` = @asin AND od.`marketplace` = @marketplace) 
                                ORDER BY `date` DESC;";
            cmd.Parameters.Add(new MySqlParameter
            {
                ParameterName = "@asin",
                DbType = DbType.String,
                Value = asin,
            });
            cmd.Parameters.Add(new MySqlParameter
            {
                ParameterName = "@marketplace",
                DbType = DbType.String,
                Value = marketplace,
            });
            var result = await ReadAllAsync(await cmd.ExecuteReaderAsync());
            return result;
        }

        private async Task<List<AmazonReview>> ReadAllAsync(DbDataReader reader)
        {
            var reviews = new List<AmazonReview>();
            using (reader)
            {
                while (await reader.ReadAsync())
                {
                    var review = new AmazonReview(Db)
                    {
                        id = reader.GetInt32(0),
                        review_id = reader.GetString(1),
                        asin = reader.GetString(2),
                        marketplace = reader.GetString(3),
                        date = reader.GetDateTime(4),
                        rating = reader.GetInt32(5),
                        title = reader.GetString(6),
                        text = reader.GetString(7),
                        verified = reader.GetBoolean(8),
                        author = reader.GetString(9),
                        url = reader.GetString(10),
                        author_id = reader.GetString(11),
                        text_length = reader.GetInt32(12),
                        added_date = reader.GetDateTime(13)
                    };
                    reviews.Add(review);
                }
            }
            return reviews;
        }
    }
}
