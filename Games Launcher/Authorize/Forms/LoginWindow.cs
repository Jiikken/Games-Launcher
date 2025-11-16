using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Authorize.Controllers;
using Games_Launcher.Authorize.Forms;
using MySql.Data.MySqlClient;

namespace Games_Launcher
{
    public partial class LoginWindow : Form
    {
        
        public LoginWindow()
        {
            InitializeComponent();
            AuthorizationLauncher.Init(loginAuthorize, passwordAuthorize, errorAuthorize, this);
        }

        private void Login_Click(object sender, EventArgs e)
        {
            AuthorizationLauncher.Login();
        }

        private void CreateAccount_Click(object sender, EventArgs e)
        {
            AuthorizationLauncher.GoToRegisterWindow();
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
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
            passwordAuthorize.PasswordChar = '\0';
            passwordAuthorize.UseSystemPasswordChar = false;
        }

        private void DontSeePassword(object sender, MouseEventArgs e)
        {
            passwordAuthorize.PasswordChar = '*';
        }

        private void ForgotPasswordClick(object sender, EventArgs e)
        {
            this.Hide();
            ForgotPassword forgotPassword = new ForgotPassword();
            forgotPassword.Show();
        }
    }
}
