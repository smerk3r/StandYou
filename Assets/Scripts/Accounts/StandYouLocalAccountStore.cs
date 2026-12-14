using System;
using System.IO;
using UnityEngine;

namespace StandYou.Accounts
{
    // Local prototype profile storage only. This is not online authentication.
    // Never store real passwords or authentication tokens in this file.
    public sealed class StandYouLocalAccountStore : MonoBehaviour
    {
        private const string FileName = "standyou_profile.json";
        public StandYouPlayerProfile CurrentProfile { get; private set; }

        private string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        public bool CreateLocalProfile(string username)
        {
            string cleanName = (username ?? string.Empty).Trim();
            if (cleanName.Length < 3 || cleanName.Length > 16)
                return false;

            CurrentProfile = new StandYouPlayerProfile
            {
                accountId = Guid.NewGuid().ToString("N"),
                username = cleanName,
                level = 1,
                coins = 0,
                createdUtc = DateTime.UtcNow.ToString("o")
            };
            Save();
            return true;
        }

        public bool Load()
        {
            if (!File.Exists(SavePath)) return false;
            try
            {
                string json = File.ReadAllText(SavePath);
                CurrentProfile = JsonUtility.FromJson<StandYouPlayerProfile>(json);
                return CurrentProfile != null && !string.IsNullOrWhiteSpace(CurrentProfile.accountId);
            }
            catch (Exception exception)
            {
                Debug.LogError("StandYou profile could not be loaded: " + exception.Message);
                return false;
            }
        }

        public void Save()
        {
            if (CurrentProfile == null) return;
            try
            {
                string json = JsonUtility.ToJson(CurrentProfile, true);
                string tempPath = SavePath + ".tmp";
                File.WriteAllText(tempPath, json);
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(tempPath, SavePath);
            }
            catch (Exception exception)
            {
                Debug.LogError("StandYou profile could not be saved: " + exception.Message);
            }
        }

        public void SignOutLocal()
        {
            CurrentProfile = null;
        }
    }
}