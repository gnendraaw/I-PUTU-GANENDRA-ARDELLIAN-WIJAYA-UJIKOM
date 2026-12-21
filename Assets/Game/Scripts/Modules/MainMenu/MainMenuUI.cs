using UnityEngine;
using UnityEngine.SceneManagement;

namespace GDPP3.UJIKOM.MainMenu
{
    public class MainMenuUI : MonoBehaviour
    {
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
