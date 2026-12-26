using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathManage : MonoBehaviour
{
    public GameObject lossPanel;
    public UiManger uiManager;
    public InputManager inputManager;

    public void OnLossPanel()
    {
        lossPanel.SetActive(true);
    }

    public void OndeathAd()
    {
        uiManager.ShowAds();
    }

    public void toggleInvUI()
    {
        inputManager.ToggleInventoryUI();
    }
}
