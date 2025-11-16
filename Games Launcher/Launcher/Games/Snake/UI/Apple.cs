using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Games_Launcher.Properties;

namespace SnakeGame
{
    class Apple
    {
        private static int _rX, _rY;
        private static PictureBox _apple;

        public Apple(short mapSize, byte cellSize, Form thisForm)
        {
            _apple = new PictureBox()
            {
                Size = new Size(cellSize, cellSize),
                Image = Resources.apple
            };

            Random randomDigit = new Random();
            _rX = randomDigit.Next(0, mapSize);
            int tempX = _rX % cellSize;
            _rX -= tempX;

            _rY = randomDigit.Next(0, mapSize);
            int tempY = _rY % cellSize;
            _rY -= tempY;

            _apple.Location = new Point(_rX, _rY);
            thisForm.Controls.Add(_apple);
        }

        public void ResetApple(short mapSize, byte cellSize, Form thisForm)
        {
            Random randomDigit = new Random();
            _rX = randomDigit.Next(0, mapSize);
            int tempX = _rX % cellSize;
            _rX -= tempX;

            _rY = randomDigit.Next(0, mapSize);
            int tempY = _rY % cellSize;
            _rY -= tempY;

            _apple.Location = new Point(_rX, _rY);
            thisForm.Controls.Add(_apple);
        }

        public int GetRandomX()
        {
            return _rX;
        }

        public int GetRandomY()
        {
            return _rY;
        }
    }
}
