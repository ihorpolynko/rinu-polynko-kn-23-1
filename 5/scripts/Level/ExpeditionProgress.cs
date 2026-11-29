using System.Collections.Generic;

namespace Archaeology
{
    /// <summary>
    /// Глобальний клас для збереження прогресу між сценами.
    /// Використовує статичні змінні, які не зникають при зміні сцени.
    /// </summary>
    public static class ExpeditionProgress
    {
        // Список ID зібраних артефактів (щоб вони не з'являлися знову)
        private static readonly HashSet<string> CollectedIds = new HashSet<string>();

        private static readonly HashSet<string> DefeatedIds = new HashSet<string>();
        public static int Score { get; private set; }
        public static int PlayerHealth { get; private set; } = -1;
        public static bool IsDefeated(string id) => DefeatedIds.Contains(id);
        public static void SetHealth(int health) => PlayerHealth = health;
        public static bool AwardDefeat(string id, int points)
        {
            if (!DefeatedIds.Add(id)) return false;
            Score += points;
            return true;
        }

        public static int TotalArtifacts => CollectedIds.Count;
        public static int TrapFalls { get; private set; }

        public static bool IsCollected(string id) => CollectedIds.Contains(id);

        public static void MarkCollected(string id) => CollectedIds.Add(id);

        public static void RegisterTrapFall() => TrapFalls++;

        // Спеціальний атрибут Unity, що скидає дані при натисканні "Play" в редакторі
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            CollectedIds.Clear();
            TrapFalls = 0;
            DefeatedIds.Clear();
            Score = 0;
            PlayerHealth = -1;
        }
    }
}
