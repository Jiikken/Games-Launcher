using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Properties;

namespace SnakeGame
{
    class Snake
    {
        private protected static List<PictureBox> _snake = new List<PictureBox>();

        private protected const byte _lenghtSnake = 5;
        private protected const short _speedSnake = 100;

        public Snake(short mapSize, byte cellSize, Form thisForm)
        {
            for (int i = 0; i < _lenghtSnake; i++)
            {
                PictureBox cellSnake = new PictureBox()
                {
                    Location = new Point(mapSize / 2, mapSize / 2 + i * cellSize),
                    Size = new Size(cellSize, cellSize),
                    BackColor = Color.Green,
                };
                _snake.Add(cellSnake);
                thisForm.Controls.Add(_snake[i]);
            }
            _snake[0].Image = Resources.head_snake;
        }

        public void DeleteSnake()
        {
            _snake.Clear();
        }

        public short GetSpeedSnake()
        {
            return _speedSnake;
        }

    }
}
