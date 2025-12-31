using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public Item itemData; // The actual ScriptableObject item
    public float pickupDistance = 2f;

    private Transform player;
    private bool playerInRange;

     public GameObject interactPopup; // Assign in inspector (child of item)

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        if (interactPopup != null)
        {
            interactPopup.SetActive(false); // Hide on start
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        playerInRange = distance <= pickupDistance;

         // Toggle prompt visibility
        if (interactPopup != null)
        {
            interactPopup.SetActive(playerInRange);
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Player collected: " + itemData.itemName);
             SoundManager.instance.PlayItemPickup();

            InventoryManager.Instance.AddItem(itemData);
            Destroy(gameObject); // remove from scene
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupDistance);
    }
}
