using System;
using System.Collections.Generic;
using UnityEngine;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public enum AlienRaceType
    {
        Blue,
        Red,
        Green
    }

    public class AlienAvatarService
    {
        private static AlienAvatarService instance;
        public static AlienAvatarService Instance
        {
            get
            {
                if (instance == null) instance = new AlienAvatarService();
                return instance;
            }
        }

        private Sprite blueSprite;
        private Sprite redSprite;
        private Sprite greenSprite;
        private Sprite mcSprite;

        private readonly ModularCharacterAssembler modularAssembler = new ModularCharacterAssembler();
        private readonly Dictionary<string, Sprite> modularPortraitCache = new Dictionary<string, Sprite>();

        public ModularCharacterAssembler ModularAssembler => modularAssembler;

        public AlienAvatarService()
        {
            LoadPortraits();
        }

        public Sprite GetMcPortrait()
        {
            if (mcSprite != null) return mcSprite;
            mcSprite = CreateProceduralMcSprite();
            return mcSprite;
        }

        private Sprite CreateProceduralMcSprite()
        {
            int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            Color goldAura = new Color(0.9f, 0.7f, 0.2f);
            Color darkSilhouette = new Color(0.08f, 0.10f, 0.16f, 1f);
            Color visorColor = new Color(0.2f, 0.85f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x - size * 0.5f) / (size * 0.5f);
                    float v = (y - size * 0.5f) / (size * 0.5f);
                    float dist = Mathf.Sqrt(u * u + v * v);

                    float aura = Mathf.Clamp01(1f - dist * 0.95f);
                    Color col = Color.Lerp(new Color(0.06f, 0.08f, 0.14f), goldAura, aura * 0.55f);

                    float headDist = Mathf.Sqrt(u * u * 1.25f + (v - 0.12f) * (v - 0.12f));
                    bool inHead = headDist < 0.44f;

                    bool inShoulders = (v < -0.32f && Mathf.Abs(u) < 0.9f);
                    bool inTie = (v < -0.32f && Mathf.Abs(u) < 0.12f);

                    if (inHead || inShoulders)
                    {
                        col = darkSilhouette;

                        if (v > 0.08f && v < 0.20f && Mathf.Abs(u) < 0.32f)
                        {
                            col = visorColor;
                        }

                        if (inTie)
                        {
                            col = new Color(0.9f, 0.7f, 0.2f);
                        }
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private void LoadPortraits()
        {
            blueSprite = LoadOrGenerate(AlienRaceType.Blue, new Color(0.05f, 0.45f, 0.85f), "portrait_alien_blue");
            redSprite = LoadOrGenerate(AlienRaceType.Red, new Color(0.85f, 0.2f, 0.25f), "portrait_alien_red");
            greenSprite = LoadOrGenerate(AlienRaceType.Green, new Color(0.2f, 0.75f, 0.4f), "portrait_alien_green");
        }

        public AlienRaceType GetRace(string originId, string characterId)
        {
            if (!string.IsNullOrEmpty(originId))
            {
                string o = originId.ToLowerInvariant();
                if (o.Contains("biru") || o.Contains("blue") || o.Contains("aquaris")) return AlienRaceType.Blue;
                if (o.Contains("merah") || o.Contains("red") || o.Contains("pyros")) return AlienRaceType.Red;
                if (o.Contains("hijau") || o.Contains("green") || o.Contains("verdant")) return AlienRaceType.Green;
            }

            int hash = Math.Abs((characterId ?? "").GetHashCode());
            int mod = hash % 3;
            if (mod == 0) return AlienRaceType.Blue;
            if (mod == 1) return AlienRaceType.Red;
            return AlienRaceType.Green;
        }

        public Sprite GetPortrait(AlienRaceType race)
        {
            switch (race)
            {
                case AlienRaceType.Blue: return blueSprite;
                case AlienRaceType.Red: return redSprite;
                case AlienRaceType.Green: return greenSprite;
                default: return blueSprite;
            }
        }

        public Sprite GetPortraitForCharacter(string originId, string characterId, ModularAppearanceData appearance = null)
        {
            if (string.IsNullOrEmpty(characterId))
            {
                return GetPortrait(GetRace(originId, characterId));
            }

            string cacheKey = characterId + "|" + (originId ?? "");
            Sprite cached;
            if (modularPortraitCache.TryGetValue(cacheKey, out cached) && cached != null)
            {
                return cached;
            }

            var recipe = modularAssembler.BuildDeterministicRecipe(characterId, originId, appearance);
            Sprite assembled = modularAssembler.AssemblePortrait(recipe, 128);
            if (assembled != null)
            {
                modularPortraitCache[cacheKey] = assembled;
                return assembled;
            }

            return GetPortrait(GetRace(originId, characterId));
        }

        public ModularCharacterRecipe BuildRecipeForCharacter(string originId, string characterId, ModularAppearanceData appearance = null)
        {
            return modularAssembler.BuildDeterministicRecipe(characterId, originId, appearance);
        }

        public Color GetRaceColor(AlienRaceType race)
        {
            switch (race)
            {
                case AlienRaceType.Blue: return new Color(0.22f, 0.74f, 0.97f);
                case AlienRaceType.Red: return new Color(0.97f, 0.35f, 0.4f);
                case AlienRaceType.Green: return new Color(0.3f, 0.88f, 0.55f);
                default: return Color.white;
            }
        }

        public string GetRaceLabel(AlienRaceType race)
        {
            switch (race)
            {
                case AlienRaceType.Blue: return "Ras Biru (Aquaris)";
                case AlienRaceType.Red: return "Ras Merah (Pyros)";
                case AlienRaceType.Green: return "Ras Hijau (Verdant)";
                default: return "Ras Alien";
            }
        }

        private Sprite LoadOrGenerate(AlienRaceType race, Color baseColor, string assetName)
        {
            Sprite s = Resources.Load<Sprite>("Portraits/" + assetName);
            if (s != null) return s;

#if UNITY_EDITOR

            string path = "Assets/AlienLove/Art/Portraits/" + assetName + ".png";
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s != null) return s;
#endif

            return CreateProceduralSilhouetteSprite(race, baseColor);
        }

        private Sprite CreateProceduralSilhouetteSprite(AlienRaceType race, Color raceColor)
        {
            int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            Color bgColor = Color.Lerp(Color.black, raceColor, 0.25f);
            Color darkSilhouette = new Color(0.08f, 0.08f, 0.12f, 1f);
            Color eyeColor = race == AlienRaceType.Blue ? Color.cyan : (race == AlienRaceType.Red ? new Color(1f, 0.8f, 0.2f) : Color.green);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x - size * 0.5f) / (size * 0.5f);
                    float v = (y - size * 0.5f) / (size * 0.5f);
                    float dist = Mathf.Sqrt(u * u + v * v);

                    float aura = Mathf.Clamp01(1f - dist * 0.9f);
                    Color col = Color.Lerp(new Color(0.04f, 0.06f, 0.1f), raceColor, aura * 0.6f);

                    float headDist = Mathf.Sqrt(u * u * 1.3f + (v - 0.1f) * (v - 0.1f));
                    bool inHead = headDist < 0.45f;

                    bool inShoulders = (v < -0.3f && Mathf.Abs(u) < 0.85f);

                    bool inFeatures = false;
                    if (race == AlienRaceType.Blue)
                    {
                        if (v > 0.35f && v < 0.8f && Mathf.Abs(u) < (0.8f - v) * 0.5f) inFeatures = true;
                    }
                    else if (race == AlienRaceType.Red)
                    {
                        if (v > 0.25f && v < 0.75f && (Mathf.Abs(u - 0.35f) < 0.12f || Mathf.Abs(u + 0.35f) < 0.12f)) inFeatures = true;
                    }
                    else if (race == AlienRaceType.Green)
                    {
                        if (v > 0.35f && v < 0.75f && (Mathf.Abs(u - 0.3f) < 0.08f || Mathf.Abs(u + 0.3f) < 0.08f)) inFeatures = true;
                    }

                    if (inHead || inShoulders || inFeatures)
                    {
                        col = darkSilhouette;

                        float eyeY = 0.08f;
                        float leftEye = Mathf.Sqrt((u + 0.18f) * (u + 0.18f) * 2f + (v - eyeY) * (v - eyeY) * 4f);
                        float rightEye = Mathf.Sqrt((u - 0.18f) * (u - 0.18f) * 2f + (v - eyeY) * (v - eyeY) * 4f);
                        if (leftEye < 0.1f || rightEye < 0.1f)
                        {
                            col = eyeColor;
                        }
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
