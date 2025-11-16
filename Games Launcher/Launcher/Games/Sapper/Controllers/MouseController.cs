using System.Media;
using System.Windows.Forms;
using Games_Launcher.Games;
using Games_Launcher.Properties;
using System.Drawing;
using Games_Launcher;

namespace SapperGame
{
    class MouseController
    {
        private static byte _currentPictureToSet = 0;
        private static Point _firstCoord; 
        private static bool _isFirstStep;

        public MouseController()
        {
            _isFirstStep = true;
        }

        public static void OnButtonPressedMouse(object sender, MouseEventArgs e)
        {
            SoundPlayer click = new SoundPlayer(Resources.click);
            click.Play();

            Button pressedButton = sender as Button;
            switch (e.Button.ToString())
            {
                case "Right":
                    OnRightButtonPressed(pressedButton);
                    break;
                case "Left":
                    OnLeftButtonPressed(pressedButton);
                    break;
            }
        }

        public static void OnRightButtonPressed(Button pressedButton)
        {
            _currentPictureToSet++;
            _currentPictureToSet %= 3;
            int posX = 0;
            int posY = 0;
            switch (_currentPictureToSet)
            {
                case 0:
                    posX = 0;
                    posY = 0;
                    break;
                case 1:
                    posX = 0;
                    posY = 2;
                    break;
                case 2:
                    posX = 2;
                    posY = 2;
                    break;
            }
            pressedButton.Image = GetImage.FindNeededImage(posX, posY);
        }

        private static void OnLeftButtonPressed(Button pressedButton)
        {
            pressedButton.Enabled = false;
            int iButton = pressedButton.Location.Y / Map.GetCellSize();
            int jButton = pressedButton.Location.X / Map.GetCellSize();
            if (_isFirstStep)
            {
                _firstCoord = new Point(jButton, iButton);
                Bombs.SeedBombs();
                Bombs.CountCellBomb();
                _isFirstStep = false;
            }
            Map.OpenCells(iButton, jButton);

            if (Map.GetMap()[iButton, jButton] == -1)
            {
                SoundPlayer gameOver = new SoundPlayer(Resources.game_over_sound);
                gameOver.Play();

                Bombs.ShowAllBombs(iButton, jButton);
                ScoreController.SaveScore(Game.GetNickName());

                ScoreController.ResetScore();
                DialogResult playAgain = MessageBox.Show("Вы проиграли!\n\nХотите попробовать ещё раз?", "Поражение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (playAgain == DialogResult.Yes)
                {
                    Game.GetForm().Close();
                    ScreenSapper sapper = new ScreenSapper();
                    sapper.Show();
                }
                else
                {
                    Game.GetForm().Close();
                    GamesLauncher launcher = new GamesLauncher();
                    launcher.Show();
                }
            }
        }
        
        public static Point GetFirstCoord()
        {
            return _firstCoord;
        }
    }
}
