using MySql.Data.MySqlClient;

namespace DataBase
{
    class ConnectToDatabase
    {
        private static readonly MySqlConnection _connection = new MySqlConnection("server=localhost;port=3306;username=root;password=root;database=laucher");   

        public static void OpenConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public static void CloseConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
            }
        }

        public static MySqlConnection GetConnection()
        {
            return _connection;
        }
    }
}
