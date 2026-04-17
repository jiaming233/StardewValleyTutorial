using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    private Dictionary<ItemType, ItemData> itemDataDict = new Dictionary<ItemType, ItemData>();

    public InventoryData backpack { get; private set; }

    public InventoryData toolbar { get; private set; }

    private void Awake()
    {
        Instance = this;
        Init();
    }

    private void Init()
    {
        ItemData[] itemDataArray = Resources.LoadAll<ItemData>("Data");
        foreach (var item in itemDataArray)
        {
            itemDataDict.Add(item.type, item);
        }
        backpack = Resources.Load<InventoryData>("Data/Backpack");
        toolbar = Resources.Load<InventoryData>("Data/Toolbar");
    }

    private ItemData GetItemData(ItemType type)
    {
        if(itemDataDict.TryGetValue(type, out ItemData itemData))
        {
            return itemData;
        }
        return null;
    }

    public void AddToBackpack(ItemType itemType)
    {
        ItemData itemData = GetItemData(itemType);
        if (itemData == null)
            return;

        //插入存有相同物品的slot
        foreach(var slotData in backpack.slotList)
        {
            if(slotData.item == itemData && slotData.CanAddItem())
            {
                slotData.Add();
                return;
            }
        }

        //查找空slot
        foreach (var slotData in backpack.slotList)
        {
            if (slotData.IsEmpty())
            {
                slotData.AddItem(itemData);
                return;
            }
        }

        //背包已满
        Debug.LogWarning("背包已满");
        return;
    }

    public void RemoveFromBackpack(int index)
    {
        backpack.slotList[index].ClearItem();
    }
}
