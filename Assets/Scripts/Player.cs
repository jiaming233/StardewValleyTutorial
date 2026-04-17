using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private const string IS_WALING = "IsWalking";
    private const string HORIZONTAL = "Horizontal";
    private const string VERTICAL = "Vertical"; 
    private const string IS_HOE = "IsHoe";

    [SerializeField] private float speed = 3;
    [SerializeField] private ToolbarUI toolbarUI;

    private Animator anim;

    private Vector2 direction = Vector2.zero;
    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (direction.magnitude > 0)
        {
            anim.SetBool(IS_WALING, true);
            anim.SetFloat(HORIZONTAL, direction.x);
            anim.SetFloat(VERTICAL, direction.y);
        }
        else
        {
            anim.SetBool(IS_WALING, false);
        }

        if (toolbarUI.selectedSlot != null && !toolbarUI.selectedSlot.GetData().IsEmpty()
            && toolbarUI.selectedSlot.GetData().item.type == ItemType.Hoe
            && Input.GetKeyDown(KeyCode.Space))
        {
            PlantManager.Instance.HoeGround(transform.position);
            anim.SetTrigger(IS_HOE);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        direction = new Vector2(x, y).normalized;

        transform.Translate(speed * Time.deltaTime * direction);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.tag.Equals("Pickable"))
        if(collision.TryGetComponent<Pickable>(out Pickable pickable))
        {
            InventoryManager.Instance.AddToBackpack(pickable.itemType);
            Destroy(collision.gameObject);
        }
    }

    public void ThrowItem(GameObject itemPrefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var itemGo = GameObject.Instantiate(itemPrefab);
            Vector2 direction = Random.insideUnitCircle.normalized * 1.4f;
            itemGo.transform.position = transform.position + new Vector3(direction.x, direction.y, 0);

            itemGo.GetComponent<Rigidbody2D>().AddForce(2f * direction);
        }
    }
}
