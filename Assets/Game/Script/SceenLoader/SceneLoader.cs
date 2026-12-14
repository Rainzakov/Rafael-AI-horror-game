
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static string TargetScene { get; private set; }

    public void LoadScene(string scene)
    {
        Time.timeScale = 1f;

        TargetScene = scene;
        SceneManager.LoadScene("LoadingScreen");
    }

    public void Exit()
    {
        Application.Quit();
    }
}
