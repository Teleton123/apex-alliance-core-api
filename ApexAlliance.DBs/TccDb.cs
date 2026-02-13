using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class TccDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public TccDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
