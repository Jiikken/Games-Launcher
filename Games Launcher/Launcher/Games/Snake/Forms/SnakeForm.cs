using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Razor.Generator;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SnakeGame;
using ZstdSharp.Unsafe;

namespace Games_Launcher.Games
{
    public partial class ScreenSnake : Form
    {
        public ScreenSnake()
        {
            InitializeComponent();
            Game.Init(this, nickName, bestScoreForPlayer, scoreForPlayer);
        }

        private void ArrowLeft_Click(object sender, EventArgs e)
        {
            SnakeController.ArrowLeft();
        }

        private void ArrowDown_Click(object sender, EventArgs e)
        {
            SnakeController.ArrowDown();
        }

        private void ArrowRight_Click(object sender, EventArgs e)
        {
            SnakeController.ArrowRight();
        }

        private void ArrowUp_Click(object sender, EventArgs e)
        {
            SnakeController.ArrowUp();
        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HideWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void ArrowLeft_MouseEnter(object sender, EventArgs e)
        {
            arrowLeft.BackColor = Color.Gray;
        }

        private void ArrowLeft_MouseLeave(object sender, EventArgs e)
        {
            arrowLeft.BackColor = Color.White;
        }

        private void ArrowRight_MouseEnter(object sender, EventArgs e)
        {
            arrowRight.BackColor = Color.Gray;
        }

        private void ArrowRight_MouseLeave(object sender, EventArgs e)
        {
            arrowRight.BackColor = Color.White;
        }

        private void ArrowDown_MouseEnter(object sender, EventArgs e)
        {
            arrowDown.BackColor = Color.Gray;
        }

        private void ArrowDown_MouseLeave(object sender, EventArgs e)
        {
            arrowDown.BackColor = Color.White;
        }

        private void ArrowUp_MouseEnter(object sender, EventArgs e)
        {
            arrowUp.BackColor = Color.Gray;
        }

        private void ArrowUp_MouseLeave(object sender, EventArgs e)
        {
            arrowUp.BackColor = Color.White;
        }

        private void ExitToLauncher(object sender, EventArgs e)
        {
            Game.ExitToLauncher();
        }

        private void Exit_MouseEnter(object sender, EventArgs e)
        {
            exit.BackColor = Color.Gray;
        }

        private void Exit_MouseLeave(object sender, EventArgs e)
        {
            exit.BackColor = Color.White;
        }

        private void SetLastPoint(object sender, MouseEventArgs e)
        {
            Attributes.SetLastPoint(e);
        }

        private void MoveScreen(object sender, MouseEventArgs e)
        {
            Attributes.MoveScreen(e, this);
        }

        public PictureBox GetArrowUp()
        {
            return arrowUp;
        }

        public PictureBox GetArrowLeft()
        {
            return arrowLeft;
        }

        public PictureBox GetArrowDown()
        {
            return arrowDown;
        }

        public PictureBox GetArrowRight()
        {
            return arrowRight;
        }
    }
}
