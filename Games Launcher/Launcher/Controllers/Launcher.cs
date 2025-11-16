using System.Windows.Forms;

namespace Games_Launcher.Launcher.Controllers
{
    public class Launcher
    {
        private static string _lastLogin;
        private static Form _thisForm;

        private static TextBox _login;

        public static void Init(TextBox login, Form current)
        {
            _thisForm = current;
            _login = login;
            _login.Text = DataBase.Login.GetLoginByHWID();
        }

        public static void EditLogin()
        {
            if (_login.ReadOnly)
            {
                _lastLogin = _login.Text;
                _login.ReadOnly = false;
                MessageBox.Show("Смена логина\n\nТеперь Вы можете изменить прошлый логин. Обратите внимание на критерии для него:\n\nОн обязательно должен быть больше 3-ёх символов, но меньше 255-и\n\nВ нём должно быть не больше 30% заглавных букв от всего логина\n\nВ нём не должно быть больше трёх цифр подряд", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (!Attributes.IsLoginValid(_login.Text))
                {
                    MessageBox.Show("Логин некорректен\n\nЛогин обязательно должен быть больше 3-ёх символов, но меньше 255-и\n\nВ логине должно быть не больше 30% заглавных букв от всего логина\n\nТакже, не должно быть больше трёх цифр подряд", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (DataBase.Authorize.IsUserExists(_login.Text))
                {
                    MessageBox.Show("Данный никнейм уже занят", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _login.ReadOnly = true;
                    DialogResult changeLoginResult = MessageBox.Show("Вы уверены, что хотите сменить логин?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (changeLoginResult == DialogResult.Yes)
                    {
                        DataBase.Login.ChangeUserLogin(_login.Text);
                        MessageBox.Show("Логин успешно изменён", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (changeLoginResult == DialogResult.No)
                    {
                        _login.Text = _lastLogin;
                    }
                }
            }
        }

        public static void ExitFromAccount()
        {
            DataBase.Account.ExitFromAccount(_login.Text);
            _thisForm.Hide();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
