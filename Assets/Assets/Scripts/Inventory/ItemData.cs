using UnityEngine;

// One asset per kind of item. Create with: right click in Project > Create > MGOAW > Item.
[CreateAssetMenu(fileName = "NewItem", menuName = "MGOAW/Item")]
public class ItemData : ScriptableObject
{
    [Tooltip("Unique and permanent: saves will refer to the item by this id.")]
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField, TextArea] private string description;
    [SerializeField] private Sprite icon;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Icon => icon;
}
