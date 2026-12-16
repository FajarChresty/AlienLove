using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public enum SocialActivityType
    {
        FreeChat = 0,
        SimpleSocial = 1,
        SpecialCharacter = 2
    }

    [Serializable]
    public class PersonalCharacterDefinition
    {
        public string characterId;
        public string displayName;
        public string roleTitle;
        public string originId;
        public bool isRomanceInterest;
        public string bio;

        public string simpleActivityName;
        public int simpleActivityCost = 3;
        public string simpleActivityResponse;

        public string specialActivityName;
        public int specialActivityCost = 8;
        public string specialActivityResponse;

        public List<string> chatLines = new List<string>();
        public ModularAppearanceData appearance;
    }

    [Serializable]
    public class PersonalRelationshipState
    {
        public string characterId;
        public int bondPoints;
        public bool talkedToday;
        public bool didActivityToday;
        public int totalInteractions;
    }

    public static class PersonalCharacterCatalog
    {
        public const int SimpleActivityCost = 3;

        private static readonly List<PersonalCharacterDefinition> DefaultCharacters = new List<PersonalCharacterDefinition>
        {
            new PersonalCharacterDefinition
            {
                characterId = "NPC_LYRA",
                displayName = "Lyra Vance",
                roleTitle = "Barista Kafe Stasiun (Potensi Romance)",
                originId = "Ras Biru (Aquaris)",
                isRomanceInterest = true,
                bio = "Barista ramah yang mengenal hampir semua warga distrik kota. Ia selalu menyisakan kursi pojok untuk Anda selepas jam kerja.",
                simpleActivityName = "Ngopi Santai di Meja Bar",
                simpleActivityCost = 3,
                simpleActivityResponse = "Lyra tersenyum hangat sambil menyeduh teh nebula. \"Kadang aku iri sama klienmu, karena mereka punya seseorang yang mencarikan pasangan. Untung kamu sering mampir ke sini.\"",
                specialActivityName = "Mencicipi Kopi Bintang Langka",
                specialActivityCost = 7,
                specialActivityResponse = "Kalian berbagi cangkir kopi bintang terakhir sebelum kapal kargo berhenti beroperasi. Lyra menatap Anda lebih lama dari biasanya: \"Kalau Nera benar-benar dievakuasi, jangan lupa ajak aku bicara dulu, ya.\"",
                chatLines = new List<string>
                {
                    "\"Kerjaan hari ini berat? Duduk dulu, kafe ini selalu buka buat kamu.\"",
                    "\"Aku dengar beberapa pelanggan mulai membungkus barang mereka untuk gelombang evakuasi berikutnya.\"",
                    "\"Kamu tahu, dari semua orang di sektor ini, kamu satu-satunya yang masih mendengarkan cerita orang lain dengan tulus.\""
                }
            },
            new PersonalCharacterDefinition
            {
                characterId = "NPC_SERA",
                displayName = "Sera Kaelis",
                roleTitle = "Ahli Botani & Jurnalis (Potensi Romance)",
                originId = "Ras Hijau (Verdant)",
                isRomanceInterest = true,
                bio = "Peneliti kebun hidroponik yang juga menulis kolom harian untuk Nera Holo-News. Idealis namun menyimpan kekhawatiran soal masa depan planet.",
                simpleActivityName = "Jalan Sore di Kubah Hidroponik",
                simpleActivityCost = 3,
                simpleActivityResponse = "Sera menunjukkan tunas lumut bercahaya yang baru tumbuh. \"Meskipun orang-orang cemas soal bajak laut, tanaman ini tetap tumbuh. Rasanya menenangkan melihat sesuatu yang masih punya harapan.\"",
                specialActivityName = "Tur Kebun Malam & Piknik",
                specialActivityCost = 8,
                specialActivityResponse = "Di bawah lampu bioluminesen kubah taman, Sera bersandar pelan. \"Aku menulis berita krisis setiap hari, tapi bersamamu... untuk pertama kalinya aku tidak merasa sendirian di Nera.\"",
                chatLines = new List<string>
                {
                    "\"Aku baru saja mengirim draf berita pagi. Semoga tidak terlalu membuat warga panik.\"",
                    "\"Tanaman Verdant butuh cahaya stabil, sama seperti hubungan yang butuh kejujuran.\"",
                    "\"Kalau nanti ada waktu luang lagi, mampirlah ke kubah taman bersamaku.\""
                }
            },
            new PersonalCharacterDefinition
            {
                characterId = "NPC_BRAM",
                displayName = "Bram Torvak",
                roleTitle = "Teknisi Pelabuhan Evakuasi",
                originId = "Ras Merah (Pyros)",
                isRomanceInterest = false,
                bio = "Mekanik senior di Pelabuhan Selatan yang memperbaiki kapal angkut Aliansi Veyrika. Sumber informasi tepercaya soal situasi luar angkasa.",
                simpleActivityName = "Traktir Minum di Kantin Pelabuhan",
                simpleActivityCost = 3,
                simpleActivityResponse = "Bram meneguk minuman elektrolitnya. \"Armada Veyrika cuma kirim dua kapal pengawal bulan ini. Kalau mau bertahan, pastikan tabungan kreditmu aman, kawan.\"",
                specialActivityName = "Tur Hanggar & Makan Malam",
                specialActivityCost = 6,
                specialActivityResponse = "Bram memperlihatkan jadwal penerbangan evakuasi rahasia. \"Belum banyak yang tahu, tapi tahun depan bakal panas. Aku senang punya teman di kota yang masih peduli menyatukan orang-orang.\"",
                chatLines = new List<string>
                {
                    "\"Mesin kapal angkut tua itu rewel, tapi masih cukup kuat bawa seribu penumpang.\"",
                    "\"Jangan lupa makan teratur, agen. Kerja di meja terus bisa bikin kepala berasap.\"",
                    "\"Kalau ada klien yang berasal dari pelabuhan, biasanya mereka keras kepala tapi setia.\""
                }
            },
            new PersonalCharacterDefinition
            {
                characterId = "NPC_NORA",
                displayName = "Nora Velis",
                roleTitle = "Arsiparis Sejarah Nera",
                originId = "Ras Biru (Aquaris)",
                isRomanceInterest = false,
                bio = "Penjaga arsip budaya 12 generasi Nera. Ia membantu Anda memahami kebiasaan unik berbagai ras keturunan manusia di tahun 5351.",
                simpleActivityName = "Diskusi Sejarah di Ruang Arsip",
                simpleActivityCost = 3,
                simpleActivityResponse = "Nora membuka tablet holografik kuno. \"Dua belas generasi lalu, leluhur kami mendarat di Nera dengan harapan baru. Kami tidak akan menyerahkan sejarah ini begitu saja.\"",
                specialActivityName = "Jamuan Teh Tradisional Nera",
                specialActivityCost = 9,
                specialActivityResponse = "Nora menyajikan teh daun perak warisan generasi pertama. \"Kau datang dari masa lalu lewat tidur panjang kriogenik, namun kau memahami hati warga Nera lebih baik daripada pejabat Aliansi.\"",
                chatLines = new List<string>
                {
                    "\"Setiap ras punya pantangan dan deal-breaker budaya masing-masing. Telitilah saat mewawancarai klien.\"",
                    "\"Banyak warga tua memilih tinggal apa pun yang terjadi tahun depan.\"",
                    "\"Catatan pernikahan di arsip kami meningkat sejak rumor evakuasi menyebar.\""
                }
            },
            new PersonalCharacterDefinition
            {
                characterId = "NPC_KAELEN",
                displayName = "Kaelen Drax",
                roleTitle = "Kolektor Musik Lo-Fi & Info Kota",
                originId = "Ras Merah (Pyros)",
                isRomanceInterest = false,
                bio = "Pemilik kios rekaman lo-fi retro dan papan rumor kota. Selalu tahu berita bawah tanah dan suasana hati penduduk distrik.",
                simpleActivityName = "Dengar Piringan Lo-Fi Bersama",
                simpleActivityCost = 3,
                simpleActivityResponse = "Alunan synth lo-fi mengalun pelan. \"Musik tua dari Bumi abad ke-21 masih paling pas buat menenangkan pikiran di planet terpencil ini.\"",
                specialActivityName = "Sesi VIP Rekaman Langka & Makan",
                specialActivityCost = 10,
                specialActivityResponse = "Kaelen memutar kaset rekaman asli era Anda sebelum kriogenik. \"Gila ya, suara dari ribuan tahun lalu masih bikin hati hangat. Terima kasih sudah menjaga suasana kota tetap hidup, bro.\"",
                chatLines = new List<string>
                {
                    "\"Radio lokal suka mutar lagu lo-fi setiap malam biar warga nggak stres mikirin bajak laut.\"",
                    "\"Katanya ada beberapa klien di biro jodoh yang sengaja menyembunyikan sifat aslinya di CV. Hati-hati!\"",
                    "\"Butuh suasana santai? Mampir saja ke kiosku kapan saja.\""
                }
            }
        };

        private static List<PersonalCharacterDefinition> activeCharacters;

        private static List<PersonalCharacterDefinition> ActiveCharacters
        {
            get
            {
                if (activeCharacters == null)
                {
                    activeCharacters = new List<PersonalCharacterDefinition>(DefaultCharacters);
                }
                return activeCharacters;
            }
        }

        public static void LoadFromDefinitions(IEnumerable<PersonalCharacterDefinition> definitions)
        {
            if (definitions == null) return;
            var loaded = new List<PersonalCharacterDefinition>();
            foreach (var def in definitions)
            {
                if (def != null && !string.IsNullOrEmpty(def.characterId))
                {
                    loaded.Add(def);
                }
            }
            if (loaded.Count > 0)
            {
                activeCharacters = loaded;
            }
        }

        public static void ResetToDefaults()
        {
            activeCharacters = new List<PersonalCharacterDefinition>(DefaultCharacters);
        }

        public static IReadOnlyList<PersonalCharacterDefinition> GetAll()
        {
            return ActiveCharacters;
        }

        public static PersonalCharacterDefinition GetById(string id)
        {
            var list = ActiveCharacters;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].characterId == id) return list[i];
            }
            return null;
        }
    }
}
