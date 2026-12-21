using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GDPP3.UJIKOM.Gameplay
{
    public class GameplayManager : MonoBehaviour
    {
        public static event Action OnGameOver = delegate { };
        
        [Header("Cameras")]
        [SerializeField] private Camera _gameplayCamera;
        [SerializeField] private Camera _gameOverCamera;

        [Header("References")]
        [SerializeField] private AnimalsSpawner _spawner;
        [SerializeField] private ScoreCounter _scoreCounter;
        
        [Header("UI References")]
        [SerializeField] private GameplayUI _gameplayUI;
        [SerializeField] private GameOverUI _overUI;
        [SerializeField] private GameObject _pausedUI;

        private bool _isPlaying = true;
        public bool IsPaused { get; private set; }
        
        private void OnEnable()
        {
            GameCountdownTimer.OnCountdownFinished += HandleCountdownFinished;
        }

        private void Start()
        {
            _isPlaying = true;
            if (_pausedUI) _pausedUI.SetActive(false);
            if (_overUI) _overUI.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current.escapeKey.isPressed && _isPlaying)
            {
                if (_pausedUI) _pausedUI.SetActive(true);
                Time.timeScale = 0f;
                IsPaused = true;
            }
        }

        public void Unpause()
        {
            Time.timeScale = 1f;
            if (_pausedUI) _pausedUI.SetActive(false);
            IsPaused = false;
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        private void HandleCountdownFinished()
        {
            GameOver();
        }

        public void GameOver()
        {
            _spawner.ClearAndInactive();
            _gameplayCamera.enabled = false;
            _gameOverCamera.enabled = true;
            
            if (_gameplayUI) _gameplayUI.gameObject.SetActive(false);
            if (_overUI) _overUI.Bind(_scoreCounter ? _scoreCounter.RunningScore : 0);

            OnGameOver?.Invoke();
        }

        private void OnDisable()
        {
            GameCountdownTimer.OnCountdownFinished -= HandleCountdownFinished;
        }
    }
}