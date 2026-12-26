using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplay : MonoBehaviour
{
	public InventoryObject inventory;

	public GameObject slotPrefab;

	private ItemManager _itemManager;

	public GameObject displayContentHolder;

	public GameObject displayParent;

	public Dictionary<InventorySlot, GameObject> itemsDisplayed = new Dictionary<InventorySlot, GameObject>();

	private CameraLook _cameraLook;

	private InputManager _inputManager;

	private void Awake()
	{
		_itemManager = Camera.main.gameObject.GetComponentInChildren<ItemManager>();
		_inputManager = GameObject.FindGameObjectWithTag("InputManager").GetComponent<InputManager>();
	}

	private void Start()
	{
		CreateDisplay();
		_inputManager.toggleInventoryUI.AddListener(EnableDisplayUI);
		_cameraLook = Camera.main.gameObject.GetComponent<CameraLook>();
	}

	private void Update()
	{
		UpdateDisplay();
	}

	public void CreateDisplay()
	{
		for (int i = 0; i < inventory.container.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(slotPrefab, displayContentHolder.transform);
			gameObject.transform.GetChild(0).GetComponent<Image>().sprite = inventory.container[i].item.itemIcon;
			UIButton component = gameObject.GetComponent<UIButton>();
			ItemObject item = inventory.container[i].item;
			if (item.isFirstPersonItem)
			{
				gameObject.transform.GetChild(1).GetComponentInChildren<Text>().text = "";
				int _switchIndex = item.FPItemIndex;
				component.OnButtonDown.AddListener(delegate
				{
					_itemManager.SwitchToItem(_switchIndex);
				});
				component.OnButtonDown.AddListener(_inputManager.ToggleInventoryUI);
			}
			else
			{
				gameObject.transform.GetChild(1).GetComponent<Text>().text = "x" + inventory.container[i].amount;
			}
			itemsDisplayed.Add(inventory.container[i], gameObject);
		}
	}

	public void UpdateDisplay()
	{
		for (int i = 0; i < inventory.container.Count; i++)
		{
			if (itemsDisplayed.ContainsKey(inventory.container[i]))
			{
				if (inventory.container[i].item.type == ItemType.equipement)
				{
					itemsDisplayed[inventory.container[i]].transform.GetChild(1).GetComponentInChildren<Text>().text = "";
				}
				else
				{
					itemsDisplayed[inventory.container[i]].transform.GetChild(1).GetComponentInChildren<Text>().text = "x" + inventory.container[i].amount;
				}
				continue;
			}
			GameObject gameObject = Object.Instantiate(slotPrefab, displayContentHolder.transform);
			UIButton component = gameObject.GetComponent<UIButton>();
			gameObject.transform.GetChild(0).GetComponent<Image>().sprite = inventory.container[i].item.itemIcon;
			ItemObject item = inventory.container[i].item;
			if (inventory.container[i].item.type == ItemType.equipement)
			{
				gameObject.transform.GetChild(1).GetComponentInChildren<Text>().text = "";
			}
			else
			{
				gameObject.transform.GetChild(1).GetComponentInChildren<Text>().text = "x" + inventory.container[i].amount;
			}
			if (item.isFirstPersonItem)
			{
				gameObject.transform.GetChild(1).GetComponentInChildren<Text>().text = "";
				int _switchIndex = item.FPItemIndex;
				component.OnButtonDown.AddListener(delegate
				{
					_itemManager.SwitchToItem(_switchIndex);
				});
				component.OnButtonDown.AddListener(_inputManager.ToggleInventoryUI);
			}
			itemsDisplayed.Add(inventory.container[i], gameObject);
		}
	}

	public void EnableDisplayUI()
	{
		displayParent.SetActive(!displayParent.activeSelf);
		_cameraLook.canRotateCamera = !_cameraLook.canRotateCamera;
	}
}
