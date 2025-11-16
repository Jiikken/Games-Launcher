using System.Windows.Forms;

namespace SapperGame
{
    class Map
    {
        private protected static readonly int[,] _map = new int[_mapSize, _mapSize];

        private protected const byte _mapSize = 8;
        private protected const byte _cellSize = 60;

        private static readonly Button[,] buttons = Buttons.GetButtons(); 

        public Map()
        {
            for (int i = 0; i < _mapSize; i++)
            {
                for (int j = 0; j < _mapSize; j++)
                {
                    _map[i, j] = 0;
                }
            }
        }

        public static void OpenCell(int i, int j)
        {
            buttons[i, j].Enabled = false;
            switch (_map[i, j])
            {
                case 1:
                    buttons[i, j].Image = GetImage.FindNeededImage(1, 0);
                    break;
                case 2:
                    buttons[i, j].Image = GetImage.FindNeededImage(2, 0);
                    break;
                case 3:
                    buttons[i, j].Image = GetImage.FindNeededImage(3, 0);
                    break;
                case 4:
                    buttons[i, j].Image = GetImage.FindNeededImage(4, 0);
                    break;
                case 5:
                    buttons[i, j].Image = GetImage.FindNeededImage(0, 1);
                    break;
                case 6:
                    buttons[i, j].Image = GetImage.FindNeededImage(1, 1);
                    break;
                case 7:
                    buttons[i, j].Image = GetImage.FindNeededImage(2, 0);
                    break;
                case 8:
                    buttons[i, j].Image = GetImage.FindNeededImage(3, 1);
                    break;
                case -1:
                    buttons[i, j].Image = GetImage.FindNeededImage(1, 2);
                    break;
                case 0:
                    buttons[i, j].Image = GetImage.FindNeededImage(0, 0);
                    break;
            }
        }

        public static void OpenCells(int i, int j)
        {
            OpenCell(i, j);

            if (_map[i, j] > 0)
            {
                ScoreController.UpScore();
                ScoreController.UpdateScore();
                Game.CheckVicroty();
                ScoreController.SaveScore(Game.GetNickName());
                return;
            }

            for (int k = i - 1; k < i + 2; k++)
            {
                for (int l = j - 1; l < j + 2; l++)
                {
                    if (!IsInBorder(k, l))
                    {
                        continue;
                    }
                    if (!buttons[k, l].Enabled)
                    {
                        continue;
                    }
                    if (_map[k, l] == 0)
                    {
                        OpenCell(k, l);
                    }
                    else if (_map[k, l] == -1)
                    {
                        return;
                    }
                    else if (_map[k, l] > 0)
                    {
                        OpenCell(k, l);
                        ScoreController.UpScore();
                        ScoreController.UpdateScore();
                        ScoreController.SaveScore(Game.GetNickName());
                    }
                }
            }
            Game.CheckVicroty();
        }

        public static bool IsInBorder(int i, int j)
        {
            if (i < 0 || j < 0 || j > _mapSize - 1 || i > _mapSize - 1)
            {
                return false;
            }
            return true;
        }

        public static byte GetMapSize()
        {
            return _mapSize;
        }

        public static byte GetCellSize()
        {
            return _cellSize;
        }

        public static int[,] GetMap()
        {
            return _map;
        }
    }
}
