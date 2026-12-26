using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    public Slider progressBar;
    public Text progressText;
    public int sceneIndex;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(AnimateProgressBar());
        StartCoroutine(LoadScene(sceneIndex));
    }

    private IEnumerator AnimateProgressBar()
    {
      const float fullTime = 1;
      float currentTime = 0;

      while (currentTime < fullTime)
      {
        int progress = (int)(currentTime / fullTime * 100);
        progressText.text = $"{progress}%";
        progressBar.value = progress;
        currentTime += Time.deltaTime;
        yield return null;
      }
    }

    private IEnumerator LoadScene(int sceneIndex)
    {
      yield return new WaitForSeconds(0.1f);

      AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
      operation.allowSceneActivation = false;

      while (!operation.isDone)
      {
        if (operation.progress >= 0.9f)
        {
          operation.allowSceneActivation = true;
        }
        yield return null;
      }
    }
}
