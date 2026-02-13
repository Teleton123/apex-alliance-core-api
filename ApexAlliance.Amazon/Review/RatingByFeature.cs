using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApexAlliance.Amazon.Review
{
    public class RatingByFeature
    {
        public int id { get; set; }
        public string asin { get; set; }
        public string marketplace { get; set; }
        public string feature { get; set; }
        public decimal rating { get; set; }
        public DateTime? added_date { get; set; }

        public AmazonReviewsDb Db { get; set; }

        public RatingByFeature()
        {
        }

        public RatingByFeature(AmazonReviewsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<RatingByFeature> ratingsByFeature)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO outputRatingsByFeature (asin, marketplace, feature, rating, added_date) VALUES ");
            List<string> Rows = new List<string>();
            var addedDate = DateTime.Now;
            ratingsByFeature.ForEach((rating) =>
            {
                Rows.Add(string.Format("('{0}','{1}', '{2}', '{3}', '{4}')",
                    rating.asin,
                    rating.marketplace,
                    rating.feature,
                    rating.rating,
                    addedDate.ToString("yyyy-MM-dd HH:mm:ss")));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
