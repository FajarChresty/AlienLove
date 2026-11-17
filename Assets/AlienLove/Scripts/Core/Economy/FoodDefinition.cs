using System;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class FoodDefinition
    {
        public FoodId foodId;
        public string displayName;
        public int cost;
        public string description;
        public string effectDescription;
        public Color placeholderColor;

        public FoodDefinition(FoodId foodId, string displayName, int cost, string description, string effectDescription, Color placeholderColor)
        {
            this.foodId = foodId;
            this.displayName = displayName;
            this.cost = cost;
            this.description = description;
            this.effectDescription = effectDescription;
            this.placeholderColor = placeholderColor;
        }

        public static FoodDefinition[] GetCatalog()
        {
            return new[]
            {
                new FoodDefinition(
                    FoodId.Simple,
                    "Ransum Sintetis (Simple)",
                    2,
                    "Pasta kalori sintetis stasiun antariksa. Rasa hambar namun mengganjal perut.",
                    "Hemat biaya, mencegah kelaparan dasar.",
                    new Color(0.65f, 0.48f, 0.35f)
                ),
                new FoodDefinition(
                    FoodId.Standard,
                    "Hidroponik Segar (Standard)",
                    4,
                    "Sayuran segar dari kubah hidroponik dengan sari protein nabati seimbang.",
                    "Nutrisi optimal, stamina kerja & fokus terjaga prima.",
                    new Color(0.18f, 0.65f, 0.38f)
                ),
                new FoodDefinition(
                    FoodId.Premium,
                    "Steak Lumut Bintang (Premium)",
                    7,
                    "Hidangan mewah koki stasiun dengan lumut galaksi & nektar nebula eksotis.",
                    "Nutrisi mewah, kepuasan tinggi & moral agensi melonjak.",
                    new Color(0.65f, 0.25f, 0.85f)
                ),
                new FoodDefinition(
                    FoodId.Snack,
                    "Biskuit Energi (Snack)",
                    2,
                    "Camilan krispi rasa umami galaksi untuk dinikmati di waktu senggang.",
                    "Camilan ekstra pengusir penat.",
                    new Color(0.92f, 0.65f, 0.15f)
                )
            };
        }
    }
}
