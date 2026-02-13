using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class ScaleInsightsDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public ScaleInsightsDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
