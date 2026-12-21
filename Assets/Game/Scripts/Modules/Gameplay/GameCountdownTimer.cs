using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class GameCountdownTimer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField, Min(1f)] private float _countdownSeconds = 60f;

        private float _currentCountdown = 0f;
        private int _previousFlooredCountdown;
        private bool _isActive;

        private void Awake()
        {
            _currentCountdown = _countdownSeconds;
            _previousFlooredCountdown = (int)_countdownSeconds;
            _isActive = true;
        }

        private void Update()
        {
            TickCountdown();
        }

        private void TickCountdown()
        {
            if (!_isActive) return;
            
            _currentCountdown -= Time.deltaTime;
            
            int flooredCountdown = Mathf.FloorToInt(_currentCountdown);
            if (flooredCountdown != _previousFlooredCountdown)
            {
                _previousFlooredCountdown = flooredCountdown;
                Debug.Log($"Countdown changed: {flooredCountdown}");
            }
                
            if (_currentCountdown <= 0f)
            {
                _isActive = false;
                // TODO: Switch to game over state.
            }
        }
    }
}