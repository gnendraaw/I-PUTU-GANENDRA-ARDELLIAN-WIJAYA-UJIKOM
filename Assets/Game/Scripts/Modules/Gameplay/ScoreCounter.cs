using GDPP3.UJIKOM.Animals;
using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class ScoreCounter : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _animalDeathScore = 1;
        [SerializeField] private int _passedAnimalScoreCut = 3;
        [SerializeField] private bool _canBeMinus = false;
        
        private int _runningScore = 0;

        public int RunningScore => _runningScore;

        private void OnEnable()
        {
            RunningAnimal.OnAnyAnimalDead += HandleAnimalDead;
            RunningAnimal.OnAnyAnimalPassed += HandleAnyAnimalPassed;
        }

        private void HandleAnyAnimalPassed()
        {
            SetScore(_runningScore - _passedAnimalScoreCut);
        }

        private void HandleAnimalDead()
        {
            SetScore(_runningScore + _animalDeathScore);
        }

        private void SetScore(int value)
        {
            _runningScore = !_canBeMinus ? Mathf.Max(0, value) : value;
            Debug.Log($"Running score: {_runningScore}");
        }

        private void OnDisable()
        {
            RunningAnimal.OnAnyAnimalDead -= HandleAnimalDead;
            RunningAnimal.OnAnyAnimalPassed -= HandleAnyAnimalPassed;
        }
    }
}
