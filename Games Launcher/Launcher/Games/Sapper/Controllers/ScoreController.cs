using System.Windows.Forms;

namespace SapperGame
{
    class ScoreController
    {
        private static int _score;
        private static int _bestScore;
        private static Label _bestScoreForPlayer;
        private static Label _scoreForPlayer;

        public ScoreController(Label bestScoreForPlayer, Label scoreForPlayer)
        {
            _score = 0;

            _bestScoreForPlayer = bestScoreForPlayer;
            _scoreForPlayer = scoreForPlayer;

            _bestScore = DataBase.Score.GetOrAddPlayerScore(Game.GetNickName().Text, "playerstopsapper");

            bestScoreForPlayer.Text = _bestScore.ToString();
            scoreForPlayer.Text = _score.ToString();
        }

        public static void UpdateScore()
        {
            if (_score > _bestScore)
            {
                _bestScore = _score;
                _bestScoreForPlayer.Text = _bestScore.ToString();
            }

            _scoreForPlayer.Text = _score.ToString();
        }

        public static void SaveScore(Label nickName)
        {
            DataBase.Score.UpdateScore(nickName.Text, _bestScore, "playerstopsapper");
        }

        public static void ResetScore()
        {
            _score = 0;
        }

        public static void UpScore()
        {
            _score++;
        }
    }
}
