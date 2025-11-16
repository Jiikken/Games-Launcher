using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Games;
using Games_Launcher.images;
using Games_Launcher.Launcher.Controllers;
using Games_Launcher.Properties;
using MySql.Data.MySqlClient;

namespace Games_Launcher
{
    public partial class GamesLauncher : Form
    {

        public GamesLauncher()
        {
            InitializeComponent();
            Launcher.Controllers.Launcher.Init(userLogin, this);
        }

        private void HideWindow_MouseEnter(object sender, EventArgs e)
        {
            HideWindow.BackColor = Color.Gray;
        }

        private void HideWindow_MouseLeave(object sender, EventArgs e)
        {
            HideWindow.BackColor = Color.White;
        }

        private void CloseWindow_MouseEnter(object sender, EventArgs e)
        {
            CloseWindow.BackColor = Color.Gray;
        }

        private void CloseWindow_MouseLeave(object sender, EventArgs e)
        {
            CloseWindow.BackColor = Color.White;
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void EditLogin_Click(object sender, EventArgs e)
        {
            Launcher.Controllers.Launcher.EditLogin();
        }

        private void EditLogin_MouseEnter(object sender, EventArgs e)
        {
            editLogin.BackColor = Color.Gray;
        }

        private void EditLogin_MouseLeave(object sender, EventArgs e)
        {
            editLogin.BackColor = Color.White;
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Launcher.Controllers.Launcher.ExitFromAccount();
        }

        private void Exit_MouseEnter(object sender, EventArgs e)
        {
            exit.BackColor = Color.Gray;
        }

        private void Exit_MouseLeave(object sender, EventArgs e)
        {
            exit.BackColor = Color.White;
        }
        
        private void MoveScreen(object sender, MouseEventArgs e)
        {
            Attributes.MoveScreen(e, this);
        }

        private void SetLastPoint(object sender, MouseEventArgs e)
        {
            Attributes.SetLastPoint(e);
        }

        private void PlaySnake_Click(object sender, EventArgs e)
        {
            this.Hide();
            ScreenSnake screenSnake = new ScreenSnake();
            screenSnake.Show();
        }

        private void PlaySnake_MouseEnter(object sender, EventArgs e)
        {
            this.playSnake.Image = global::Games_Launcher.Properties.Resources.black_snake;
        }

        private void PlaySnake_MouseLeave(object sender, EventArgs e)
        {
            this.playSnake.Image = global::Games_Launcher.Properties.Resources.snake;
        }

        private void PlaySapper_Click(object sender, EventArgs e)
        {
            this.Hide();
            ScreenSapper sapper = new ScreenSapper();
            sapper.Show();
        }

        private void PlaySapper_MouseEnter(object sender, EventArgs e)
        {
            this.playSapper.Image = global::Games_Launcher.Properties.Resources.black_sapper;
        }

        private void PlaySapper_MouseLeave(object sender, EventArgs e)
        {
            this.playSapper.Image = global::Games_Launcher.Properties.Resources.sapper;
        }

        private void PlayersList_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllPlayersList allPlayersList = new AllPlayersList();
            allPlayersList.Show();
        }

        private void TopPlayersList_Click(object sender, EventArgs e)
        {
            this.Hide();
            PlayersTop playersTop = new PlayersTop();
            playersTop.Show();
        }
    }
}
