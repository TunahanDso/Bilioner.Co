using UnityEngine.SceneManagement;

namespace BilionerCo.Core
{
    public static class SceneLoader
    {
        public static void LoadBootstrap()
        {
            SceneManager.LoadScene(GameConstants.BootstrapSceneName);
        }

        public static void LoadMainMenu()
        {
            SceneManager.LoadScene(GameConstants.MainMenuSceneName);
        }
    }
}