using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory System/Inventory")]
public class InventoryObject : ScriptableObject
{
	public List<InventorySlot> container = new List<InventorySlot>();

	public void AddItem(ItemObject _item, int _amount)
	{
		bool flag = false;
		for (int i = 0; i < container.Count; i++)
		{
			if (container[i].item == _item)
			{
				flag = true;
				if (container[i].item.stackable)
				{
					container[i].AddAmount(_amount);
				}
				break;
			}
		}
		if (!flag)
		{
			container.Add(new InventorySlot(_item, _amount));
		}
	}
}
