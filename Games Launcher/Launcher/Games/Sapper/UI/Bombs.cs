using System;

namespace SapperGame
{
    class Bombs : Map
    {
        public static void SeedBombs()
        {
            Random r = new Random();
            int amountBombs = r.Next(5, 10);

            for (int i = 0; i < amountBombs; i++)
            {
                int posI = r.Next(0, _mapSize - 1);
                int posJ = r.Next(0, _mapSize - 1);

                while (_map[posI, posJ] == -1 || (Math.Abs(posI - MouseController.GetFirstCoord().Y) <= 1 && (Math.Abs(posJ - MouseController.GetFirstCoord().X) <= 1)))
                {
                    posI = r.Next(0, _mapSize - 1);
                    posJ = r.Next(0, _mapSize - 1);
                }

                _map[posI, posJ] = -1;
            }
        }

        public static void ShowAllBombs()
        {
            for (int i = 0; i < _mapSize; i++)
            {
                for (int j = 0; j < _mapSize; j++)
                {
                    if (_map[i, j] == -1)
                    {
                        Buttons.GetButtons()[i, j].Image = GetImage.FindNeededImage(3, 2);
                    }
                }
            }
        }

        public static void ShowAllBombs(int iBomb, int jBomb)
        {
            for (int i = 0; i < _mapSize; i++)
            {
                for (int j = 0; j < _mapSize; j++)
                {
                    if (i == iBomb && j == jBomb)
                    {
                        continue;
                    }
                    if (_map[i, j] == -1)
                    {
                        Buttons.GetButtons()[i, j].Enabled = true;
                        Buttons.GetButtons()[i, j].Image = GetImage.FindNeededImage(3, 2);
                    }
                }
            }
        }

        public static void CountCellBomb()
        {
            for (int i = 0; i < _mapSize; i++)
            {
                for (int j = 0; j < _mapSize; j++)
                {
                    if (_map[i, j] == -1)
                    {
                        for (int k = i - 1; k < i + 2; k++)
                        {
                            for (int l = j - 1; l < j + 2; l++)
                            {
                                if (!IsInBorder(k, l) || _map[k, l] == -1)
                                {
                                    continue;
                                }
                                _map[k, l] = _map[k, l] + 1;
                            }
                        }
                    }
                }
            }
        }
    }
}
