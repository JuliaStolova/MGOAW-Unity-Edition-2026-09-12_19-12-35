using UnityEngine;
using UnityEngine.UI;

// Shows the crafting row and whether it can be crafted. CraftingTable decides what happens.
public class CraftingMenuUI : MonoBehaviour
{
    [Tooltip("The icon Image of each place in the row, left to right.")]
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private Image craftButton;
    [SerializeField] private Sprite craftActiveSprite;
    [SerializeField] private Sprite craftInactiveSprite;

    public void Show(CraftingRow row)
    {
        gameObject.SetActive(true);

        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null) continue;

            ItemData item = row.GetItem(i);
            slotIcons[i].sprite = item != null ? item.Icon : null;
            slotIcons[i].enabled = item != null; // an Image without a sprite would show a white square
        }

        if (craftButton != null) craftButton.sprite = row.CanCraft ? craftActiveSprite : craftInactiveSprite;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
