using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ADS : MonoBehaviour
{
    string bannerAdUnitId; // Retrieve the ID from your account

    private void Awake()
    {

        
    }

    // Start is called before the first frame update
    void Start()
    {
        bannerAdUnitId = PlayerPrefs.GetString("BannerAdId");

        //MaxSdk.SetSdkKey("GZ89gl8Sssp9SWt8Jh1ZwxVWvI9MbgManSqbfIlC0DyVDPc_O66iW0QH06nN0D8UaSIQrchr9fbewTKSl0Q2FI");
        MaxSdk.SetUserId("USER_ID");
        MaxSdk.InitializeSdk();


        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
        {

            // AppLovin SDK is initialized, start loading ads
            MaxSdk.LoadRewardedAd(PlayerPrefs.GetString("RewardAdId"));
            MaxSdk.LoadInterstitial(PlayerPrefs.GetString("IntAdId"));


            // Banners are automatically sized to 320Ũ50 on phones and 728Ũ90 on tablets

            // You may call the utility method MaxSdkUtils.isTablet() to help with view sizing adjustments
            if (AdsManipulation.Instance.isMediation == 1)
            {
                //MaxSdk.CreateBanner(bannerAdUnitId, MaxSdkBase.BannerPosition.BottomCenter);

                //// Set background or background color for banners to be fully functional
                //MaxSdk.SetBannerBackgroundColor(bannerAdUnitId, Color.black);
                //MaxSdk.ShowBanner(bannerAdUnitId);
            }

        };

    }

}