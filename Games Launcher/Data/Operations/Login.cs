using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Games_Launcher;
using MySql.Data.MySqlClient;

namespace DataBase
{
    class Login : ConnectToDatabase
    {
        public static string GetLoginByHWID()
        {
            string userLogin = "Unknown user";

            MySqlCommand searchUserByHWID = new MySqlCommand("SELECT `login` FROM `users` WHERE `HWIDLastLogin` = \"" + Attributes.GetHWID() + "\" AND `isAuthorize` = 1", GetConnection());

            try
            {
                OpenConnection();

                userLogin = searchUserByHWID.ExecuteScalar().ToString();

                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unknown user\nПроизошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return userLogin;
        }

        public static void ChangeUserLogin(string userLogin)
        {
            MySqlCommand selectNewLogin = new MySqlCommand("UPDATE `users` SET `login` = \"" + userLogin + "\" WHERE `HWIDLastLogin` = \"" + Attributes.GetHWID() + "\" AND `isAuthorize` = 1", GetConnection());

            try
            {
                OpenConnection();
                selectNewLogin.ExecuteNonQuery();
                CloseConnection();

                UpdateLoginsSheets(userLogin, "playerstopsnake");
                UpdateLoginsSheets(userLogin, "playerstopsapper");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static List<string> GetPlayersLogins(List<int> scores, string commandForLogin, string parameterLogin)
        {
            List<string> playersLogins = new List<string>();
            foreach (int i in scores)
            {
                MySqlCommand searchLoginPlayer = new MySqlCommand(commandForLogin, GetConnection());
                searchLoginPlayer.Parameters.Add(parameterLogin, MySqlDbType.Int32).Value = i;

                try
                {
                    OpenConnection();
                    searchLoginPlayer.ExecuteNonQuery();
                    using (MySqlDataReader reader = searchLoginPlayer.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            playersLogins.Add(reader[0].ToString());
                        }
                    }
                    CloseConnection();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return playersLogins;
                }
            }
            return playersLogins;
        }

        public static void UpdateLoginsSheets(string login, string table)
        {
            int userId = Account.GetUserId(login);

            MySqlCommand newLogin = new MySqlCommand("SELECT `login` FROM `users` WHERE `id` = " + $"{userId}", GetConnection());

            try
            {
                OpenConnection();
                string userLogin = newLogin.ExecuteScalar().ToString();
                MySqlCommand updateUserLogin = new MySqlCommand("UPDATE " + table + " SET `login` = \"" + userLogin + "\" WHERE `id` = " + $"{userId}", GetConnection());
                updateUserLogin.ExecuteNonQuery();
                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
