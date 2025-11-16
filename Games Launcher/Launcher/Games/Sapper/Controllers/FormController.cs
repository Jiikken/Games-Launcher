using System.Windows.Forms;
using Games_Launcher;

namespace SapperGame
{
    class FormController
    {
        public static void HandlerButtons(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                ExitToLauncher(Game.GetNickName(), Game.GetForm());
            }
        }

        public static void ExitToLauncher(Label nickName, Form thisForm)
        {
            DialogResult exitToLauncher = MessageBox.Show("Вы действительно хотите выйти в лаунчер?\n\nТекущий счёт будет утерян, а лучший сохранён", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (exitToLauncher == DialogResult.Yes)
            {
                ScoreController.SaveScore(nickName);
                thisForm.Close();
                GamesLauncher launcher = new GamesLauncher();
                launcher.Show();
            }
        }
    }
}
