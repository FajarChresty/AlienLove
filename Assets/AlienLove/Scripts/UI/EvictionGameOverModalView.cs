using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class EvictionGameOverModalView : MonoBehaviour
    {
        private Text titleText;
        private Text loreText;
        private Text statsText;
        private Button restartBtn;

        public event Action OnRestartRequested;

        public void Initialize()
        {
            var mrt = GetComponent<RectTransform>();
            UIStyleHelper.SetRectFull(mrt);

            var bgImg = gameObject.GetComponent<Image>();
            if (bgImg == null) bgImg = gameObject.AddComponent<Image>();
            bgImg.sprite = UIStyleHelper.WhiteSprite;
            bgImg.color = new Color(0.04f, 0.02f, 0.03f, 0.98f);
            bgImg.raycastTarget = true;

            var centerPanel = new GameObject("GameOverCenterPanel", typeof(RectTransform), typeof(VerticalLayoutGroup));
            centerPanel.transform.SetParent(transform, false);

            var crt = centerPanel.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.pivot = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(620, 520);

            var vlg = centerPanel.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(32, 32, 28, 28);
            vlg.spacing = 16;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            titleText = UIStyleHelper.CreateText(centerPanel.transform, "Title", "GAME OVER: ANDA TELAH DIUSIR", 22, UIStyleHelper.ColorDanger, FontStyle.Bold, TextAnchor.MiddleCenter);
            titleText.gameObject.AddComponent<LayoutElement>().minHeight = 36;

            var subtitle = UIStyleHelper.CreateText(centerPanel.transform, "Sub", "GAGAL MEMBAYAR SEWA APARTEMEN 50 CREDITS (HARI KE-7)", 12, UIStyleHelper.ColorWarning, FontStyle.Bold, TextAnchor.MiddleCenter);
            subtitle.gameObject.AddComponent<LayoutElement>().minHeight = 20;

            var divider = UIStyleHelper.CreateText(centerPanel.transform, "Div", "----------------------------------------------------------------", 11, UIStyleHelper.ColorDanger, FontStyle.Normal, TextAnchor.MiddleCenter);
            divider.gameObject.AddComponent<LayoutElement>().minHeight = 14;

            loreText = UIStyleHelper.CreateText(centerPanel.transform, "Lore",
                "Otoritas keamanan stasiun antariksa datang bersama pemilik kontrakan tepat pada pergantian minggu.\n\n" +
                "Karena saldo kas Anda tidak mencukupi untuk melunasi tagihan sewa apartemen 50 credits, pintu apartemen Anda disegel dan barang-barang pribadi Anda dipindahkan ke lorong stasiun.\n\n" +
                "Izin praktik biro jodoh antargalaksi Anda dicabut secara resmi. Petualangan perjodohan alien Anda berakhir di sini.",
                13, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.MiddleCenter);
            var lLe = loreText.gameObject.AddComponent<LayoutElement>();
            lLe.minHeight = 130;
            lLe.flexibleHeight = 1;

            var statsBox = UIStyleHelper.CreatePanel(centerPanel.transform, "StatsBox", new Color(0.10f, 0.08f, 0.10f, 0.95f), new RectOffset(16, 16, 12, 12));
            var sble = statsBox.AddComponent<LayoutElement>();
            sble.minHeight = 90;
            sble.preferredHeight = 100;

            statsText = UIStyleHelper.CreateText(statsBox.transform, "StatsTxt", "Memuat statistik...", 12, UIStyleHelper.ColorTextPrimary, FontStyle.Normal, TextAnchor.MiddleCenter);

            restartBtn = UIStyleHelper.CreateButton(centerPanel.transform, "RestartBtn", "🔄 Mulai Ulang Permainan (Restart Game)", UIStyleHelper.ColorPrimary, () =>
            {
                OnRestartClicked();
            });
            var rble = restartBtn.gameObject.AddComponent<LayoutElement>();
            rble.minHeight = 46;
            rble.preferredHeight = 48;

            gameObject.SetActive(false);
        }

        public void ShowGameOver(string reason)
        {
            gameObject.SetActive(true);

            var eco = GameEconomyManager.Instance;
            if (eco != null && statsText != null)
            {
                statsText.text = string.Format(
                    "STATISTIK AKHIR PERJALANAN:\n" +
                    "• Hari Bertahan: {0} Hari (Minggu ke-{1})\n" +
                    "• Pasangan Berhasil Dijodohkan: {2} Pasangan\n" +
                    "• Total Kredit Pernah Dihasilkan: {3} cr\n" +
                    "• Saldo Kas Terakhir: {4} cr (Kurang {5} cr untuk sewa)",
                    eco.TotalDaysSurvived, eco.CurrentWeek, eco.TotalClientsMatched, eco.TotalLifetimeEarnings,
                    eco.Credits, Mathf.Max(0, 50 - eco.Credits));
            }
        }

        private void OnRestartClicked()
        {
            var eco = GameEconomyManager.Instance;
            if (eco != null)
            {
                eco.RestartGame();
            }

            gameObject.SetActive(false);
            OnRestartRequested?.Invoke();
        }
    }
}
