using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Advertisements;
using UnityEngine.SceneManagement;

public class AdsInitializer : MonoBehaviour, IUnityAdsInitializationListener
{
    string _androidGameId;
    string _iOSGameId;
    [SerializeField] bool _testMode = true;
    private string _gameId;
    InterstitialAdExample intAdUnity;

    void Awake()
    {
        //_androidGameId = PlayerPrefs.GetString("UnityAndroidId");
        //_iOSGameId = PlayerPrefs.GetString("UnityIosId");
        //InitializeAds();

        intAdUnity = this.gameObject.GetComponent<InterstitialAdExample>();
    }
    private void Start()
    {
        _androidGameId = PlayerPrefs.GetString("UnityAndroidId");
        _iOSGameId = PlayerPrefs.GetString("UnityIosId");
        InitializeAds();
    }
    public void InitializeAds()
    {
#if UNITY_IOS
            _gameId = _iOSGameId;
#elif UNITY_ANDROID
        _gameId = _androidGameId;
#elif UNITY_EDITOR
            _gameId = _androidGameId; //Only for testing the functionality in the Editor
#endif
        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(_gameId, _testMode, this);
        }
    }


    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");

        AdsManipulation.Instance.canShowIntUnityAds = true;
        AdsManipulation.Instance.canShowRewardUnityAds = true;

        this.gameObject.GetComponent<InterstitialAdExample>().LoadAd();
        this.gameObject.GetComponent<RewardedAdsButton>().LoadAd();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }
}