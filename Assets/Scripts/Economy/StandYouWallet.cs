using UnityEngine;
using StandYou.Accounts;

namespace StandYou.Economy
{
    public sealed class StandYouWallet : MonoBehaviour
    {
        [SerializeField] private StandYouLocalAccountStore accountStore;

        public int Balance => accountStore != null && accountStore.CurrentProfile != null
            ? accountStore.CurrentProfile.coins : 0;

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || accountStore == null || accountStore.CurrentProfile == null)
                return false;
            if (accountStore.CurrentProfile.coins < amount) return false;

            accountStore.CurrentProfile.coins -= amount;
            accountStore.Save();
            return true;
        }

        public bool AddCoins(int amount)
        {
            if (amount <= 0 || accountStore == null || accountStore.CurrentProfile == null)
                return false;

            checked { accountStore.CurrentProfile.coins += amount; }
            accountStore.Save();
            return true;
        }
    }
}