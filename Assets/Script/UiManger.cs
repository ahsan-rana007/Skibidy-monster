using System.Collections;
using UnityEngine;

public class UiManger : MonoBehaviour
{
    public GameObject Panel;
     
    // Start is called before the first frame update
    void Start()
    {

        StartCoroutine(PanelOff());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator PanelOff()
    {
        Panel.SetActive(true);
        yield return new WaitForSeconds(5);
        Panel.SetActive(false);
    }

    public void Retry()
    {
        AdsManipulation.Instance.rewardedAdSelection(1);
    }

    public void gotoHome()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void ShowAds()
    {
        // print("dkfhjsdjfhk");
        //Debug.Log("show interstitial ad");
        AdsManipulation.Instance.interstitialAdSelection();
        //Ad_Manager.instance.Show_Interstitial();
        // EasyAds.instance?.ShowInterstitial();
    }

}
