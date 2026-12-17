namespace Brainrot.Services
{
    public static class Scoring
    {
        // Jawaban salah = 0.
        // Dalam batas waktu: round(Points * (1 - 0.5 * elapsed / limit)),
        // instan dapat poin penuh, tepat di batas dapat separuh,
        // streak >= 3 tambah bonus 100.
        // Lewat batas waktu: streak 1-2 maksimal 300 poin.
        // Lewat batas waktu dan streak >= 3: 500 poin, naik 100
        // tiap soal selama streak berlanjut (streak 4 = 600, 5 = 700).
        public static int Compute(int basePoints, long elapsedMs, int timeLimitSec, int currentStreak, bool isCorrect)
        {
            if (!isCorrect) return 0;
            long limitMs = (long)timeLimitSec * 1000L;
            if (limitMs <= 0) limitMs = 1;

            if (elapsedMs > limitMs)
            {
                if (currentStreak >= 3) return 500 + (currentStreak - 3) * 100;
                return Math.Min(300, basePoints);
            }

            long clamped = Math.Min(Math.Max(elapsedMs, 0), limitMs);
            double factor = 1.0 - 0.5 * ((double)clamped / limitMs);
            int points = (int)Math.Round(basePoints * factor);
            if (currentStreak >= 3) points += Question.StreakBonusPoints;
            return points;
        }
    }
}