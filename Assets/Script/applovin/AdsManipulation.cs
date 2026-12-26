using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdsManipulation : MonoBehaviour
{
    // applovin ids
    [Header("Applovin IDs")]
    public string adUnitId ;
    public string adUnitIdInt ;
    public string adUnitIdBanner ;

    //unity ids
    [Header("Unity IDs")]
    public string AndroidGameId ;
    public string IOsGameId;

    InterstitialAdExample interstitalUnity;
    RewardedAdsButton rewardedUnity;
    ApplovinAds appLovinAds;

    public static AdsManipulation Instance;
    [HideInInspector] public bool canShowIntUnityAds;
    [HideInInspector] public bool canShowRewardUnityAds;

    public int isMediation;        // 0 = off , 1 = on
    public int adsPriority;         // 0 = unity ads, 1 = applovin ads

    private void Awake()
    {
        Instance = this;

        adUnitId = PlayerPrefs.GetString("RewardAdId");
        adUnitIdInt = PlayerPrefs.GetString("IntAdId");
        adUnitIdBanner = PlayerPrefs.GetString("BannerAdId");

        AndroidGameId = PlayerPrefs.GetString("UnityAndroidId");
        IOsGameId = PlayerPrefs.GetString("UnityIosId");

        isMediation = PlayerPrefs.GetInt("isMediation");
        adsPriority = PlayerPrefs.GetInt("adsPriorit");



        // initializing checks for unity
        //canShowRewardUnityads = false;
        //canshowintunityads = false;


        // load all ad units
        //MaxSdk.LoadRewardedAd(adUnitId);
        //MaxSdk.LoadInterstitial(adUnitIdInt);



        // assigning ads scripts
        interstitalUnity = this.gameObject.GetComponent<InterstitialAdExample>();
        rewardedUnity = this.gameObject.GetComponent<RewardedAdsButton>();
        appLovinAds = this.gameObject.GetComponent<ApplovinAds>();

    }

    public void interstitialAdSelection(int i = 0)
    {
        Debug.Log(isMediation);
        string adUnitMax = PlayerPrefs.GetString("IntAdId");

        // if mediation has been added after uploaded
        if (isMediation == 1)
        {
            //if all ads provider can show ads
            if (AdsManager.instance.canShowAds() && MaxSdk.IsInterstitialReady(adUnitMax) && canShowIntUnityAds)
            {
                if (adsPriority == 0)
                {
                    interstitalUnity.ShowAd();
                    return;
                }
                if (adsPriority == 1)
                {
                    appLovinAds.showInterstitial();
                    return;
                }
                if (adsPriority == 2)
                {
                    AdsManager.instance.showInterstitialAd(i);
                    return;
                }
            }

            //if applovin can show ads
            if (MaxSdk.IsInterstitialReady(adUnitMax))
            {
                appLovinAds.showInterstitial();
                return;
            }

            //if admob can show ads
            if (AdsManager.instance.canShowAds())
            {
                AdsManager.instance.showInterstitialAd(i);
                return;
            }

            // if unity ads can show ads
            if (canShowIntUnityAds)
            {
                interstitalUnity.ShowAd();
                return;
            }

        }

        // if first time uploading
        if (isMediation == 0)
        {
            interstitalUnity.ShowAd();
        }

        if (isMediation == 2)
        {
            appLovinAds.showInterstitial();
        }

        if (isMediation == 3)
        {
            AdsManager.instance.showInterstitialAd(i);
        }
    }


    public void rewardedAdSelection(int rewardType)
    {
        string adUnitMax = PlayerPrefs.GetString("RewardAdId");

        // if the game has already been uploaded
        if (isMediation == 1)
        {
            //if all ads provider can show ads
            if (AdsManager.instance.canShowAdsReward() && MaxSdk.IsInterstitialReady(adUnitMax) && canShowIntUnityAds)
            {
                if (adsPriority == 0)
                {
                    selectRewardType(rewardType, "unity");
                    return;
                }
                if (adsPriority == 1)
                {
                    selectRewardType(rewardType, "applovin");
                    return;
                }
                if (adsPriority == 2)
                {
                    selectRewardType(rewardType, "admob");
                    return;
                }
            }

            // for ads selection single handed

            if (MaxSdk.IsRewardedAdReady(adUnitMax))
            {
                selectRewardType(rewardType, "applovin");
                return;
            }
            if (AdsManager.instance.canShowAdsReward())
            {
                selectRewardType(rewardType, "admob");
                return;
            }
            if (canShowRewardUnityAds)
            {
                selectRewardType(rewardType, "unity");
                return;
            }
        }

        // if the game is being uploaded for the first time
        if (isMediation == 0)
        {
            selectRewardType(rewardType, "unity");
        }

        if (isMediation == 2)
        {
            selectRewardType(rewardType, "applovin");
        }

        if (isMediation == 3)
        {
            selectRewardType(rewardType, "admob");
        }


    }


    public void selectRewardType(int  rewardType, string adsProvider)
    {
        if(adsProvider == "unity")
        {
            PlayerPrefs.SetInt("UnityAds", rewardType);
            rewardedUnity.ShowAd();
        }
        if(adsProvider == "applovin")
        {
            PlayerPrefs.SetInt("rewardType", rewardType);
            appLovinAds.showRewarded();
        }
        if (adsProvider == "admob")
        {
            PlayerPrefs.SetInt("rewardType", rewardType);
            AdsManager.instance.showRewarded(1);
        }
    }


    // given reward should be called here and this function be called and written in the rewards of ad units
    public void rewardGiven(int rewardType)
    {
        if (rewardType == 1)
        {
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.buildIndex);
        }
    }    

}
