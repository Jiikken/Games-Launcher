using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace SnakeGame
{
    class Map
    {
        private const byte _cellsCount = 8;
        private const byte _cellSize = 60;
        private const short _mapSize = _cellsCount * _cellSize;

        public Map()
        {
        }

        public void InitMap(Form thisForm)
        {

            for (int i = 0; i <= _cellsCount; i++)
            {
                PictureBox pic = new PictureBox
                {
                    BackColor = Color.Black,
                    Location = new Point(0, _cellSize * i),
                    Size = new Size(_mapSize, 1)
                };
                pic.SendToBack();
                thisForm.Controls.Add(pic);
            }

            for (int i = 0; i <= _cellsCount; i++)
            {
                PictureBox pic = new PictureBox
                {
                    BackColor = Color.Black,
                    Location = new Point(_cellSize * i, 0),
                    Size = new Size(1, _mapSize)
                };
                pic.SendToBack();
                thisForm.Controls.Add(pic);
            }
        }

        public byte GetCellsCount()
        {
            return _cellsCount;
        }

        public byte GetCellsSize()
        {
            return _cellSize;
        }

        public short GetMapSize()
        {
            return _mapSize;
        }
    }
}
