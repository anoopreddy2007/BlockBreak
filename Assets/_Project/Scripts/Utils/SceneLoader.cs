using UnityEngine;
using UnityEngine.SceneManagement;
using Blockbreak.Core;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Clean scene transition helper that resets timeScale and static GameEvents before loading.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public void LoadSceneByName(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            Time.timeScale = 1f;
            GameEvents.ResetAll();
            SceneManager.LoadScene(sceneName);
        }

        public void ReloadCurrentScene()
        {
            Time.timeScale = 1f;
            GameEvents.ResetAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
