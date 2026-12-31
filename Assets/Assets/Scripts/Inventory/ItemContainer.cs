using System;

// A fixed number of slots with one item each. Used by the inventory, and reusable for chests.
public class ItemContainer
{
    private readonly ItemData[] slots;

    public event Action Changed;

    public int SlotCount => slots.Length;

    public ItemContainer(int slotCount)
    {
        slots = new ItemData[slotCount];
    }

    // Returns null for an empty slot.
    public ItemData GetItem(int slot)
    {
        return slots[slot];
    }

    // Puts the item into the first empty slot. Returns false if there is none.
    public bool TryAdd(ItemData item)
    {
        if (item == null) return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null) continue;

            slots[i] = item;
            Changed?.Invoke();
            return true;
        }

        return false;
    }

    // Empties the slot and returns what was in it. The other items keep their slots.
    public ItemData RemoveAt(int slot)
    {
        ItemData item = slots[slot];
        if (item == null) return null;

        slots[slot] = null;
        Changed?.Invoke();
        return item;
    }
}
