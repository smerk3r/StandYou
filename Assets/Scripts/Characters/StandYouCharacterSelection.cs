using System.Collections.Generic;
using UnityEngine;
using StandYou.Accounts;

namespace StandYou.Characters
{
    public sealed class StandYouCharacterSelection : MonoBehaviour
    {
        [SerializeField] private StandYouLocalAccountStore accountStore;
        [SerializeField] private List<StandYouCharacterDefinition> characters = new List<StandYouCharacterDefinition>();

        public IReadOnlyList<StandYouCharacterDefinition> Characters => characters;
        public StandYouCharacterDefinition SelectedCharacter { get; private set; }

        private void Start()
        {
            RefreshSelection();
        }

        public bool SelectCharacter(string characterId)
        {
            StandYouCharacterDefinition character =
                characters.Find(entry => entry != null && entry.CharacterId == characterId);
            if (character == null || (!character.UnlockedByDefault && !IsCharacterUnlocked(characterId)))
                return false;

            SelectedCharacter = character;
            if (accountStore != null && accountStore.CurrentProfile != null)
            {
                accountStore.CurrentProfile.selectedCharacterId = characterId;
                accountStore.Save();
            }
            return true;
        }

        private void RefreshSelection()
        {
            if (accountStore == null || accountStore.CurrentProfile == null) return;
            string savedId = accountStore.CurrentProfile.selectedCharacterId;
            if (!string.IsNullOrEmpty(savedId) && SelectCharacter(savedId)) return;

            StandYouCharacterDefinition firstUnlocked =
                characters.Find(entry => entry != null && entry.UnlockedByDefault);
            if (firstUnlocked != null) SelectCharacter(firstUnlocked.CharacterId);
        }

        private bool IsCharacterUnlocked(string characterId)
        {
            // Server-validated unlocks will replace this local prototype check.
            return false;
        }
    }
}