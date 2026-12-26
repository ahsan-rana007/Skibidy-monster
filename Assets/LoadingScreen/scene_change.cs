using UnityEngine;
using UnityEngine.SceneManagement;

public class scene_change : MonoBehaviour
{

    public void change_Scene()
    {
        SceneManager.LoadScene(2);
        //show_Ad();
        //if (AdsManager.instance.canShowAd())
        //{
        //    show_Ad();
        //}
        //else
        //{
        //    SceneManager.LoadScene(2);
        //}
    }


    public void quitApp()
    {
        Application.Quit();
    }


    public void linkLeadingButtons(string link)
    {
        Application.OpenURL(link);
    }
}
