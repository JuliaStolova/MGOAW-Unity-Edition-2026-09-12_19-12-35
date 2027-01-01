using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Shows the player's items in the side panel. E starts and stops selecting, WASD moves the selection.
public class InventoryUI : MonoBehaviour
{
    [Tooltip("The icon Image of each slot, left to right, top to bottom.")]
    [SerializeField] private Image[] slotIcons;
    [Tooltip("Shown behind the selected slot. Must not be a child of the slots' layout group.")]
    [SerializeField] private RectTransform selectionFrame;
    [SerializeField] private Text itemNameText;

    // PlayerMovement reads this, because WASD moves the selection instead of the player.
    public static bool IsSelecting { get; private set; }

    public int SelectedSlot => selectedSlot;

    private int selectedSlot;

    private void Awake()
    {
        if (slotIcons.Length != PlayerInventory.SlotCount)
            Debug.LogWarning($"InventoryUI: {slotIcons.Length} slot icons are set, but the inventory has {PlayerInventory.SlotCount} slots.", this);
        if (selectionFrame == null) Debug.LogWarning("InventoryUI: Selection Frame is not set, so the selected slot is not visible.", this);
        if (itemNameText == null) Debug.LogWarning("InventoryUI: Item Name Text is not set, so item names are not shown.", this);
    }

    private void OnEnable()
    {
        PlayerInventory.Items.Changed += Refresh;
        IsSelecting = false;
        Refresh();
    }

    private void OnDisable()
    {
        PlayerInventory.Items.Changed -= Refresh;
        IsSelecting = false; // otherwise the player could not walk in the next scene
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || slotIcons.Length == 0) return;

        if (kb.eKey.wasPressedThisFrame) SetSelecting(!IsSelecting);

        if (!IsSelecting) return;

        if (kb.wKey.wasPressedThisFrame) MoveSelection(Vector2.up);
        if (kb.sKey.wasPressedThisFrame) MoveSelection(Vector2.down);
        if (kb.aKey.wasPressedThisFrame) MoveSelection(Vector2.left);
        if (kb.dKey.wasPressedThisFrame) MoveSelection(Vector2.right);
    }

    // Also used by the crafting table, which needs the player to choose items.
    public void SetSelecting(bool selecting)
    {
        IsSelecting = selecting;
        RefreshSelection();
    }

    // Goes to the nearest slot in that direction on screen, so it works for any arrangement of slots.
    private void MoveSelection(Vector2 direction)
    {
        if (slotIcons[selectedSlot] == null) return;

        Vector2 from = slotIcons[selectedSlot].transform.position;
        int nearest = selectedSlot;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (i == selectedSlot || slotIcons[i] == null) continue;

            Vector2 offset = (Vector2)slotIcons[i].transform.position - from;
            if (Vector2.Angle(direction, offset) > 44f) continue; // not in that direction
            if (offset.magnitude >= nearestDistance) continue;

            nearest = i;
            nearestDistance = offset.magnitude;
        }

        selectedSlot = nearest;
        RefreshSelection();
    }

    private void Refresh()
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null) continue;

            ItemData item = GetItem(i);
            slotIcons[i].sprite = item != null ? item.Icon : null;
            slotIcons[i].enabled = item != null; // an Image without a sprite would show a white square
        }

        RefreshSelection();
    }

    private void RefreshSelection()
    {
        if (selectionFrame != null)
        {
            selectionFrame.gameObject.SetActive(IsSelecting);
            if (IsSelecting && slotIcons[selectedSlot] != null)
                selectionFrame.position = slotIcons[selectedSlot].transform.position;
        }

        if (itemNameText != null)
        {
            ItemData item = IsSelecting ? GetItem(selectedSlot) : null;
            itemNameText.text = item != null ? item.DisplayName : "";
        }
    }

    private static ItemData GetItem(int slot)
    {
        return slot < PlayerInventory.SlotCount ? PlayerInventory.Items.GetItem(slot) : null;
    }
}
