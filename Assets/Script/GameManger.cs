using Unity.VisualScripting;
using UnityEngine;

public class GameManger : MonoBehaviour
{
    public Material[] ToiletMatrials;
    public Color[] ToiletColors;

    public static GameManger Intce;

    public InputManager inputmanger;

    private void Awake() {
        Intce = this;

        inputmanger = GameObject.FindGameObjectWithTag("InputManager").GetComponent<InputManager>();
    }


    public void showIntAd()
    {
        inputmanger.ToggleInventoryUI();
        AdsManipulation.Instance.interstitialAdSelection();
    }


    public void InventoryClose()
    {
        inputmanger.ToggleInventoryUI();
    }


    public Material GetFaceMaterial
    {
        get
        {
          return  ToiletMatrials[Random.Range(0,ToiletMatrials.Length)];
        }
    }

    public Color GetToiletColor
    {
        get
        {
            return ToiletColors[Random.Range(0,ToiletColors.Length)];
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log("show interstitial ad");
        AdsManager.instance.loadInterstitial(0);

    }

}
