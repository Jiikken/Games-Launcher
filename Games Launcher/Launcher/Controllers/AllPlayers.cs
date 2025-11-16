using System.Windows.Forms;

namespace Games_Launcher.Launcher.Controllers
{
    public class AllPlayers
    {
        private static DataGridView _allAuthorizePlayers;

        public static void Init(DataGridView allAuthorizePlayers)
        {
            _allAuthorizePlayers = allAuthorizePlayers;
            InitPlayersList();
        }

        public static void InitPlayersList()
        {
            _allAuthorizePlayers.DataSource = DataBase.Players.GetAllAuthorizePlayers();
        }

        
    }
}
