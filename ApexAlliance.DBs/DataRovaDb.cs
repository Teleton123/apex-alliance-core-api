using MySqlConnector;

namespace ApexAlliance.DBs
{
    public class DataRovaDb
    {
        public MySqlConnection Connection { get; }

        public DataRovaDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
