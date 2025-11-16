using System.Media;
using System.Windows.Forms;
using Games_Launcher.Games;
using Games_Launcher.Properties;

namespace SapperGame
{
    public class Game
    {
        private static Label _nickName;
        private static Form _form;

        private static Map _map;
        private static Buttons _buttons;
        private static ScoreController _scoreController;
        private static MouseController _mouseController;
        public static void Init(Form current, Label labelScore, Label labelBestScore, Label labelNickName)
        {
            _nickName = labelNickName;
            _nickName.Text = DataBase.Login.GetLoginByHWID();
            _form = current;

            _map = new Map();
            _mouseController = new MouseController();
            _buttons = new Buttons(_form);
            _scoreController = new ScoreController(labelBestScore, labelScore);

            current.KeyDown += new KeyEventHandler(FormController.HandlerButtons);
        }

        public static Label GetNickName()
        {
            return _nickName;
        }

        public static Form GetForm()
        {
            return _form;
        }

        public static void CheckVicroty()
        {
            int otherObj = 0;
            int enabledButtons = 0;

            for (int k = 0; k < Map.GetMapSize(); k++)
            {
                for (int l = 0; l < Map.GetMapSize(); l++)
                {
                    if (Map.GetMap()[k, l] >= 0)
                    {
                        otherObj++;
                    }
                    if (!Buttons.GetButtons()[k, l].Enabled)
                    {
                        enabledButtons++;
                    }
                }
            }

            if (enabledButtons == otherObj)
            {
                SoundPlayer victorySound = new SoundPlayer(Resources.victory_sound);
                victorySound.Play();
                ScoreController.SaveScore(_nickName);
                Bombs.ShowAllBombs();
                MessageBox.Show($"Вы выиграли! Можете продолжать, чтобы увеличить свой рекорд", "Победа!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _form.Close();
                ScreenSapper sapper = new ScreenSapper();
                sapper.Show();
            }
        }
    }
}
 