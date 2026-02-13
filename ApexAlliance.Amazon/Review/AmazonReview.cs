using ApexAlliance.DBs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApexAlliance.Amazon.Review
{
    public class AmazonReview
    {
        public int id { get; set; }
        public string review_id { get; set; }
        public string asin { get; set; }
        public string marketplace { get; set; }
        public DateTime date { get; set; }
        public int rating { get; set; }
        public string title { get; set; }
        public string text { get; set; }
        public bool verified { get; set; }
        public string author { get; set; }
        public string url { get; set; }
        public string author_id { get; set; }
        public int text_length { get; set; }
        public DateTime added_date { get; set; }

        public AmazonReviewsDb Db { get; set; }

        public AmazonReview()
        {
        }

        public AmazonReview(AmazonReviewsDb db)
        {
            Db = db;
        }

        public async Task BulkInsertAsync(List<AmazonReview> reviews)
        {
            using var cmd = Db.Connection.CreateCommand();
            StringBuilder sCommand = new StringBuilder("INSERT INTO outputData (review_id, asin, marketplace, date, rating, title, text, verified, author, url, author_id, text_length, added_date) VALUES ");
            List<string> Rows = new List<string>();
            var addedDate = DateTime.Now;
            reviews.ForEach((review) =>
            {
                Rows.Add(string.Format("('{0}','{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}')",
                    review.review_id,
                    review.asin,
                    review.marketplace,
                    review.date.ToString("yyyy-MM-dd"),
                    review.rating,
                    Regex.Replace(review.title.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    Regex.Replace(review.text.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    review.verified ? 1 : 0,
                    Regex.Replace(review.author.Replace("'", @"\'"), @"[^\u0000-\u007F]+", ""),
                    review.url,
                    review.author_id,
                    review.text_length,
                    addedDate.ToString("yyyy-MM-dd HH:mm:ss")));
            });
            sCommand.Append(string.Join(",", Rows));
            sCommand.Append(";");
            cmd.CommandText = sCommand.ToString();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteReviews(string asin, string marketplace)
        {
            using var cmd = Db.Connection.CreateCommand();
            cmd.CommandText = @"DELETE FROM `outputData` WHERE `asin`='" + asin + "' AND `marketplace`='" + marketplace + "'";
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
