using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData item;

    private bool playerInRange;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerInRange = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerInRange) return;

        Keyboard kb = Keyboard.current;
        if (kb != null && kb.fKey.wasPressedThisFrame) PickUp();
    }

    private void PickUp()
    {
        if (item == null)
        {
            Debug.LogWarning($"ItemPickup: no Item is set on '{name}', so it cannot be picked up.", this);
            return;
        }

        // When the inventory is full, the item stays on the ground.
        if (PlayerInventory.Items.TryAdd(item)) Destroy(gameObject);
    }
}
