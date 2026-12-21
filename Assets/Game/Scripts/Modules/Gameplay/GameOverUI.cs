using TMPro;
using UnityEngine;

namespace GDPP3.UJIKOM.Gameplay
{
    public class GameOverUI : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private TextMeshProUGUI _scoreText;

        public void Bind(int score)
        {
            if (_scoreText) _scoreText.SetText("SCORE: {0}", score);
            gameObject.SetActive(true);
        }
    }
}