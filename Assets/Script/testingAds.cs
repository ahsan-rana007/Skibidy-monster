using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testingAds : MonoBehaviour
{
    public void intAd()
    {
        AdsManipulation.Instance.interstitialAdSelection();
    }

    public void rewardAd()
    {
        AdsManipulation.Instance.rewardedAdSelection(1);
    }
}
