using UnityEngine;
using UnityEngine.InputSystem;

// P next to the table opens the crafting menu. While it is open, the inventory selection chooses the items:
// F adds the selected item, H empties the row, Enter crafts, P or E closes.
[RequireComponent(typeof(AudioSource))]
public class CraftingTable : MonoBehaviour
{
    [SerializeField] private CraftingMenuUI menu;
    [SerializeField] private CraftingRecipe[] recipes;

    [Header("Sounds")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [Tooltip("Follows the close sound after a moment.")]
    [SerializeField] private AudioClip latchSound;
    [SerializeField] private AudioClip addSound;
    [SerializeField] private AudioClip clearSound;
    [SerializeField] private AudioClip craftSound;
    [SerializeField] private AudioClip invalidSound;

    private const float LatchDelay = 0.1f;

    private AudioSource audioSource;
    private PlayerMovement player;
    private InventoryUI inventoryUI;
    private CraftingRow row;
    private bool isOpen;

    // The player has more than one collider, so count them: one leaving does not mean the player left.
    private int playerCollidersInRange;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (menu == null) Debug.LogWarning($"CraftingTable '{name}': Menu is not set, so the table cannot be opened.", this);
        else menu.Hide();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement found = other.GetComponentInParent<PlayerMovement>();
        if (found == null) return;

        player = found;
        playerCollidersInRange++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerCollidersInRange--;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (!isOpen)
        {
            // CanMove is off while the player punches, taunts or goes through a door.
            if (kb.pKey.wasPressedThisFrame && playerCollidersInRange > 0 && player != null && player.CanMove) Open();
            return;
        }

        // E stops the inventory selection, which closes the table too.
        if (kb.pKey.wasPressedThisFrame || !InventoryUI.IsSelecting || playerCollidersInRange <= 0)
        {
            Close();
            return;
        }

        if (kb.fKey.wasPressedThisFrame) AddSelectedItem();
        if (kb.hKey.wasPressedThisFrame) ClearRow();
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Craft();
    }

    private void Open()
    {
        if (menu == null) return;

        inventoryUI = FindAnyObjectByType<InventoryUI>();
        if (inventoryUI == null)
        {
            Debug.LogWarning($"CraftingTable '{name}': no InventoryUI in the scene, add the InventoryCanvas prefab.", this);
            return;
        }

        isOpen = true;
        row = new CraftingRow(PlayerInventory.Items);
        inventoryUI.SetSelecting(true);
        menu.Show(row);
        Play(openSound);
    }

    private void Close()
    {
        isOpen = false;
        menu.Hide();
        if (inventoryUI != null) inventoryUI.SetSelecting(false);

        Play(closeSound);
        if (latchSound != null)
        {
            audioSource.clip = latchSound;
            audioSource.PlayDelayed(LatchDelay);
        }
    }

    private void AddSelectedItem()
    {
        if (!row.TryAdd(inventoryUI.SelectedSlot)) return;

        menu.Show(row);
        Play(addSound);
    }

    private void ClearRow()
    {
        if (row.Count == 0) return;

        row.Clear();
        menu.Show(row);
        Play(clearSound);
    }

    private void Craft()
    {
        bool crafted = row.TryCraft(recipes);
        menu.Show(row);
        Play(crafted ? craftSound : invalidSound);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }
}
