using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public enum NewsSourceType
    {
        HoloNews,
        LocalRadio
    }

    [Serializable]
    public class DailyNewsEntry
    {
        public int day;
        public NewsSourceType sourceType;
        public string sourceLabel;
        public string headline;
        public string bodyText;
        public string atmosphereNote;
        public int threatLevelPercent;
        public string evacuationStatus;
    }

    public static class NeraNewsCatalog
    {
        private static readonly List<DailyNewsEntry> DemoEntries = new List<DailyNewsEntry>
        {
            new DailyNewsEntry
            {
                day = 1,
                sourceType = NewsSourceType.HoloNews,
                sourceLabel = "NERA HOLO-NEWS // EDISI PAGI",
                headline = "Bajak Laut Terdeteksi di Sektor Luar - Aliansi Veyrika Siaga",
                bodyText = "Laporan intelijen Aliansi Veyrika mengonfirmasi pergerakan armada bajak laut menuju pinggiran sektor Nera. Serangan diperkirakan berpotensi terjadi tahun depan untuk mengincar cadangan mineral planet ini. Otoritas meminta warga tetap tenang dan melanjutkan aktivitas harian.",
                atmosphereNote = "\"Baru hari pertama kerja minggu ini, sudah ada kabar begini... Semoga meja kerja di agensi tetap ramai.\"",
                threatLevelPercent = 20,
                evacuationStatus = "Siaga Awal - Belum Ada Evakuasi"
            },
            new DailyNewsEntry
            {
                day = 2,
                sourceType = NewsSourceType.LocalRadio,
                sourceLabel = "RADIO LOKAL NERA // FREKUENSI 88.4",
                headline = "Patroli Perbatasan Diperketat, Pasokan Kargo Masih Stabil",
                bodyText = "Siaran pagi Radio Nera melaporkan kapal patroli Veyrika masih berjaga di orbit luar. Meski demikian, beberapa pedagang pelabuhan mulai menimbun ransum karena khawatir rute dagang terganggu dalam beberapa bulan mendatang.",
                atmosphereNote = "\"Orang-orang di kafe masih bercanda seperti biasa, tapi tatapan mereka ke langit agak berbeda hari ini.\"",
                threatLevelPercent = 28,
                evacuationStatus = "Pemantauan Rute Sipil"
            },
            new DailyNewsEntry
            {
                day = 3,
                sourceType = NewsSourceType.HoloNews,
                sourceLabel = "NERA HOLO-NEWS // BULETIN DARURAT",
                headline = "Aliansi Veyrika Buka Pendataan Evakuasi Bertahap Gelombang 1",
                bodyText = "Dewan Eksekutif Veyrika mengakui armada pertahanan di tepi luar tidak cukup kuat untuk menjamin keamanan penuh Nera tahun depan. Posko pendaftaran evakuasi sukarela resmi dibuka di Pelabuhan Utara bagi keluarga dan pekerja non-esensial.",
                atmosphereNote = "\"Keluarga kita sudah 12 generasi di Nera... Meninggalkan planet ini bukan keputusan mudah bagi siapa pun.\"",
                threatLevelPercent = 38,
                evacuationStatus = "Tahap 1: Pendataan Sukarela Dibuka"
            },
            new DailyNewsEntry
            {
                day = 4,
                sourceType = NewsSourceType.LocalRadio,
                sourceLabel = "RADIO LOKAL NERA // DIALOG WARGA",
                headline = "Dilema Warga Nera: Bertahan atau Mencari Pelabuhan Baru?",
                bodyText = "Banyak penduduk generasi ke-12 menolak mendaftar evakuasi. Uniknya, biro jodoh dan kafe kota justru semakin ramai, karena warga merasa perlu membangun ikatan personal sebelum masa depan semakin tidak menentu.",
                atmosphereNote = "\"Di tengah ketidakpastian, justru makin banyak alien yang ingin menemukan pasangan hidupnya.\"",
                threatLevelPercent = 46,
                evacuationStatus = "Tahap 1: Antrean Pendaftaran Meningkat"
            },
            new DailyNewsEntry
            {
                day = 5,
                sourceType = NewsSourceType.HoloNews,
                sourceLabel = "NERA HOLO-NEWS // LAPORAN PELABUHAN",
                headline = "Kapal Angkut Evakuasi Pertama Lepas Landas dari Pelabuhan Selatan",
                bodyText = "Sebanyak 1.200 warga telah diberangkatkan menuju planet inti Aliansi Veyrika pagi ini. Sementara itu, stasiun sensor mendeteksi gangguan sinyal radio bajak laut di sabuk asteroid luar Nera.",
                atmosphereNote = "\"Beberapa kursi di kafe mulai kosong, tapi lampu kota masih menyala terang.\"",
                threatLevelPercent = 56,
                evacuationStatus = "Tahap 2: Keberangkatan Gelombang Pertama"
            },
            new DailyNewsEntry
            {
                day = 6,
                sourceType = NewsSourceType.LocalRadio,
                sourceLabel = "RADIO LOKAL NERA // SIARAN MALAM",
                headline = "Aliansi Veyrika Pangkas Anggaran Pertahanan Sektor Pinggiran",
                bodyText = "Komandan garnisun menyatakan fokus utama Aliansi kini adalah evakuasi aman, bukan pertempuran terbuka. Warga diimbau menyiapkan tabungan kredit dan dokumen identitas antarsistem.",
                atmosphereNote = "\"Sewa apartemen tetap harus dibayar besok. Hidup terus berjalan, krisis atau tidak.\"",
                threatLevelPercent = 66,
                evacuationStatus = "Tahap 2: Perluasan Kuota Evakuasi"
            },
            new DailyNewsEntry
            {
                day = 7,
                sourceType = NewsSourceType.HoloNews,
                sourceLabel = "NERA HOLO-NEWS // EDISI MINGGUAN",
                headline = "Akhir Pekan Pertama Krisis: Nera Bertahan dalam Ketidakpastian",
                bodyText = "Menutup minggu ini, otoritas kota memastikan layanan publik dan agensi lokal tetap beroperasi normal. Gelombang evakuasi kedua dijadwalkan pekan depan sembari menanti laporan pengintaian terbaru terhadap armada bajak laut.",
                atmosphereNote = "\"Satu minggu terlewati di Nera. Hari ini penentuan sewa apartemen, dan awal babak baru bagi komunitas ini.\"",
                threatLevelPercent = 74,
                evacuationStatus = "Tahap 3: Persiapan Gelombang Kedua"
            }
        };

        public static DailyNewsEntry GetNewsForDay(int day, int week = 1)
        {
            if (day < 1) day = 1;
            int idx = (day - 1) % DemoEntries.Count;
            var template = DemoEntries[idx];

            if (week <= 1 && day <= DemoEntries.Count)
            {
                return template;
            }

            return new DailyNewsEntry
            {
                day = day,
                sourceType = template.sourceType,
                sourceLabel = template.sourceLabel + " (Minggu " + week + ")",
                headline = "[Minggu " + week + "] " + template.headline,
                bodyText = template.bodyText,
                atmosphereNote = template.atmosphereNote,
                threatLevelPercent = Math.Min(95, template.threatLevelPercent + (week - 1) * 10),
                evacuationStatus = template.evacuationStatus
            };
        }

        public static IReadOnlyList<DailyNewsEntry> GetAllDemoEntries()
        {
            return DemoEntries;
        }
    }
}
