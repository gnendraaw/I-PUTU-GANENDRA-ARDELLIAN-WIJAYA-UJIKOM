using System;
using GDPP3.UJIKOM.Animals;
using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class ScoreCounter : MonoBehaviour
    {
        public static event Action<int, int> OnScoreChanged = delegate { };
        
        [Header("Settings")]
        [SerializeField] private int _animalDeathScore = 1;
        [SerializeField] private int _passedAnimalScoreCut = 3;
        [SerializeField] private bool _canBeMinus = false;

        [Header("Refs")]
        [SerializeField] private AudioSource _animalDeadSFX;
        
        private int _runningScore = 0;

        public int RunningScore => _runningScore;

        private void OnEnable()
        {
            RunningAnimal.OnAnyAnimalDead += HandleAnimalDead;
            RunningAnimal.OnAnyAnimalPassed += HandleAnyAnimalPassed;
        }

        private void Start()
        {
            OnScoreChanged?.Invoke(_runningScore, _runningScore);
        }

        private void HandleAnyAnimalPassed()
        {
            SetScore(_runningScore - _passedAnimalScoreCut);
        }

        private void HandleAnimalDead()
        {
            SetScore(_runningScore + _animalDeathScore);
            if (_animalDeadSFX) _animalDeadSFX.Play();
        }

        private void SetScore(int value)
        {
            _runningScore = !_canBeMinus ? Mathf.Max(0, value) : value;
            OnScoreChanged?.Invoke(_runningScore, _runningScore);
        }

        private void OnDisable()
        {
            RunningAnimal.OnAnyAnimalDead -= HandleAnimalDead;
            RunningAnimal.OnAnyAnimalPassed -= HandleAnyAnimalPassed;
        }
    }
}
