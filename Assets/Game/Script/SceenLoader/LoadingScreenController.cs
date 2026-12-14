using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using MagicPigGames;

public class LoadingScreenController : MonoBehaviour
{
    [SerializeField]
    private HorizontalProgressBar _progressBar;

    [SerializeField]
    private float _minLoadingTime = 3f;

    private void Start()
    {
        StartCoroutine(LoadSceneAsync());
    }

    private IEnumerator LoadSceneAsync()
    {
        _progressBar.SetProgress(0f);

        string scene = SceneLoader.TargetScene;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(scene);

        operation.allowSceneActivation = false;

        float elapsedTime = 0f;

        while (operation.progress < 0.9f ||
               elapsedTime < _minLoadingTime)
        {
            elapsedTime += Time.deltaTime;

            float realProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            float timeProgress =
                Mathf.Clamp01(elapsedTime / _minLoadingTime);

            float progress =
                Mathf.Min(realProgress, timeProgress);

            _progressBar.SetProgress(progress);

            yield return null;
        }

        _progressBar.SetProgress(1f);

        yield return new WaitForSeconds(0.3f);

        operation.allowSceneActivation = true;
    }
}