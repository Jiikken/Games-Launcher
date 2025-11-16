using System.Windows.Forms;

namespace Games_Launcher.Authorize.Controllers
{
    public class AuthorizationLauncher
    {
        private static TextBox _login;
        private static TextBox _password;

        private static Label _error;

        private static Form _form;
        
        public static void Init(TextBox login, TextBox password, Label error, Form current)
        {
            _login = login;
            _password = password;
            _error = error;
            _form = current;
            current.KeyDown += new KeyEventHandler(PressEnter);
        }

        private static void PressEnter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login();
            }
        }

        public static void Login()
        {
            if (string.IsNullOrEmpty(_login.Text) && string.IsNullOrEmpty(_password.Text))
                _error.Text = "Вы нажали на кнопку Войти, но не выбрали в кого";

            else if (string.IsNullOrEmpty(_login.Text))
                _error.Text = "Вы не написали свой логин";

            else if (string.IsNullOrEmpty(_password.Text))
                _error.Text = "Вы не написали свой пароль";

            else
            {
                _error.Text = "";

                if (DataBase.Authorize.AuthorizeUser(_login.Text, _password.Text))
                {
                    _form.Hide();
                    GamesLauncher launcher = new GamesLauncher();
                    launcher.Show();
                }
                else
                {
                    _error.Text = "Пользователя с такими данными не найдено";
                }
            }
        }

        public static void GoToRegisterWindow()
        {
            _form.Hide();
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
        }
    }
}
