using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Shows the player's items in the side panel. E opens and closes it.
public class InventoryUI : MonoBehaviour
{
    [Tooltip("Object that E shows and hides. Must be a child, not the object with this script.")]
    [SerializeField] private GameObject slotsRoot;
    [Tooltip("The icon Image of each slot, left to right, top to bottom.")]
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private bool openOnStart = true;

    private void Awake()
    {
        if (slotsRoot == null || slotsRoot == gameObject)
        {
            Debug.LogWarning("InventoryUI: Slots Root must be set to a child object, so E cannot open the inventory.", this);
            slotsRoot = null;
        }
        else
        {
            slotsRoot.SetActive(openOnStart);
        }

        if (slotIcons.Length != PlayerInventory.SlotCount)
            Debug.LogWarning($"InventoryUI: {slotIcons.Length} slot icons are set, but the inventory has {PlayerInventory.SlotCount} slots.", this);
    }

    private void OnEnable()
    {
        PlayerInventory.Items.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        PlayerInventory.Items.Changed -= Refresh;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || slotsRoot == null) return;

        if (kb.eKey.wasPressedThisFrame) slotsRoot.SetActive(!slotsRoot.activeSelf);
    }

    private void Refresh()
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null) continue;

            ItemData item = i < PlayerInventory.SlotCount ? PlayerInventory.Items.GetItem(i) : null;
            slotIcons[i].sprite = item != null ? item.Icon : null;
            slotIcons[i].enabled = item != null; // an Image without a sprite would show a white square
        }
    }
}
