using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class HeliumTenDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public HeliumTenDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
