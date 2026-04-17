using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolbarUI : MonoBehaviour
{
    public List<ToolbarSlotUI> slotUIList;

    public ToolbarSlotUI selectedSlot { get; private set; }

    private void Start()
    {
        InitUI();
    }

    private void Update()
    {
        ToolbarSelectControl();
    }

    private void InitUI()
    {
        slotUIList = new List<ToolbarSlotUI>(new ToolbarSlotUI[9]);
        ToolbarSlotUI[] slotUIArray = transform.GetComponentsInChildren<ToolbarSlotUI>(true);
        foreach (ToolbarSlotUI slotUI in slotUIArray)
        {
            slotUIList[slotUI.index] = slotUI;
        }

        UpdateUI();
    }


    public void UpdateUI()
    {
        List<SlotData> slotDatas = InventoryManager.Instance.toolbar.slotList;
        for (int i = 0; i < slotDatas.Count; i++)
        {
            slotUIList[i].SetData(slotDatas[i]);
        }
    }

    private void ToolbarSelectControl()
    {
        for (int i = (int)KeyCode.Alpha1; i <= (int)KeyCode.Alpha9; i++)
        {
            if (Input.GetKey((KeyCode)i))
            {
                if (selectedSlot != null)
                {
                    selectedSlot.UnHighlight();
                }
                selectedSlot = slotUIList[i - (int)KeyCode.Alpha1];
                selectedSlot.Highlight();
            }
        }
    }
}
