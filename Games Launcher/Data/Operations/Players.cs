using System.Data;
using MySql.Data.MySqlClient;

namespace DataBase
{
    class Players : ConnectToDatabase
    {
        public static DataTable GetAllAuthorizePlayers()
        {
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            string command = "SELECT `id`, `login` FROM `users` WHERE `isAuthorize` = 1";
            MySqlCommand allPlayers = new MySqlCommand(command, GetConnection());

            adapter.SelectCommand = allPlayers;
            adapter.Fill(table);

            return table;
        }
    }
}
