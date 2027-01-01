using System.Collections.Generic;

// The items chosen for crafting, in order. They stay in the inventory until a recipe works,
// so the row only remembers which inventory slots were chosen.
public class CraftingRow
{
    public const int MaxItems = 3;
    public const int MinItems = 2;

    private readonly ItemContainer inventory;
    private readonly List<int> slots = new List<int>();

    public int Count => slots.Count;
    public bool CanCraft => slots.Count >= MinItems;

    public CraftingRow(ItemContainer inventory)
    {
        this.inventory = inventory;
    }

    // Returns null for an empty place in the row.
    public ItemData GetItem(int index)
    {
        return index < slots.Count ? inventory.GetItem(slots[index]) : null;
    }

    // Returns false if the row is full, the slot is empty or its item is already in the row.
    public bool TryAdd(int inventorySlot)
    {
        if (slots.Count >= MaxItems || slots.Contains(inventorySlot)) return false;
        if (inventorySlot < 0 || inventorySlot >= inventory.SlotCount) return false;
        if (inventory.GetItem(inventorySlot) == null) return false;

        slots.Add(inventorySlot);
        return true;
    }

    public void Clear()
    {
        slots.Clear();
    }

    // Replaces the chosen items with the result. If no recipe matches, nothing is lost.
    public bool TryCraft(IEnumerable<CraftingRecipe> recipes)
    {
        if (!CanCraft) return false;

        List<ItemData> items = new List<ItemData>();
        foreach (int slot in slots) items.Add(inventory.GetItem(slot));

        foreach (CraftingRecipe recipe in recipes)
        {
            if (recipe == null || !recipe.Matches(items)) continue;

            // Removing first always leaves room for the result, even in a full inventory.
            foreach (int slot in slots) inventory.RemoveAt(slot);
            slots.Clear();
            inventory.TryAdd(recipe.Result);
            return true;
        }

        return false;
    }
}
