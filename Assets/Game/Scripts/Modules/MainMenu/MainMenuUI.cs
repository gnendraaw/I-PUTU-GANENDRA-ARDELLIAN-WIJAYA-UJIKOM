using UnityEngine;
using UnityEngine.SceneManagement;

namespace GDPP3.UJIKOM.MainMenu
{
    public class MainMenuUI : MonoBehaviour
    {
        private void Start()
        {
            Time.timeScale = 1f;
        }
        
        public void Play()
        {
            SceneManager.LoadScene("Gameplay");
        }
        
        public void Exit()
        {
            Application.Quit();
        }
    }
}
