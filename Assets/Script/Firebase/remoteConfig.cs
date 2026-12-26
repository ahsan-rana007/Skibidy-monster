using Firebase.Extensions;
using Firebase.RemoteConfig;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[Serializable]
public class ConfigData
{
    public string adUnitRewardApplovin;
    public string adUnitIntApplovin;
    public string adUnitBannerApplovin;
    public string androidGameIdUnityAds;
    public string IOsGameIdUnityAds;
    public int mediationEnable;
    public int AdsPriority;
}

public class remoteConfig : MonoBehaviour
{
    public ConfigData allConfigData;

    public string rewardAd;
    public string intAd;
    public string bannerId;
    public string unityAndroid;
    public string unityIos;

    public int mediation;
    public int priority;
    //public RemoteConfigVisuals visuals;

    private void Awake()
    {
        settingPrefsVal();
        //visuals = this.gameObject.GetComponent<RemoteConfigVisuals>(); 
        print("json:" + JsonUtility.ToJson(allConfigData));
        CheckRemoteConfigValues();
    }

    public Task CheckRemoteConfigValues()
    {
        settingPrefsVal();
        Debug.Log("Fetching data...");
        Task fetchTask = FirebaseRemoteConfig.DefaultInstance.FetchAsync(TimeSpan.Zero);
        
        return fetchTask.ContinueWithOnMainThread(FetchComplete);
    }
    private void FetchComplete(Task fetchTask)
    {

        if (!fetchTask.IsCompleted)
        {
            Debug.LogError("Retrieval hasn't finished.");
            return;
        }

        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        var info = remoteConfig.Info;
        if (info.LastFetchStatus != LastFetchStatus.Success)
        {
            Invoke("error", 5.0f);
            Debug.LogError($"{nameof(FetchComplete)} was unsuccessful\n{nameof(info.LastFetchStatus)}: {info.LastFetchStatus}");
            return;
        }

        // Fetch successful. Parameter values must be activated to use.
        remoteConfig.ActivateAsync()
          .ContinueWithOnMainThread(
            task => {
                Debug.Log($"Remote data loaded and ready for use. Last fetch time {info.FetchTime}.");

                string configData = remoteConfig.GetValue("all_Ads_data").StringValue;
                allConfigData = JsonUtility.FromJson<ConfigData>(configData);

                SettingPrefsValue();
                Debug.Log(allConfigData.adUnitIntApplovin + " " + allConfigData.androidGameIdUnityAds);

            });
    }

    void SettingPrefsValue()
    {
        PlayerPrefs.SetString("RewardAdId", allConfigData.adUnitRewardApplovin);
        PlayerPrefs.SetString("IntAdId", allConfigData.adUnitIntApplovin);
        PlayerPrefs.SetString("BannerAdId", allConfigData.adUnitBannerApplovin);

        PlayerPrefs.SetString("UnityAndroidId", allConfigData.androidGameIdUnityAds);
        PlayerPrefs.SetString("UnityIosId", allConfigData.IOsGameIdUnityAds);

        PlayerPrefs.SetInt("isMediation", allConfigData.mediationEnable);
        PlayerPrefs.SetInt("adsPriorit", allConfigData.AdsPriority);
    }

    void settingPrefsVal()
    {
        PlayerPrefs.SetString("RewardAdId", rewardAd);
        PlayerPrefs.SetString("IntAdId", intAd);
        PlayerPrefs.SetString("BannerAdId", bannerId);

        PlayerPrefs.SetString("UnityAndroidId", unityAndroid);
        PlayerPrefs.SetString("UnityIosId", unityIos);

        PlayerPrefs.SetInt("isMediation", mediation);
        PlayerPrefs.SetInt("adsPriorit", priority);
    }

    void error()
    {
        //visuals.internetNotConnected();
    }

    private void Connected()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void retryButton()
    {
        Application.Quit();


    }


}