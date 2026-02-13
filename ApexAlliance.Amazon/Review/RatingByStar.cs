using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Amazon.Review
{
    public class RatingByStar
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string marketplace { get; set; }
        public int star_level { get; set; }
        public int global_ratings_cnt { get; set; }
        public int global_reviews_cnt { get; set; }
        public DateTime added_date { get; set; }

        public AmazonReviewsDb Db { get; set; }

        public RatingByStar()
        {
        }

        public RatingByStar(AmazonReviewsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<RatingByStar> ratingsByStar)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO outputRatingsByStar (asin, marketplace, star_level, global_ratings_cnt, global_reviews_cnt, added_date) VALUES ");
            List<string> Rows = new List<string>();
            var addedDate = DateTime.Now;
            ratingsByStar.ForEach((rating) =>
            {
                Rows.Add(string.Format("('{0}','{1}', '{2}', '{3}', '{4}', '{5}')",
                    rating.asin,
                    rating.marketplace,
                    rating.star_level,
                    rating.global_ratings_cnt,
                    rating.global_reviews_cnt,
                    addedDate.ToString("yyyy-MM-dd HH:mm:ss")));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
