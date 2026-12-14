using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace StandYou.Inventory
{
    [Serializable]
    public sealed class StandYouOwnedItem
    {
        public string itemId;
        public int quantity = 1;
        public bool equipped;
    }

    [Serializable]
    internal sealed class StandYouInventorySave
    {
        public List<StandYouOwnedItem> items = new List<StandYouOwnedItem>();
    }

    public sealed class StandYouInventory : MonoBehaviour
    {
        [SerializeField] private List<StandYouItemDefinition> itemCatalog = new List<StandYouItemDefinition>();
        private const string SaveFile = "standyou_inventory.json";
        private StandYouInventorySave data = new StandYouInventorySave();

        public IReadOnlyList<StandYouOwnedItem> Items => data.items;
        public event Action InventoryChanged;

        private string SavePath => Path.Combine(Application.persistentDataPath, SaveFile);

        private void Awake()
        {
            Load();
        }

        public bool Owns(string itemId)
        {
            return data.items.Exists(item => item.itemId == itemId && item.quantity > 0);
        }

        public bool AddItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0 || FindDefinition(itemId) == null)
                return false;

            StandYouOwnedItem owned = data.items.Find(item => item.itemId == itemId);
            if (owned == null)
                data.items.Add(new StandYouOwnedItem { itemId = itemId, quantity = quantity });
            else
                owned.quantity += quantity;

            Save();
            InventoryChanged?.Invoke();
            return true;
        }

        public bool Equip(string itemId)
        {
            if (!Owns(itemId)) return false;
            StandYouItemDefinition definition = FindDefinition(itemId);
            if (definition == null) return false;

            foreach (StandYouOwnedItem item in data.items)
            {
                StandYouItemDefinition other = FindDefinition(item.itemId);
                if (other != null && other.ItemType == definition.ItemType)
                    item.equipped = item.itemId == itemId;
            }

            Save();
            InventoryChanged?.Invoke();
            return true;
        }

        public StandYouItemDefinition FindDefinition(string itemId)
        {
            return itemCatalog.Find(item => item != null && item.ItemId == itemId);
        }

        private void Load()
        {
            if (!File.Exists(SavePath)) return;
            try
            {
                StandYouInventorySave loaded =
                    JsonUtility.FromJson<StandYouInventorySave>(File.ReadAllText(SavePath));
                if (loaded != null && loaded.items != null) data = loaded;
            }
            catch (Exception exception)
            {
                Debug.LogError("StandYou inventory load failed: " + exception.Message);
            }
        }

        private void Save()
        {
            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            }
            catch (Exception exception)
            {
                Debug.LogError("StandYou inventory save failed: " + exception.Message);
            }
        }
    }
}