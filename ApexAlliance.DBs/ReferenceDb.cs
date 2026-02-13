using MySqlConnector;
using System;

namespace ApexAlliance.DBs
{
    public class ReferenceDb : IDisposable
    {
        public MySqlConnection Connection { get; }

        public ReferenceDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
