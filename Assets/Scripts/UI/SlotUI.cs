using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour, IPointerClickHandler
{
    public int index;

    private SlotData slotData;

    private Image itemSprite;
    private TextMeshProUGUI itemCount;

    private bool initialized;

    private void Init()
    {
        if (initialized)
            return;

        itemSprite = transform.Find("ItemSprite").GetComponent<Image>();
        itemCount = transform.GetComponentInChildren<TextMeshProUGUI>(true);
        initialized = true;
    }

    public void SetData(SlotData slotData)
    {
        Init();

        this.slotData = slotData;
        this.slotData.AddListener(OnDataChanged);

        if (slotData != null && slotData.item != null)
        {
            UpdateUI();
        }
        else
        {
            itemSprite.enabled = false;
            itemCount.enabled = false;
        }
    }

    public SlotData GetData()
    {
        return slotData;
    }

    private void UpdateUI()
    {
        itemSprite.sprite = slotData.item.sprite;
        itemCount.text = slotData.count.ToString();
        itemSprite.enabled = true;
        itemCount.enabled = true;
    }

    public void OnDataChanged()
    {
        if (slotData != null && slotData.item != null)
        {
            UpdateUI();
        }
        else
        {
            itemSprite.enabled = false;
            itemCount.enabled = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ItemMoveHandler.Instance.OnSlotClick(this);
    }
}
