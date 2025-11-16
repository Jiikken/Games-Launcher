using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.SessionState;
using System.Windows.Forms;

namespace Games_Launcher
{
    public partial class SplashScreen : Form
    {
        private int LeftTime = 0;
        public SplashScreen()
        {
            InitializeComponent();
            StartTimer();
        }

        private void StartTimer()
        {
            LeftTime = 20;
            timerSplashScreen.Start();
        }

        private void TimerTick(object sender, EventArgs e)
        {
            if (LeftTime > 0)
            {
                LeftTime--;
            }
            else
            {
                timerSplashScreen.Stop();
                this.Hide();
                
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
    }
}
