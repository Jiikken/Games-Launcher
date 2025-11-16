using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Authorize.ForgotPassword.Forms;
using Microsoft.Extensions.Configuration;

namespace Games_Launcher.Authorize.Controllers
{
    class ForgotPasswordClass
    {
        private static string _login;
        private static string _randomString;
        private static Form _form;
        private static string _error;

        public static async Task<string> SendMail(string login, Form currentForm, string error)
        {
            _login = login;
            _form = currentForm;
            _error = error;

            string userMail = DataBase.Account.GetMail(login);

            if (Attributes.IsMailValid(userMail, out string errorLabel))
            {
                string smtpServer = "smtp.yandex.ru";
                int smtpPort = 587;
                string smtpUsername = "Ваша почта";
                string smtpPassword = "Пароль от почты (для приложений)";

                using (SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort))
                {
                    smtpClient.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                    smtpClient.EnableSsl = true;

                    using (MailMessage mailMessage = new MailMessage())
                    {
                        _randomString = CreateRandomString();
                        mailMessage.From = new MailAddress(smtpUsername);
                        mailMessage.To.Add(userMail);
                        mailMessage.Subject = "Восстановление пароля";
                        mailMessage.Body = $"Пожалуйста, введите этот код: {_randomString} в поле лаунчера для того, чтобы восстановить пароль от аккаунта {login}";

                        try
                        {
                            await smtpClient.SendMailAsync(mailMessage);
                            MessageBox.Show("Сообщение с кодом подтверждения успешно отправлено.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _form.Hide();
                            Confirmation confirmation = new Confirmation();
                            confirmation.Show();
                            return errorLabel;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Произошла ошибка. Отправьте скриншот этого окна в поддержку\n\n{ex}", "Ошибка лаунчера", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return errorLabel;
                        }
                    }
                }
            }
            else
            {
                return errorLabel;
            }
        }

        private static string CreateRandomString()
        {
            char[] chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()".ToCharArray();
            char[] newString = new char[8];
            Random random = new Random();

            for (int i = 0; i < 8; i++)
            {
                newString[i] = chars[random.Next(chars.Length)];
            }

            string result = new string(newString);
            return result;
        }

        public static string GetConfirmationCode()
        {
            return _randomString;
        }

        public static string GetLogin()
        {
            return _login;
        }
    }
}
