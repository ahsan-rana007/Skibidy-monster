using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
	[HideInInspector]
	public AimAssist aimAssist;

	[HideInInspector]
	public FieldOfView fieldOfView;

	[HideInInspector]
	public CameraLook cameraLook;

	[HideInInspector]
	public FirstPersonItemHeadbob firstPersonItemHeadbob;

	[HideInInspector]
	public CameraRayCast cameraRayCast;

	[HideInInspector]
	public InputManager inputManager;

	[HideInInspector]
	public UIManager UIReference;

	public Camera secondaryCamera;

	[HideInInspector]
	public PlayerController playerController;

	public InventoryObject playerInventory;

	public AudioSource audioSource;

	public AnimationCurve itemSwitchAnimation;

	[Range(0f, 1f)]
	public float switchThreshhold;

	private float _switchRot;

	[HideInInspector]
	public bool switching;

	private float _switchTimer;

	private float _lerpTime;

	[HideInInspector]
	public List<GameObject> items;

	private int _switchIndex;

	private int _currentItemIndex = 9999;

	private bool _switched;

	private void Awake()
    {
        
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
		UIReference = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
		GameObject gameObject = Camera.main.gameObject;
		aimAssist = gameObject.GetComponent<AimAssist>();
		fieldOfView = gameObject.GetComponent<FieldOfView>();
		cameraLook = gameObject.GetComponent<CameraLook>();
		cameraRayCast = gameObject.GetComponent<CameraRayCast>();
		firstPersonItemHeadbob = base.transform.parent.GetComponent<FirstPersonItemHeadbob>();
        inputManager = playerController.inputManager;
    }
    private void OnEnable()
    {
        inputManager = playerController.inputManager;
    }

    private void Start()
	{
        inputManager = playerController.inputManager;
        GetItems();
		_lerpTime = itemSwitchAnimation.keys[itemSwitchAnimation.length - 1].time;
        
    }

	private void Update()
	{
		ManageSwitching();
	}

	public void GetItems()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			GameObject item = base.transform.GetChild(i).gameObject;
			items.Add(item);
		}
	}

	public void ActivateItem(int index)
	{
		for (int i = 0; i < items.Count; i++)
		{
			if (i == index)
			{
				items[i].SetActive(true);
				_currentItemIndex = i;
			}
			else
			{
				items[i].SetActive(false);
			}
		}
	}

	public void SwitchToItem(int index)
	{
		if (index != _currentItemIndex)
		{
			_switchTimer = 0f;
			_switched = false;
			_switchIndex = index;
			switching = true;
		}
	}

	private void ManageSwitching()
	{
		if (switching)
		{
			_switchTimer += Time.deltaTime;
			if (_switchTimer > _lerpTime * switchThreshhold && !_switched)
			{
				ActivateItem(_switchIndex);
				_switched = true;
			}
			if (_switchTimer > _lerpTime)
			{
				_switchTimer = 0f;
				switching = false;
			}
			_switchRot = itemSwitchAnimation.Evaluate(_switchTimer) * 45f;
		}
		base.transform.localRotation = Quaternion.Euler(_switchRot, 0f, 0f);
	}
}
