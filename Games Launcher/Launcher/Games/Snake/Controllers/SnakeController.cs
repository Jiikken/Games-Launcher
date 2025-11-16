using System.Media;
using System.Windows.Forms;
using Games_Launcher.Properties;
using System.Drawing;

namespace SnakeGame
{
    class SnakeController : Snake
    {
        private static short _dirX = 0, _dirY = -1;

        public SnakeController(short mapSize, byte cellSize, Form thisForm) : base(mapSize, cellSize, thisForm)
        {
        }

        public bool EatApple(int rX, int rY)
        {
            if (_snake[0].Location.X == rX && _snake[0].Location.Y == rY)
            {
                SoundPlayer biteApple = new SoundPlayer(Resources.apple_bite);
                biteApple.Play();

                return true;

            }
            return false;
        }
        
        public void Move(byte cellSize, short mapSize)
        {
            InBorder(mapSize);
            for (int i = _lenghtSnake - 1; i > 0; i--)
            {
                _snake[i].Location = _snake[i - 1].Location;
            }
            _snake[0].Location = new Point(_snake[0].Location.X + _dirX * cellSize, _snake[0].Location.Y + _dirY * cellSize);
        }

        private void InBorder(short mapSize)
        {
            if (_snake[0].Location.X <= -1)
            {
                _snake[0].Location = new Point(mapSize, _snake[0].Location.Y);
                _dirX = -1;
                _dirY = 0;
            }
            else if (_snake[0].Location.X >= mapSize)
            {
                _snake[0].Location = new Point(0, _snake[0].Location.Y);
                _dirX = 1;
                _dirY = 0;
            }
            else if (_snake[0].Location.Y <= -1)
            {
                _snake[0].Location = new Point(_snake[0].Location.X, mapSize);
                _dirX = 0;
                _dirY = -1;
            }
            else if (_snake[0].Location.Y >= mapSize)
            {
                _snake[0].Location = new Point(_snake[0].Location.X, 0);
                _dirX = 0;
                _dirY = 1;
            }
        }

        public void HandlerButtons(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode.ToString())
            {
                case "A":
                    _dirX = -1;
                    _dirY = 0;
                    break;
                case "S":
                    _dirX = 0;
                    _dirY = 1;
                    break;
                case "D":
                    _dirX = 1;
                    _dirY = 0;
                    break;
                case "W":
                    _dirX = 0;
                    _dirY = -1;
                    break;
                case "Escape":
                    Game.ExitToLauncher();
                    break;
            }
        }

        public bool GameOver()
        {
            for (int i = 1; i < _lenghtSnake; i++)
            {
                if (_snake[0].Location == _snake[i].Location)
                {
                    return true;
                }
            }
            return false;
        }

        public static void ArrowLeft()
        {
            _dirX = -1;
            _dirY = 0;
        }

        public static void ArrowDown()
        {
            _dirX = 0;
            _dirY = 1;
        }

        public static void ArrowRight()
        {
            _dirX = 1;
            _dirY = 0;
        }

        public static void ArrowUp()
        {
            _dirX = 0;
            _dirY = -1;
        }
    }
}
