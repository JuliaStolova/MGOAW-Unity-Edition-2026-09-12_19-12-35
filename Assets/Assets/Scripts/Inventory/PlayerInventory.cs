using UnityEngine;

// The items the player carries. Static, because every scene has its own Player object
// and the items have to survive going through a door.
public static class PlayerInventory
{
    public const int SlotCount = 9;

    public static ItemContainer Items { get; private set; } = new ItemContainer(SlotCount);

    // Start empty on every Play, even when domain reload is turned off in the editor.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        Items = new ItemContainer(SlotCount);
    }
}
