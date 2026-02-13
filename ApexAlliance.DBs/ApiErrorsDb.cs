using MySqlConnector;

namespace ApexAlliance.DBs
{
    public class ApiErrorsDb
    {
        public MySqlConnection Connection { get; }

        public ApiErrorsDb(string connectionString)
        {
            Connection = new MySqlConnection(connectionString);
        }

        public void Dispose() => Connection.Dispose();
    }
}
