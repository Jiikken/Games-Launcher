using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Games_Launcher;
using MySql.Data.MySqlClient;

namespace DataBase
{
    class Authorize : ConnectToDatabase
    {
        public static bool RegisterUser(string login, string password, string mail)
        {
            MySqlCommand command = new MySqlCommand("INSERT INTO `users` (`login`, `password`, `mail`, `isAuthorize`, `HWIDOnRegister`, `HWIDLastLogin`) VALUES (@uL, @uP, @uM, 0, @hId, 0);", GetConnection());

            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = login;
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = password.ToLower();
            command.Parameters.Add("@uM", MySqlDbType.VarChar).Value = mail;
            command.Parameters.Add("@hId", MySqlDbType.VarChar).Value = Attributes.GetHWID();

            OpenConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                CloseConnection();
                return true;
            }

            else
            {
                CloseConnection();
                return false;
            }
        }

        public static bool AuthorizeUser(string login, string password)
        {
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand searchUser = new MySqlCommand("SELECT * FROM `users` WHERE `login` = \"" + login + "\" AND `password` = " + $"\"{password.ToLower()}\"", GetConnection());

            adapter.SelectCommand = searchUser;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MySqlCommand isAuthorize = new MySqlCommand("UPDATE `users` SET `isAuthorize` = '1', `HWIDLastLogin` = \"" + Attributes.GetHWID() + "\" WHERE `login` = " + $"\"{login}\"", GetConnection());

                try
                {
                    OpenConnection();
                    isAuthorize.ExecuteNonQuery();
                    CloseConnection();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public static int IsAuthorizeUser()
        {
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            MySqlCommand searchIsAuthorizeUserByHWID = new MySqlCommand("SELECT `isAuthorize` FROM `users` WHERE `HWIDLastLogin` = @hId", GetConnection());

            searchIsAuthorizeUserByHWID.Parameters.Add("@hId", MySqlDbType.String).Value = Attributes.GetHWID();
            adapter.SelectCommand = searchIsAuthorizeUserByHWID;

            try
            {
                adapter.Fill(table);
            }
            catch (MySqlException e)
            {
                MessageBox.Show($"{e}", $"{e.Message}", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -2;
            }

            List<string> valuesIsAuthorizeAccounts = new List<string>();

            OpenConnection();

            using (MySqlDataReader reader = searchIsAuthorizeUserByHWID.ExecuteReader())
            {
                while (reader.Read())
                {
                    valuesIsAuthorizeAccounts.Add(reader[0].ToString());
                }
            }

            CloseConnection();

            int isAuthorize = 0;

            foreach (string i in valuesIsAuthorizeAccounts)
            {
                isAuthorize = int.Parse(i);
                if (isAuthorize == 1)
                {
                    isAuthorize = 1;
                    break;
                }
            }

            if (table.Rows.Count > 0)
            {
                return isAuthorize;
            }
            else
            {
                return -1;
            }
        }

        public static bool IsUserExists(string login)
        {
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` = @uL", GetConnection());
            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = login;

            try
            {
                adapter.SelectCommand = command;
                adapter.Fill(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (table.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsMailExists(string mail)
        {
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `mail` = @uM", GetConnection());
            command.Parameters.Add("uM", MySqlDbType.VarChar).Value = mail;

            try
            {
                adapter.SelectCommand = command;
                adapter.Fill(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (table.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
