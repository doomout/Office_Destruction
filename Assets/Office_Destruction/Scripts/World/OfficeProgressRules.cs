using System;
namespace Office_Destruction
{
    public static class OfficeProgressRules
    {
        public static int Required(int total) { return total; }
        public static bool ExitReady(int destroyed, int totalProps, int defeated, int totalEnemies)
        { return defeated >= totalEnemies; }
        public static bool TimerRuns(int room) { return false; }
        public static float Heal(float health) { return Math.Min(100, health + 30); }
    }
}
