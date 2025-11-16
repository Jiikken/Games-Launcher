using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Games_Launcher.Authorize.ForgotPassword.Forms
{
    public partial class Confirmation : Form
    {
        public Confirmation()
        {
            InitializeComponent();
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

        private void SetLastPoint(object sender, MouseEventArgs e)
        {
            Attributes.SetLastPoint(e);
        }

        private void MoveScreen(object sender, MouseEventArgs e)
        {
            Attributes.MoveScreen(e, this);
        }

        private void Ready_Click(object sender, EventArgs e)
        {
            
            if (ConfirmationClass.IsValidConfirmationCode(confirmationCode.Text, out string error))
            {
                this.Hide();
                UpdatePassword updatePassword = new UpdatePassword();
                updatePassword.Show();
            }
            else
            {
                errorConfirmCode.Text = error;
            }
        }
    }
}
