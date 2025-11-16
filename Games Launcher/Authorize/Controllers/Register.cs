using System.Windows.Forms;
using Org.BouncyCastle.Asn1.X509;

namespace Games_Launcher.Authorize.Controllers
{
    public class Register
    {
        private static TextBox _login;
        private static TextBox _password;
        private static TextBox _email;
        private static Label _error;

        private static Form _form;

        public static void Init(TextBox login, TextBox password, TextBox email, Label error, Form current)
        {
            _login = login;
            _password = password;
            _email = email;
            _error = error;
            _form = current;
            current.KeyDown += new KeyEventHandler(PressKey);
        }

        private static void PressKey(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    RegisterUser();
                    break;
                case Keys.Escape:
                    ExitToLoginWindow();
                    break;
            }
        }

        public static void RegisterUser()
        {
            if (string.IsNullOrEmpty(_login.Text) && string.IsNullOrEmpty(_password.Text))
            {
                _error.Text = "Некоторые поля некорректны либо не указаны";
            }
            else if (string.IsNullOrEmpty(_password.Text) && string.IsNullOrEmpty(_email.Text))
            {
                _error.Text = "Некоторые поля некорректны либо не указаны";
            }
            else if (string.IsNullOrEmpty(_login.Text) && string.IsNullOrEmpty(_email.Text))
            {
                _error.Text = "Некоторые поля некорректны либо не указаны";
            }
            else if (string.IsNullOrEmpty(_login.Text) || !Attributes.IsLoginValid(_login.Text))
            {
                _error.Text = "Логин некорректен либо не указан";
            }
            else if (string.IsNullOrEmpty(_password.Text))
            {
                _error.Text = "Пароль некорректен либо не указан";
            }
            else if (!Attributes.IsMailValid(_email.Text, out string errorLabel))
            {
                _error.Text = errorLabel;
            }
            else if (DataBase.Authorize.IsUserExists(_login.Text))
            {
                _error.Text = "Пользователь с данным логином уже зарегистрирован";
            }
            else if (DataBase.Authorize.IsMailExists(_email.Text))
            {
                _error.Text = "Почта уже привязана к какому-то аккаунту";
            }
            else if (!string.IsNullOrEmpty(_login.Text) && !string.IsNullOrEmpty(_password.Text) && !string.IsNullOrEmpty(_password.Text) && !string.IsNullOrEmpty(_email.Text))
            {
                if (DataBase.Authorize.RegisterUser(_login.Text, _password.Text, _email.Text))
                {
                    _error.Text = "";

                    MessageBox.Show("Регистрация успешно пройдена!", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _form.Hide();
                    LoginWindow loginWindow = new LoginWindow();
                    loginWindow.Show();
                }
                else
                {
                    MessageBox.Show("Зарегистрироваться не удалось :(\n\nОбратитесь в поддержку", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static void ExitToLoginWindow()
        {
            _form.Hide();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show(); 
        }
    }
}
