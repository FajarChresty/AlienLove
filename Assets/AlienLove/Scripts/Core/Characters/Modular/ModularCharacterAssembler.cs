using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public class AssembledPortraitLayer
    {
        public PortraitLayerCategory category;
        public ModularPartDefinition part;
        public Color tint;
        public int renderOrder;
    }

    public class ModularCharacterAssembler
    {
        private readonly ModularPartLibrary library;

        public ModularPartLibrary Library { get { return library; } }

        public ModularCharacterAssembler(ModularPartLibrary partLibrary = null)
        {
            library = partLibrary ?? ModularPartLibrary.CreateDefaultPlaceholderLibrary();
        }

        public ModularCharacterRecipe BuildDeterministicRecipe(
            string characterId,
            string originId,
            ModularAppearanceData overrideData = null)
        {
            CharacterOrigin origin = CharacterOriginUtility.ParseOrigin(originId, characterId);
            int seed = !string.IsNullOrEmpty(characterId) ? characterId.GetHashCode() : 101;
            var rng = new System.Random(seed);

            var recipe = new ModularCharacterRecipe
            {
                characterId = characterId,
                origin = origin
            };

            ApplyOriginPalette(recipe, origin, rng, overrideData);

            var selectedIds = new HashSet<string>();
            var collectedTags = new HashSet<string>();

            // 1. Body
            var bodyPart = PickOrOverride(PortraitLayerCategory.Body, overrideData != null ? overrideData.bodyPartId : null,
                origin, characterId, null, null, selectedIds, collectedTags, rng, allowEmpty: false);
            if (bodyPart != null)
            {
                recipe.bodyPartId = bodyPart.partId;
                RegisterPartContext(bodyPart, selectedIds, collectedTags);
            }
            BodyBuildCategory? bodyBuild = bodyPart != null ? bodyPart.providedBodyBuild : (BodyBuildCategory?)null;

            // 2. Head
            var headPart = PickOrOverride(PortraitLayerCategory.Head, overrideData != null ? overrideData.headPartId : null,
                origin, characterId, bodyBuild, null, selectedIds, collectedTags, rng, allowEmpty: false);
            if (headPart != null)
            {
                recipe.headPartId = headPart.partId;
                RegisterPartContext(headPart, selectedIds, collectedTags);
            }
            HeadShapeCategory? headShape = headPart != null ? headPart.providedHeadShape : (HeadShapeCategory?)null;

            // 3. Eyes
            var eyesPart = PickOrOverride(PortraitLayerCategory.Eyes, overrideData != null ? overrideData.eyesPartId : null,
                origin, characterId, bodyBuild, headShape, selectedIds, collectedTags, rng, allowEmpty: false);
            if (eyesPart != null)
            {
                recipe.eyesPartId = eyesPart.partId;
                RegisterPartContext(eyesPart, selectedIds, collectedTags);
            }

            // 4. Hair
            var hairPart = PickOrOverride(PortraitLayerCategory.Hair, overrideData != null ? overrideData.hairPartId : null,
                origin, characterId, bodyBuild, headShape, selectedIds, collectedTags, rng, allowEmpty: true);
            if (hairPart != null)
            {
                recipe.hairPartId = hairPart.partId;
                RegisterPartContext(hairPart, selectedIds, collectedTags);
            }

            // 5. BiologicalFeatures (Human typically has none; alien origins pick origin-specific features)
            var bioPart = PickOrOverride(PortraitLayerCategory.BiologicalFeatures, overrideData != null ? overrideData.biologicalPartId : null,
                origin, characterId, bodyBuild, headShape, selectedIds, collectedTags, rng, allowEmpty: origin == CharacterOrigin.Human);
            if (bioPart != null)
            {
                recipe.biologicalPartId = bioPart.partId;
                RegisterPartContext(bioPart, selectedIds, collectedTags);
            }

            // 6. Clothing
            var clothPart = PickOrOverride(PortraitLayerCategory.Clothing, overrideData != null ? overrideData.clothingPartId : null,
                origin, characterId, bodyBuild, headShape, selectedIds, collectedTags, rng, allowEmpty: false);
            if (clothPart != null)
            {
                recipe.clothingPartId = clothPart.partId;
                RegisterPartContext(clothPart, selectedIds, collectedTags);
            }

            // 7. Accessories (prioritize CharacterSpecific if available for important personal NPCs)
            var accPart = PickOrOverride(PortraitLayerCategory.Accessories, overrideData != null ? overrideData.accessoryPartId : null,
                origin, characterId, bodyBuild, headShape, selectedIds, collectedTags, rng, allowEmpty: true, preferCharacterSpecific: true);
            if (accPart != null)
            {
                recipe.accessoryPartId = accPart.partId;
                RegisterPartContext(accPart, selectedIds, collectedTags);
            }

            return recipe;
        }

        public List<AssembledPortraitLayer> GetOrderedLayers(ModularCharacterRecipe recipe)
        {
            var layers = new List<AssembledPortraitLayer>();
            if (recipe == null) return layers;

            var categories = new[]
            {
                PortraitLayerCategory.Body,
                PortraitLayerCategory.Head,
                PortraitLayerCategory.Eyes,
                PortraitLayerCategory.Hair,
                PortraitLayerCategory.BiologicalFeatures,
                PortraitLayerCategory.Clothing,
                PortraitLayerCategory.Accessories
            };

            for (int i = 0; i < categories.Length; i++)
            {
                var cat = categories[i];
                string partId = recipe.GetPartId(cat);
                if (string.IsNullOrEmpty(partId)) continue;

                var part = library.GetPart(partId);
                if (part == null) continue;

                layers.Add(new AssembledPortraitLayer
                {
                    category = cat,
                    part = part,
                    tint = GetTintForCategory(recipe, cat),
                    renderOrder = part.EffectiveRenderOrder
                });
            }

            layers.Sort((a, b) => a.renderOrder.CompareTo(b.renderOrder));
            return layers;
        }

        public bool ValidateRecipe(ModularCharacterRecipe recipe, out List<string> errors)
        {
            return ModularCompatibilityRules.IsAssemblyValid(recipe, library, out errors);
        }

        public Sprite AssemblePortrait(ModularCharacterRecipe recipe, int size = 128)
        {
            List<string> _;
            return AssemblePortrait(recipe, size, out _);
        }

        public Sprite AssemblePortrait(ModularCharacterRecipe recipe, int size, out List<string> validationErrors)
        {
            ValidateRecipe(recipe, out validationErrors);

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            var buffer = new Color[size * size];
            Color bgTop = GetBackgroundTint(recipe != null ? recipe.origin : CharacterOrigin.Shared, 0.14f);
            Color bgBottom = new Color(0.05f, 0.07f, 0.11f, 1f);

            for (int y = 0; y < size; y++)
            {
                float t = (float)y / size;
                Color bg = Color.Lerp(bgBottom, bgTop, t);
                for (int x = 0; x < size; x++)
                {
                    buffer[y * size + x] = bg;
                }
            }

            var ordered = GetOrderedLayers(recipe);
            for (int i = 0; i < ordered.Count; i++)
            {
                PlaceholderLayerRenderer.DrawLayer(buffer, size, ordered[i].part, ordered[i].tint, recipe.origin);
            }

            tex.SetPixels(buffer);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private ModularPartDefinition PickOrOverride(
            PortraitLayerCategory category,
            string overridePartId,
            CharacterOrigin origin,
            string characterId,
            BodyBuildCategory? bodyBuild,
            HeadShapeCategory? headShape,
            ICollection<string> selectedIds,
            ICollection<string> collectedTags,
            System.Random rng,
            bool allowEmpty,
            bool preferCharacterSpecific = false)
        {
            if (!string.IsNullOrEmpty(overridePartId))
            {
                var explicitPart = library.GetPart(overridePartId);
                string _;
                if (explicitPart != null && explicitPart.category == category &&
                    ModularCompatibilityRules.IsPartCompatibleWithContext(
                        explicitPart, origin, characterId, bodyBuild, headShape, selectedIds, collectedTags, out _))
                {
                    return explicitPart;
                }
            }

            var candidates = library.GetCompatibleParts(category, origin, characterId, bodyBuild, headShape, selectedIds, collectedTags);
            if (candidates.Count == 0)
            {
                return allowEmpty ? null : null;
            }

            if (preferCharacterSpecific)
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (candidates[i].scope == AssetScope.CharacterSpecific)
                        return candidates[i];
                }
            }

            return candidates[rng.Next(candidates.Count)];
        }

        private static void RegisterPartContext(ModularPartDefinition part, HashSet<string> selectedIds, HashSet<string> collectedTags)
        {
            selectedIds.Add(part.partId);
            if (part.partTags != null)
            {
                for (int i = 0; i < part.partTags.Count; i++)
                    collectedTags.Add(part.partTags[i]);
            }
        }

        private static void ApplyOriginPalette(ModularCharacterRecipe recipe, CharacterOrigin origin, System.Random rng, ModularAppearanceData ov)
        {
            float shift = (float)(rng.NextDouble() * 0.14 - 0.07);
            switch (origin)
            {
                case CharacterOrigin.Aquaris:
                    recipe.skinTint = ShiftColor(new Color(0.28f, 0.66f, 0.90f), shift);
                    recipe.hairTint = ShiftColor(new Color(0.14f, 0.34f, 0.58f), shift);
                    recipe.eyeTint = new Color(0.45f, 0.92f, 1f);
                    recipe.clothingTint = ShiftColor(new Color(0.18f, 0.32f, 0.48f), shift);
                    break;
                case CharacterOrigin.Pyros:
                    recipe.skinTint = ShiftColor(new Color(0.86f, 0.34f, 0.32f), shift);
                    recipe.hairTint = ShiftColor(new Color(0.22f, 0.12f, 0.15f), shift);
                    recipe.eyeTint = new Color(1f, 0.72f, 0.25f);
                    recipe.clothingTint = ShiftColor(new Color(0.32f, 0.18f, 0.22f), shift);
                    break;
                case CharacterOrigin.Verdant:
                    recipe.skinTint = ShiftColor(new Color(0.32f, 0.78f, 0.52f), shift);
                    recipe.hairTint = ShiftColor(new Color(0.18f, 0.45f, 0.28f), shift);
                    recipe.eyeTint = new Color(0.88f, 0.95f, 0.42f);
                    recipe.clothingTint = ShiftColor(new Color(0.20f, 0.36f, 0.26f), shift);
                    break;
                default:
                    recipe.skinTint = ShiftColor(new Color(0.84f, 0.68f, 0.58f), shift);
                    recipe.hairTint = ShiftColor(new Color(0.18f, 0.16f, 0.18f), shift);
                    recipe.eyeTint = new Color(0.35f, 0.65f, 0.90f);
                    recipe.clothingTint = new Color(0.24f, 0.28f, 0.36f);
                    break;
            }

            if (ov != null)
            {
                Color parsed;
                if (!string.IsNullOrEmpty(ov.skinTintHex) && ColorUtility.TryParseHtmlString(ov.skinTintHex, out parsed)) recipe.skinTint = parsed;
                if (!string.IsNullOrEmpty(ov.hairTintHex) && ColorUtility.TryParseHtmlString(ov.hairTintHex, out parsed)) recipe.hairTint = parsed;
                if (!string.IsNullOrEmpty(ov.eyeTintHex) && ColorUtility.TryParseHtmlString(ov.eyeTintHex, out parsed)) recipe.eyeTint = parsed;
                if (!string.IsNullOrEmpty(ov.clothingTintHex) && ColorUtility.TryParseHtmlString(ov.clothingTintHex, out parsed)) recipe.clothingTint = parsed;
            }
        }

        private static Color GetTintForCategory(ModularCharacterRecipe recipe, PortraitLayerCategory cat)
        {
            switch (cat)
            {
                case PortraitLayerCategory.Body:
                case PortraitLayerCategory.Head:
                    return recipe.skinTint;
                case PortraitLayerCategory.Eyes:
                    return recipe.eyeTint;
                case PortraitLayerCategory.Hair:
                    return recipe.hairTint;
                case PortraitLayerCategory.BiologicalFeatures:
                    return Color.Lerp(recipe.skinTint, recipe.eyeTint, 0.35f);
                case PortraitLayerCategory.Clothing:
                    return recipe.clothingTint;
                case PortraitLayerCategory.Accessories:
                    return Color.Lerp(recipe.clothingTint, Color.white, 0.35f);
                default:
                    return Color.white;
            }
        }

        private static Color GetBackgroundTint(CharacterOrigin origin, float strength)
        {
            switch (origin)
            {
                case CharacterOrigin.Aquaris: return new Color(0.08f, 0.28f, 0.45f, 1f) * (1f + strength);
                case CharacterOrigin.Pyros: return new Color(0.42f, 0.12f, 0.16f, 1f) * (1f + strength);
                case CharacterOrigin.Verdant: return new Color(0.10f, 0.36f, 0.22f, 1f) * (1f + strength);
                default: return new Color(0.18f, 0.22f, 0.30f, 1f);
            }
        }

        private static Color ShiftColor(Color c, float delta)
        {
            return new Color(
                Mathf.Clamp01(c.r + delta),
                Mathf.Clamp01(c.g + delta),
                Mathf.Clamp01(c.b + delta),
                1f);
        }
    }
}
