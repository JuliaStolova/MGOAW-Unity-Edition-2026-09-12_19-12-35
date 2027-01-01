using System.Collections.Generic;
using UnityEngine;

// One asset per recipe. Create with: right click in Project > Create > MGOAW > Crafting Recipe.
// A table only knows the recipes in its Recipes list.
[CreateAssetMenu(fileName = "NewRecipe", menuName = "MGOAW/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Tooltip("2 or 3 items. The order matters.")]
    [SerializeField] private ItemData[] ingredients;
    [SerializeField] private ItemData result;

    public ItemData Result => result;

    // True only for exactly these items in exactly this order.
    public bool Matches(IReadOnlyList<ItemData> items)
    {
        if (result == null || ingredients == null || ingredients.Length == 0) return false;
        if (items.Count != ingredients.Length) return false;

        for (int i = 0; i < ingredients.Length; i++)
        {
            if (ingredients[i] == null || items[i] != ingredients[i]) return false;
        }

        return true;
    }
}
