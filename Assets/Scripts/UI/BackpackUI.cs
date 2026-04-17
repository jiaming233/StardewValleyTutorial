using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackpackUI : MonoBehaviour
{
    private GameObject uiParent;
    private Button closeButton;

    public List<SlotUI> slotUIList;

    private void Start()
    {
        uiParent = transform.Find("UIParent").gameObject;
        closeButton = uiParent.transform.Find("CloseButton").GetComponent<Button>();

        closeButton.onClick.AddListener(ToggleUI);

        InitUI();
    }

    private void InitUI()
    {
        slotUIList = new List<SlotUI>(new SlotUI[24]);
        SlotUI[] slotUIArray = transform.GetComponentsInChildren<SlotUI>(true);
        foreach (SlotUI slotUI in slotUIArray)
        {
            slotUIList[slotUI.index] = slotUI;
        }

        UpdateUI();
    }

    private void ToggleUI()
    {
        uiParent.SetActive(!uiParent.activeSelf);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleUI();
        }
    }

    public void UpdateUI()
    {
        List<SlotData> slotDatas = InventoryManager.Instance.backpack.slotList;
        for (int i = 0; i < slotDatas.Count; i++)
        {
            slotUIList[i].SetData(slotDatas[i]);
        }
    }
}
