using System;
using System.Drawing;
using System.Windows.Forms;
using SapperGame;

namespace Games_Launcher.Games
{
    public partial class ScreenSapper : Form
    {
        public ScreenSapper()
        {
            InitializeComponent();
            Game.Init(this, scoreForPlayer, bestScoreForPlayer, nickName);
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Exit_MouseEnter(object sender, EventArgs e)
        {
            exit.BackColor = Color.Gray;
        }

        private void Exit_MouseLeave(object sender, EventArgs e)
        {
            exit.BackColor = Color.White;
        }

        private void ExitToLauncher(object sender, EventArgs e)
        {
            FormController.ExitToLauncher(nickName, this);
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
