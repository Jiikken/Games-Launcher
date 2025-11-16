using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Launcher.Controllers;
using MySql.Data.MySqlClient;

namespace Games_Launcher.images
{
    public partial class PlayersTop : Form
    {
        public PlayersTop()
        {
            InitializeComponent();
            Launcher.Controllers.PlayersTopList.Init();
            Launcher.Controllers.PlayersTopList.InitTops(playersListSnakeTop, myPlaceInTopSnake, "playerstopsnake");
            Launcher.Controllers.PlayersTopList.InitTops(playersListSapperTop, myPlaceInTopSapper, "playerstopsapper");
            this.KeyDown += new KeyEventHandler(PressEscape);
        }

        private void PressEscape(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Attributes.ExitToLauncher(this);
            }
        }
        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ExitToLaucherWindow_Click(object sender, EventArgs e)
        {
            Attributes.ExitToLauncher(this);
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
