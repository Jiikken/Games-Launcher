using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Authorize.Controllers;

namespace Games_Launcher.Authorize.Forms
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private async void Ready_Click(object sender, EventArgs e)
        {
            if (login.Text.Length == 0)
            {
                error.Text = "Вы не ввели логин блять";
            }
            else if (!DataBase.Authorize.IsUserExists(login.Text))
            {
                error.Text = "Пользователь не найден";
            }
            else
            {
                error.Text = await ForgotPasswordClass.SendMail(login.Text, this, error.Text);
            }
        }

        private void SetLastPoint(object sender, MouseEventArgs e)
        {
            Attributes.SetLastPoint(e);
        }

        private void MoveScreen(object sender, MouseEventArgs e)
        {
            Attributes.MoveScreen(e, this);
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Back(object sender, EventArgs e)
        {
            this.Hide();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
