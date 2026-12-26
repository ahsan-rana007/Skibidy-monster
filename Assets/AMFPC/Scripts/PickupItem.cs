using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
	public ItemObject item;

	public int pickAmount;

	public int totalAmount;

	public InventoryObject playerInventory;

	[Header("Settings for First Person Items")]
	private ItemManager _itemManager;

	public bool showItemOnPickup;

	private void Awake()
	{
		_itemManager = GameObject.FindGameObjectWithTag("ItemManager").GetComponent<ItemManager>();
	}

	public void PickUpItem()
	{
		if (item.isFirstPersonItem)
		{
			bool flag = false;
			for (int i = 0; i < playerInventory.container.Count; i++)
			{
				if (playerInventory.container[i].item == item)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			if (!flag && showItemOnPickup)
			{
				_itemManager.SwitchToItem(item.FPItemIndex);
			}
		}
		AddItemToInventory();
	}

	private void AddItemToInventory()
	{
		if (totalAmount < pickAmount)
		{
			pickAmount = totalAmount;
		}
		totalAmount -= pickAmount;
		playerInventory.AddItem(item, pickAmount);
		if (totalAmount <= 0)
		{
			base.gameObject.SetActive(false);
		}
	}

	public void Interact()
	{
		PickUpItem();
	}
}
