using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SlotData
{
    public ItemData item;
    public int count;

    private Action OnDataChanged;

    public bool CanAddItem()
    {
        return item == null || count < item.maxCount;
    }

    public int GetFreeSpace()
    {
        if(item == null) return 0;
        return item.maxCount - count;
    }

    public bool IsEmpty()
    {
        return item == null && count == 0;
    }

    public void AddItem(ItemData itemData, int count = 1)
    {
        this.item = itemData;
        this.count = count;
        OnDataChanged?.Invoke();
    }

    public void ClearItem()
    {
        this.item = null;
        count = 0;
        OnDataChanged?.Invoke();
    }

    public void Add(int numToAdd = 1)
    {
        count += numToAdd;
        OnDataChanged?.Invoke();
    }

    public void Remove(int numToRemove = 1)
    {
        count -= numToRemove;
        if(count == 0)
        {
            item = null;
        }
        OnDataChanged?.Invoke();
    }

    public void CopySlot(SlotData slotData)
    {
        this.item = slotData.item; 
        this.count = slotData.count;
        OnDataChanged?.Invoke();
    }

    public void AddListener(Action onDataChanged)
    {
        this.OnDataChanged = onDataChanged;
    }
}
