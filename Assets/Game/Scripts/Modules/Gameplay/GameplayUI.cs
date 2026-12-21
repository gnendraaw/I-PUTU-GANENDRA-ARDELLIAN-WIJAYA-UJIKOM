using TMPro;
using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class GameplayUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _countdownText;

        [Header("References")]
        [SerializeField] private GameCountdownTimer _countdownTimer;
        [SerializeField] private ScoreCounter _scoreCounter;

        private void OnEnable()
        {
            GameCountdownTimer.OnCountdownChanged += HandleCountdownChanged;
            ScoreCounter.OnScoreChanged += HandleScoreChanged;
        }

        private void HandleScoreChanged(int previous, int current)
        {
            if (_scoreText) UpdateScoreText(current);
        }

        private void Start()
        {
            if (_countdownTimer) UpdateCountdownText(_countdownTimer.PreviousFlooredCountdown);
            if (_scoreCounter) UpdateScoreText(_scoreCounter.RunningScore);
        }

        private void HandleCountdownChanged(int previous, int current)
        {
            UpdateCountdownText(current);
        }

        private void UpdateScoreText(int value)
        {
            _scoreText.SetText("SCORE: {0}", value);
        }

        private void UpdateCountdownText(int value)
        {
            _countdownText.SetText("TIMER: {0}", value);
        }

        private void OnDisable()
        {
            GameCountdownTimer.OnCountdownChanged -= HandleCountdownChanged;
            ScoreCounter.OnScoreChanged -= HandleScoreChanged;
        }
    }
}