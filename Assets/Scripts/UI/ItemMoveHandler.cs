using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ItemMoveHandler : MonoBehaviour
{
    public static ItemMoveHandler Instance;

    //private SlotUI selectedSlotUI;

    private RectTransform rectTransform;
    private Image icon;
    private RectTransform iconRect;

    private SlotData selectedSlotData;

    private Player player;

    private bool isCtrlDown = false;

    private void Awake()
    {
        Instance = this;

        rectTransform = GetComponent<RectTransform>();
        icon = GetComponentInChildren<Image>();
        iconRect = icon.GetComponent<RectTransform>();

        player = GameObject.FindObjectOfType<Player>();
    }

    public void OnSlotClick(SlotUI slotUI)
    {
        //手上为空
        if(selectedSlotData == null)
        {
            if (slotUI.GetData().IsEmpty())
                return;

            selectedSlotData = slotUI.GetData();
            ShowIcon(selectedSlotData.item.sprite);
        }
        //手上不为空
        else
        {
            if (slotUI.GetData().IsEmpty())
            {
                MoveItemToEmpty(selectedSlotData, slotUI.GetData());
                ClearHand();
            }
            else
            {
                //点击了自身
                if(slotUI.GetData() == selectedSlotData)
                    return;

                //slot中item和手上item同类型且count<maxCount
                if (slotUI.GetData().item.type == selectedSlotData.item.type)
                {
                    MoveItem(selectedSlotData, slotUI.GetData());
                    ClearHand();
                }
                //交换slot和手上的item
                else
                {
                    SwapItem(selectedSlotData, slotUI.GetData());
                    ClearHand();
                }
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (icon.enabled)
        {
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, Input.mousePosition, 
                null, out Vector2 position))
            {
                iconRect.anchoredPosition = position;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                ThrowItem();
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCtrlDown = true;
        }
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            isCtrlDown = false;
        }

        if (Input.GetMouseButtonDown(1))
        {
            ForceClearHand();
        }
    }

    private void ShowIcon(Sprite sprite)
    {
        icon.sprite  = sprite;
        icon.enabled = true;
    }

    private void HideIcon()
    {
        icon.enabled = false;
    }

    /// <summary>
    /// 丢弃手中的item
    /// </summary>
    private void ThrowItem()
    {
        if(selectedSlotData != null)
        {
            //one by one
            if (isCtrlDown)
            {
                player.ThrowItem(selectedSlotData.item.prefab, 1);
                selectedSlotData.Remove();
            }
            //throw all
            else
            {
                player.ThrowItem(selectedSlotData.item.prefab, selectedSlotData.count);
                selectedSlotData.ClearItem();
            }

            ClearHand();
        }
    }

    /// <summary>
    /// 将source slot中的item移动至空的target slot中
    /// </summary>
    /// <param name="source"></param>
    /// <param name="target"></param>
    private void MoveItemToEmpty(SlotData source, SlotData target)
    {
        if (isCtrlDown)
        {
            target.AddItem(source.item);
            source.Remove();

            if (source.IsEmpty())
            {
                source.ClearItem();
            }
        }
        else
        {
            target.CopySlot(source);
            source.ClearItem();
        }
    }

    /// <summary>
    /// 将source slot中的item移动至target slot中
    /// </summary>
    /// <param name="source"></param>
    /// <param name="target"></param>
    private void MoveItem(SlotData source, SlotData target)
    {
        if (isCtrlDown)
        {
            if (target.CanAddItem())
            {
                target.Add();
                source.Remove();
            }
        }
        else
        {
            int freeSpace = target.GetFreeSpace();
            if(freeSpace > source.count)
            {
                target.Add(source.count);
                source.ClearItem();
            }
            else
            {
                target.Add(freeSpace);
                source.Remove(freeSpace);
            }
        }
    }

    private void SwapItem(SlotData source, SlotData target)
    {
        //SlotData temp = target;
        //target.CopySlot(source);
        //source.CopySlot(temp);

        ItemData itemData = target.item;
        int count = target.count;
        target.CopySlot(source);
        source.AddItem(itemData, count);

        ForceClearHand();
    }

    private void ClearHand()
    {
        if (selectedSlotData != null && selectedSlotData.IsEmpty())
        {
            HideIcon();
            selectedSlotData = null;
        }
    }

    private void ForceClearHand()
    {
        HideIcon();
        selectedSlotData = null;
    }
}
