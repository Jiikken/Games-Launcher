using System.Collections.Generic;
using System.Windows.Forms;

namespace Games_Launcher.Launcher.Controllers
{
    public class PlayersTopList
    {
        private static string _login;

        public static void Init()
        {
            _login = DataBase.Login.GetLoginByHWID();
        }

        public static void InitTops(DataGridView playersListTop, Label myPlaceInTop, string table)
        {
            string commandForGetScoresSnake = "SELECT `score` FROM " + table;
            string commandForGetLoginsSnake = "SELECT `login` FROM " + table + " WHERE `score` = @uS";
            InitInfoAboutPlayers(playersListTop, commandForGetScoresSnake, commandForGetLoginsSnake, "@uS");
            
            string playerPlace = GetPlacePlayer(playersListTop);
            myPlaceInTop.Text = "Вы на " + playerPlace + " месте";
        }

        private static void InitInfoAboutPlayers(DataGridView dataGridView, string commandForScore, string commandForLogin, string parameterLogin)
        {
            List<int> finnalyScores = DataBase.Score.GetPlayersScores(commandForScore);
            List<string> playersLogins = DataBase.Login.GetPlayersLogins(finnalyScores, commandForLogin, parameterLogin);

            DataGridViewTextBoxColumn placesColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Место",
                Name = "places",
                ValueType = typeof(int),
                DisplayIndex = 0
            };

            DataGridViewTextBoxColumn loginsColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Логин",
                Name = "logins",
                ValueType = typeof(int),
                DisplayIndex = 1
            };

            DataGridViewTextBoxColumn scoresColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Рекорд",
                Name = "scores",
                ValueType = typeof(int),
                DisplayIndex = 2
            };

            dataGridView.Columns.Add(placesColumn);
            dataGridView.Columns.Add(loginsColumn);
            dataGridView.Columns.Add(scoresColumn);

            for (int i = 0; i < finnalyScores.Count; i++)
            {
                dataGridView.Rows.Add();
                dataGridView.Rows[i].Cells[2].Value = finnalyScores[i];
            }

            for (int i = 0; i < dataGridView.Rows.Count; i++)
            {
                dataGridView.Rows[i].Cells[0].Value = i + 1;
            }

            for (int i = 0; i < dataGridView.Rows.Count; i++)
            {
                dataGridView.Rows[i].Cells[1].Value = playersLogins[i];
            }
        }

        private static string GetPlacePlayer(DataGridView dataGridView)
        {
            string playerPlace = "0";
            DataGridViewColumn columnLogins = dataGridView.Columns["logins"];
            DataGridViewColumn columnPlaces = dataGridView.Columns["places"];

            if (columnLogins != null)
            {
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string cellValue = row.Cells[columnLogins.Index].Value.ToString();

                        if (cellValue == _login)
                        {
                            playerPlace = row.Cells[columnPlaces.Index].Value.ToString();
                        }
                    }
                }
            }

            return playerPlace;
        }
    }
}
