using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData item;

    // The player has more than one collider, so count them: one leaving does not mean the player left.
    private int playerCollidersInRange;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerCollidersInRange++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerCollidersInRange--;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerCollidersInRange <= 0) return;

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
