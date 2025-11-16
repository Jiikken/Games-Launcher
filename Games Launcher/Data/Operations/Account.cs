using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DataBase
{
    class Account : ConnectToDatabase
    {
        public static void UpdatePassword(string login, string password)
        {
            MySqlCommand userMail = new MySqlCommand("UPDATE `users` SET `password` = @uP WHERE `users`.`login` = @uL", GetConnection());
            userMail.Parameters.Add("@uL", MySqlDbType.VarChar).Value = login;
            userMail.Parameters.Add("@uP", MySqlDbType.VarChar).Value = password;
            try
            {
                OpenConnection();
                userMail.ExecuteNonQuery();
                CloseConnection();
                MessageBox.Show("Пароль успешно изменён!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string GetMail(string login)
        {
            string mail = null;
            MySqlCommand userMail = new MySqlCommand("select `mail` from `users` WHERE `login` = @uL", GetConnection());
            userMail.Parameters.Add("@uL", MySqlDbType.VarChar).Value = login;
            try
            {
                OpenConnection();
                if (userMail.ExecuteScalar().ToString() == null)
                {
                    return mail;
                }
                else
                {
                    mail = userMail.ExecuteScalar().ToString();
                }
                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (mail == null)
            {
                MessageBox.Show($"Пользователь не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return mail;
            }
            return mail;
        }

        public static void ExitFromAccount(string userLogin)
        {
            MySqlCommand changeIsAuthorize = new MySqlCommand("UPDATE `users` SET `isAuthorize` = 0 WHERE `users`.`login` = @uL", GetConnection());
            changeIsAuthorize.Parameters.Add("@uL", MySqlDbType.VarChar).Value = userLogin;

            try
            {
                OpenConnection();
                changeIsAuthorize.ExecuteNonQuery();
                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int GetUserId(string login)
        {
            int userId = 0;

            MySqlCommand commandForGetUserId = new MySqlCommand("SELECT `id` FROM `users` WHERE `login` = " + $"\"{login}\"", GetConnection());
            try
            {
                OpenConnection();

                userId = int.Parse(commandForGetUserId.ExecuteScalar().ToString());

                CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return userId;
        }
    }
}
