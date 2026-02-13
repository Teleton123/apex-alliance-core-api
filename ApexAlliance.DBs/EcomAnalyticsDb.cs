using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class EcomAnalyticsDb
    {
        public MySqlConnection Connection { get; }

        public EcomAnalyticsDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
