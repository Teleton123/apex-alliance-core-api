using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class SellerboardDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public SellerboardDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
