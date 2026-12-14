using System;

namespace StandYou.Accounts
{
    [Serializable]
    public sealed class StandYouPlayerProfile
    {
        public string accountId;
        public string username;
        public int level = 1;
        public int experience;
        public int wins;
        public int losses;
        public int kills;
        public int deaths;
        public int coins;
        public string selectedCharacterId;
        public string createdUtc;

        public float KillDeathRatio => deaths <= 0 ? kills : (float)kills / deaths;

        public void AddExperience(int amount)
        {
            if (amount <= 0) return;
            experience += amount;
            while (experience >= ExperienceRequiredForNextLevel(level))
            {
                experience -= ExperienceRequiredForNextLevel(level);
                level++;
            }
        }

        public static int ExperienceRequiredForNextLevel(int currentLevel)
        {
            return Math.Max(100, currentLevel * 250);
        }
    }
}