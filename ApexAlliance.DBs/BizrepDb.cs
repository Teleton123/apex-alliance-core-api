using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class BizrepDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public BizrepDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
