using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DataBase
{
    class Score : ConnectToDatabase
    {
        public static int GetOrAddPlayerScore(string nickName, string table)
        {
            int bestScore = 0;
            int userId = Account.GetUserId(nickName);

            MySqlCommand getPlayers = new MySqlCommand("SELECT `score` FROM " + table + " WHERE `login` = " + $"\"{nickName}\"", GetConnection());

            DataTable dataTable = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter
            {
                SelectCommand = getPlayers
            };
            adapter.Fill(dataTable);

            try
            {
                OpenConnection();
                if (dataTable.Rows.Count == 0)
                {
                    MySqlCommand addPlayerInTop = new MySqlCommand("INSERT INTO " + table + " (`id`, `login`, `score`) VALUE (@uI, @uL, 0)", GetConnection());
                    addPlayerInTop.Parameters.Add("@uL", MySqlDbType.VarChar).Value = nickName;
                    addPlayerInTop.Parameters.Add("@uI", MySqlDbType.Int32).Value = userId;

                    addPlayerInTop.ExecuteNonQuery();

                }
                else
                {
                    bestScore = int.Parse(getPlayers.ExecuteScalar().ToString());
                }
                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return bestScore;
        }

        public static void UpdateScore(string nickName, int bestScore, string table)
        {
            MySqlCommand writeScore = new MySqlCommand("UPDATE " + table + " SET `score` = \"" + bestScore + "\" WHERE `login` = " + $"\"{nickName}\"", GetConnection());

            try
            {
                OpenConnection();
                writeScore.ExecuteNonQuery();
                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static List<int> GetPlayersScores(string commandForScore)
        {
            MySqlCommand getScorePlayersTopSnake = new MySqlCommand(commandForScore, GetConnection());

            List<int> scores = new List<int>();

            try
            {
                OpenConnection();
                using (MySqlDataReader reader = getScorePlayersTopSnake.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        scores.Add(int.Parse($"{reader[0]}"));
                    }
                }
                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return scores;
            }

            var sortedScores = scores.OrderByDescending(n => n);
            List<int> finnalyScores = new List<int>();
            foreach (int i in sortedScores)
            {
                finnalyScores.Add(i);
            }

            return finnalyScores;
        }

    }
}
