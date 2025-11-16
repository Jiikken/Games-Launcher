using System.Windows.Forms;

namespace SnakeGame
{
    class Score
    {
        private static int _bestScore, _score;
        private static Label _scoreLabel, _bestScoreLabel;

        public Score(string nickName, Label bestScore, Label score)
        {
            _bestScore = DataBase.Score.GetOrAddPlayerScore(nickName, "playerstopsnake");

            _scoreLabel = score;
            _bestScoreLabel = bestScore;
            bestScore.Text = _bestScore.ToString();
            score.Text = _score.ToString();
        }

        public void UpdateScore()
        {
            _score += 10;
            _scoreLabel.Text = $"{_score}";

            SetBestScore();
        }

        private void SetBestScore()
        {
            if (_score > _bestScore)
            {
                _bestScore = _score;
                _bestScoreLabel.Text = _bestScore.ToString();
            }
        }

        public void SaveScore(Label nickName)
        {
            DataBase.Score.UpdateScore(nickName.Text, _bestScore, "playerstopsnake");
        }

        public void ResetScore()
        {
            _score = 0;
        }

        public static int GetScore()
        {
            return _score;
        }

        public static int GetBestScore()
        {
            return _bestScore;
        }
    }
}
