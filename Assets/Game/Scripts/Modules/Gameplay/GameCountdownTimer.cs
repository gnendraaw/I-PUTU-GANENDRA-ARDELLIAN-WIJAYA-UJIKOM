using System;
using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class GameCountdownTimer : MonoBehaviour
    {
        public static event Action OnCountdownFinished = delegate { };
        public static event Action<int, int> OnCountdownChanged = delegate { };

        [Header("Settings")]
        [SerializeField, Min(1f)] private float _countdownSeconds = 60f;

        private float _currentCountdown = 0f;
        private int _previousFlooredCountdown;
        private bool _isActive;
        
        public float CurrentCountdown => _currentCountdown;
        public int PreviousFlooredCountdown => _previousFlooredCountdown;
        public bool IsActive => _isActive;

        private void Awake()
        {
            _currentCountdown = _countdownSeconds;
            _previousFlooredCountdown = (int)_countdownSeconds;
            _isActive = true;
        }

        private void Start()
        {
            OnCountdownChanged?.Invoke(_previousFlooredCountdown, _previousFlooredCountdown);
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
                OnCountdownChanged?.Invoke(_previousFlooredCountdown, flooredCountdown);
                
                _previousFlooredCountdown = flooredCountdown;
                Debug.Log($"Countdown changed: {flooredCountdown}");
            }
                
            if (_currentCountdown <= 0f)
            {
                _isActive = false;
                OnCountdownFinished?.Invoke();
            }
        }
    }
}