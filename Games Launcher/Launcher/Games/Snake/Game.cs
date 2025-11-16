using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher;
using Games_Launcher.Games;
using Games_Launcher.Properties;
using System.Drawing;

namespace SnakeGame
{
    class Game
    {
        private static Label _nickName;

        private static PictureBox _timerIcon;
        private static Panel _grayBackGround;

        private static Form _form;

        private static bool _timerStatus;
        private static readonly Timer _timer = new Timer();

        private static Snake _snake;
        private static Map _map;
        private static Score _score;
        private static Apple _apple;
        private static SnakeController _snakeController;

        public static void Init(Form current, Label labelNickName, Label bestScore, Label labelScore)
        {
            _nickName = labelNickName;
            _form = current;
            _nickName.Text = DataBase.Login.GetLoginByHWID();

            _grayBackGround = new Panel()
            {
                Location = new Point(0, 0),
                Size = new Size(482, 480),
                BackColor = Color.FromArgb(150, Color.Gray)
            };
            _timerIcon = new PictureBox()
            {
                BackColor = Color.DarkGray,
                Location = new Point(192, 192),
                Size = new Size(96, 96)

            };
            _form.Controls.Add(_timerIcon);

            _map = new Map();
            _snakeController = new SnakeController(_map.GetMapSize(), _map.GetCellsSize(), current);
            _snake = new Snake(_map.GetMapSize(), _map.GetCellsSize(), current);
            _map.InitMap(current);

            _form.Controls.Add(_grayBackGround);

            _score = new Score(_nickName.Text, bestScore, labelScore);

            StartTimer();

            _apple = new Apple(_map.GetMapSize(), _map.GetCellsSize(), current);

            current.KeyDown += new KeyEventHandler(_snakeController.HandlerButtons);
        }

        async static void StartTimer()
        {
            SoundPlayer timerSound = new SoundPlayer(Resources.timer_sound);
            timerSound.Play();

            _timerStatus = true;
            _grayBackGround.Show();

            _timerIcon.Image = Resources.timer3;
            _timerIcon.Show();
            await Task.Delay(1000);
            _timerIcon.Image = Resources.timer2;
            await Task.Delay(1000);
            _timerIcon.Image = Resources.timer1;
            await Task.Delay(1000);

            _grayBackGround.Hide();
            _timerIcon.Hide();
            _timer.Tick += new EventHandler(Loop);
            _timer.Interval = _snake.GetSpeedSnake();
            _timer.Start();
            _timerStatus = false;
        }

        static void Loop(object myObject, EventArgs eventsArgs)
        {
            if (_snakeController.EatApple(_apple.GetRandomX(), _apple.GetRandomY()))
            {
                _apple.ResetApple(_map.GetMapSize(), _map.GetCellsSize(), _form);
                _score.UpdateScore();
                _score.SaveScore(_nickName);
            }
            if (_snakeController.GameOver())
            {
                SoundPlayer gameOver = new SoundPlayer(Resources.game_over_sound);
                gameOver.Play();
                DeleteTimer();
                _score.ResetScore();
                DialogResult playAgain = MessageBox.Show("Вы проиграли!\n\nХотите попробовать ещё раз?", "Оповещение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                _form.Dispose();

                if (playAgain == DialogResult.Yes)
                {
                    _snakeController.DeleteSnake();
                    ScreenSnake screenSnake = new ScreenSnake();
                    screenSnake.Show();
                }
                else
                {
                    GamesLauncher launcher = new GamesLauncher();
                    launcher.Show();
                }
            }
            else
            {
                _snakeController.Move(_map.GetCellsSize(), _map.GetMapSize());
            }
        }

        static void DeleteTimer()
        {
            _timer.Tick -= new EventHandler(Loop);
            _timer.Stop();
            _timer.Dispose();
        }

        public static void ExitToLauncher()
        {
            if (!_timerStatus)
            {
                _timer.Stop();
                _grayBackGround.BackColor = Color.FromArgb(150, Color.Gray);
                _timerIcon.Image = Resources.timer_pause;
                _grayBackGround.Show();
                _timerIcon.Show();
                DeleteTimer();
                DialogResult exitToLauncher = MessageBox.Show("Вы действительно хотите выйти в лаунчер?\n\nТекущий счёт будет утерян, а лучший сохранён", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (exitToLauncher == DialogResult.Yes)
                {
                    _snake.DeleteSnake();
                    _score.SaveScore(_nickName);
                    _form.Dispose();
                    GamesLauncher launcher = new GamesLauncher();
                    launcher.Show();
                }
                else if (exitToLauncher == DialogResult.No)
                {
                    StartTimer();
                }
            }
        }
    }
}
