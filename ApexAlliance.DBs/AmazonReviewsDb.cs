using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class AmazonReviewsDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public AmazonReviewsDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
