using System.Drawing;
using System.Windows.Forms;

namespace SapperGame
{
    class Buttons : Map
    {
        private static readonly Button[,] _buttons = new Button[_mapSize, _mapSize];

        public Buttons(Form form)
        {
            for (int i = 0; i < _mapSize; i++)
            {
                for (int j = 0; j < _mapSize; j++)
                {
                    Button button = new Button()
                    {
                        Location = new Point(j * _cellSize, i * _cellSize),
                        Size = new Size(_cellSize, _cellSize),
                        Image = GetImage.FindNeededImage(0, 0),
                    };
                    button.MouseUp += new MouseEventHandler(MouseController.OnButtonPressedMouse);
                    form.Controls.Add(button);
                    _buttons[i, j] = button;
                }
            }
        }

        public static Button[,] GetButtons()
        {
            return _buttons;
        }
    }
}
