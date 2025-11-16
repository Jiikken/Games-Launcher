using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Games_Launcher.Launcher.Controllers;
using MySql.Data.MySqlClient;

namespace Games_Launcher
{
    public partial class AllPlayersList : Form
    {
        public AllPlayersList()
        {
            InitializeComponent();
            AllPlayers.Init(allAuthorizePlayers);
            this.KeyDown += new KeyEventHandler(PressEscape);
        }

        private void PressEscape(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Attributes.ExitToLauncher(this);
            }
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void ExitToLaucherWindow_Click(object sender, EventArgs e)
        {
            Attributes.ExitToLauncher(this);
        }

        private void CloseWindow_MouseEnter(object sender, EventArgs e)
        {
            CloseWindow.BackColor = Color.Gray;
        }

        private void CloseWindow_MouseLeave(object sender, EventArgs e)
        {
            CloseWindow.BackColor = Color.White;
        }

        private void HideWindow_MouseEnter(object sender, EventArgs e)
        {
            HideWindow.BackColor = Color.Gray;
        }

        private void HideWindow_MouseLeave(object sender, EventArgs e)
        {
            HideWindow.BackColor = Color.White;
        }

        private void ExitToLaucherWindow_MouseEnter(object sender, EventArgs e)
        {
            exitToLaucherWindow.BackColor = Color.Gray;
        }

        private void ExitToLaucherWindow_MouseLeave(object sender, EventArgs e)
        {
            exitToLaucherWindow.BackColor = Color.White;
        }

        private void SetLastPoint(object sender, MouseEventArgs e)
        {
            Attributes.SetLastPoint(e);
        }

        private void MoveScreen(object sender, MouseEventArgs e)
        {
            Attributes.MoveScreen(e, this);
        }
    }
}
