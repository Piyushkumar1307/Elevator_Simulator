using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderButton : MonoBehaviour
{
    [SerializeField] private string sceneName;

    // Use this in Button -> OnClick()
    public void LoadScene()
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("SceneLoaderButton: sceneName is empty.");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    // Optional overload if you want to call with a name from code.
    public void LoadSceneByName(string targetSceneName)
    {
        if (string.IsNullOrWhiteSpace(targetSceneName))
        {
            Debug.LogWarning("SceneLoaderButton: targetSceneName is empty.");
            return;
        }

        SceneManager.LoadScene(targetSceneName);
    }
}
