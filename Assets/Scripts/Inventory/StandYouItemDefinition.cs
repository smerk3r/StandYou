using UnityEngine;

namespace StandYou.Inventory
{
    public enum StandYouItemType
    {
        WeaponSkin,
        Knife,
        Gloves,
        CharacterSkin,
        Sticker,
        Other
    }

    public enum StandYouItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Mythic
    }

    [CreateAssetMenu(menuName = "StandYou/Inventory Item", fileName = "NewStandYouItem")]
    public sealed class StandYouItemDefinition : ScriptableObject
    {
        [SerializeField] private string itemId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private StandYouItemType itemType;
        [SerializeField] private StandYouItemRarity rarity;
        [SerializeField] private Sprite icon;
        [SerializeField] private GameObject previewPrefab;

        public string ItemId => itemId;
        public string DisplayName => displayName;
        public string Description => description;
        public StandYouItemType ItemType => itemType;
        public StandYouItemRarity Rarity => rarity;
        public Sprite Icon => icon;
        public GameObject PreviewPrefab => previewPrefab;
    }
}