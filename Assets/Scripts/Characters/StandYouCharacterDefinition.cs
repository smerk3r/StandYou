using UnityEngine;

namespace StandYou.Characters
{
    [CreateAssetMenu(menuName = "StandYou/Character", fileName = "NewStandYouCharacter")]
    public sealed class StandYouCharacterDefinition : ScriptableObject
    {
        [SerializeField] private string characterId;
        [SerializeField] private string displayName;
        [SerializeField] private GameObject characterPrefab;
        [SerializeField] private Sprite portrait;
        [SerializeField] private bool unlockedByDefault;

        public string CharacterId => characterId;
        public string DisplayName => displayName;
        public GameObject CharacterPrefab => characterPrefab;
        public Sprite Portrait => portrait;
        public bool UnlockedByDefault => unlockedByDefault;
    }
}