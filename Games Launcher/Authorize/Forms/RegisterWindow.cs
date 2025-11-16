using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Authorize.Controllers;
using MySql.Data.MySqlClient;

namespace Games_Launcher
{
    public partial class RegisterWindow : Form
    {
        public RegisterWindow()
        {
            InitializeComponent();
            Authorize.Controllers.Register.Init(loginRegister, passwordRegister, mail, errorRegister, this);
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Register_Click(object sender, EventArgs e)
        {
            Authorize.Controllers.Register.RegisterUser();
        }

        private void ExitToLoginWindow_Click(object sender, EventArgs e)
        {
            Authorize.Controllers.Register.ExitToLoginWindow();
        }

        private void ExitToLoginWindow_MouseEnter(object sender, EventArgs e)
        {
            exitToLoginWindow.BackColor = Color.Gray;
        }

        private void ExitToLoginWindow_MouseLeave(object sender, EventArgs e)
        {
            exitToLoginWindow.BackColor = Color.White;
        }

        private void SetLastPoint(object sender, MouseEventArgs e)
        {
            Attributes.SetLastPoint(e);
        }

        private void MoveScreen(object sender, MouseEventArgs e)
        {
            Attributes.MoveScreen(e, this);
        }

        private void SeePassword(object sender, MouseEventArgs e)
        {
            passwordRegister.PasswordChar = '\0';
            passwordRegister.UseSystemPasswordChar = false;
        }

        private void DontSeePassword(object sender, MouseEventArgs e)
        {
            passwordRegister.PasswordChar = '*';
        }
    }
}
