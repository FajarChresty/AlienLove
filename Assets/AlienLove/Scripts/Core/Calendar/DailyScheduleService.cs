using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public static class DailyScheduleService
    {
        public const int MaxDailyActionSlots = 2;

        private static readonly Dictionary<string, int[]> NpcAvailableDays = new Dictionary<string, int[]>
        {
            { "NPC_LYRA", new[] { 1, 2, 3, 5, 6, 7 } },
            { "NPC_SERA", new[] { 1, 2, 4, 5, 7 } },
            { "NPC_BRAM", new[] { 2, 3, 4, 6, 7 } },
            { "NPC_NORA", new[] { 1, 3, 4, 6, 7 } },
            { "NPC_KAELEN", new[] { 2, 3, 5, 6, 7 } }
        };

        private static readonly Dictionary<string, string> NpcAbsenceReasons = new Dictionary<string, string>
        {
            { "NPC_LYRA", "Lyra sedang libur shift kafe hari ini." },
            { "NPC_SERA", "Sera sedang melakukan liputan lapangan di luar kota." },
            { "NPC_BRAM", "Bram sedang bertugas shift perbaikan di Pelabuhan Selatan." },
            { "NPC_NORA", "Nora sedang melakukan riset arsip tertutup hari ini." },
            { "NPC_KAELEN", "Kaelen sedang berburu piringan rekaman langka di sektor luar." }
        };

        public static bool IsLocationAvailable(LocationType location, int day, DayPhase phase, out string reason)
        {
            switch (location)
            {
                case LocationType.Home:
                    reason = "Apartemen pribadi selalu terbuka untuk beristirahat.";
                    return true;

                case LocationType.Office:
                    if (phase == DayPhase.WorkHours)
                    {
                        reason = "Kantor Agensi buka untuk melayani klien.";
                        return true;
                    }
                    reason = "Kantor Agensi sudah tutup setelah jam kerja. Layanan klien dibuka kembali besok pagi.";
                    return false;

                case LocationType.Downtown:
                    if (phase == DayPhase.Night)
                    {
                        reason = "Pusat Kota sudah tutup pada malam hari. Kembalilah ke Apartemen untuk tidur.";
                        return false;
                    }
                    reason = "Pusat Kota terbuka (Kafe & Promenade).";
                    return true;

                default:
                    reason = "Lokasi tersedia.";
                    return true;
            }
        }

        public static bool IsNpcAvailableOnDay(string npcId, int day)
        {
            if (string.IsNullOrEmpty(npcId)) return false;
            int[] days;
            if (!NpcAvailableDays.TryGetValue(npcId, out days))
            {
                return true;
            }

            for (int i = 0; i < days.Length; i++)
            {
                if (days[i] == day) return true;
            }
            return false;
        }

        public static IReadOnlyList<int> GetNpcAvailableDays(string npcId)
        {
            int[] days;
            if (!string.IsNullOrEmpty(npcId) && NpcAvailableDays.TryGetValue(npcId, out days))
            {
                return days;
            }
            return new[] { 1, 2, 3, 4, 5, 6, 7 };
        }

        public static string GetNpcScheduleSummary(string npcId)
        {
            var days = GetNpcAvailableDays(npcId);
            return "Hari " + string.Join(", ", days);
        }

        public static string GetNpcUnavailableReason(string npcId, int day)
        {
            string baseReason;
            if (!NpcAbsenceReasons.TryGetValue(npcId, out baseReason))
            {
                baseReason = "Tokoh ini tidak berada di Promenade hari ini.";
            }
            return string.Format("{0} (Hari ke-{1}). Jadwal hadir: {2}.",
                baseReason, day, GetNpcScheduleSummary(npcId));
        }
    }
}
