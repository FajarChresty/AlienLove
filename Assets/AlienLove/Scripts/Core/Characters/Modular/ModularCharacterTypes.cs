using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public enum CharacterOrigin
    {
        Shared = 0,
        Aquaris = 1,
        Pyros = 2,
        Verdant = 3,
        Human = 4
    }

    public enum PortraitLayerCategory
    {
        Body = 0,
        Head = 1,
        Eyes = 2,
        Hair = 3,
        BiologicalFeatures = 4,
        Clothing = 5,
        Accessories = 6
    }

    public enum AssetScope
    {
        Shared = 0,
        OriginSpecific = 1,
        CharacterSpecific = 2
    }

    public enum BodyBuildCategory
    {
        Slim = 0,
        Average = 1,
        Athletic = 2,
        Broad = 3
    }

    public enum HeadShapeCategory
    {
        Oval = 0,
        Angular = 1,
        Round = 2,
        Elongated = 3
    }

    [Serializable]
    public class ModularAppearanceData
    {
        public string bodyPartId;
        public string headPartId;
        public string eyesPartId;
        public string hairPartId;
        public string biologicalPartId;
        public string clothingPartId;
        public string accessoryPartId;

        public string skinTintHex;
        public string hairTintHex;
        public string eyeTintHex;
        public string clothingTintHex;
    }

    [Serializable]
    public class ModularPartDefinition
    {
        public string partId;
        public string displayName;
        public PortraitLayerCategory category;
        public AssetScope scope = AssetScope.Shared;

        public List<CharacterOrigin> allowedOrigins = new List<CharacterOrigin>();
        public List<string> allowedCharacterIds = new List<string>();

        public BodyBuildCategory providedBodyBuild = BodyBuildCategory.Average;
        public HeadShapeCategory providedHeadShape = HeadShapeCategory.Oval;

        public List<BodyBuildCategory> requiredBodyBuilds = new List<BodyBuildCategory>();
        public List<HeadShapeCategory> requiredHeadShapes = new List<HeadShapeCategory>();
        public List<string> incompatiblePartIds = new List<string>();
        public List<string> partTags = new List<string>();
        public List<string> requiredPartTags = new List<string>();

        public int renderOrder;
        public Sprite sprite;
        public int placeholderVariant;
        public string placeholderShapeTag;

        public int EffectiveRenderOrder
        {
            get { return renderOrder != 0 ? renderOrder : ((int)category + 1) * 10; }
        }
    }

    [Serializable]
    public class ModularCharacterRecipe
    {
        public string characterId;
        public CharacterOrigin origin;

        public string bodyPartId;
        public string headPartId;
        public string eyesPartId;
        public string hairPartId;
        public string biologicalPartId;
        public string clothingPartId;
        public string accessoryPartId;

        public Color skinTint = Color.white;
        public Color hairTint = Color.white;
        public Color eyeTint = Color.white;
        public Color clothingTint = Color.white;

        public string GetPartId(PortraitLayerCategory category)
        {
            switch (category)
            {
                case PortraitLayerCategory.Body: return bodyPartId;
                case PortraitLayerCategory.Head: return headPartId;
                case PortraitLayerCategory.Eyes: return eyesPartId;
                case PortraitLayerCategory.Hair: return hairPartId;
                case PortraitLayerCategory.BiologicalFeatures: return biologicalPartId;
                case PortraitLayerCategory.Clothing: return clothingPartId;
                case PortraitLayerCategory.Accessories: return accessoryPartId;
                default: return null;
            }
        }

        public void SetPartId(PortraitLayerCategory category, string partId)
        {
            switch (category)
            {
                case PortraitLayerCategory.Body: bodyPartId = partId; break;
                case PortraitLayerCategory.Head: headPartId = partId; break;
                case PortraitLayerCategory.Eyes: eyesPartId = partId; break;
                case PortraitLayerCategory.Hair: hairPartId = partId; break;
                case PortraitLayerCategory.BiologicalFeatures: biologicalPartId = partId; break;
                case PortraitLayerCategory.Clothing: clothingPartId = partId; break;
                case PortraitLayerCategory.Accessories: accessoryPartId = partId; break;
            }
        }
    }

    public static class CharacterOriginUtility
    {
        public static CharacterOrigin ParseOrigin(string originId, string fallbackCharacterId = null)
        {
            if (!string.IsNullOrEmpty(originId))
            {
                string lower = originId.ToLowerInvariant();
                if (lower.Contains("aquaris") || lower.Contains("biru") || lower.Contains("blue"))
                    return CharacterOrigin.Aquaris;
                if (lower.Contains("pyros") || lower.Contains("merah") || lower.Contains("red"))
                    return CharacterOrigin.Pyros;
                if (lower.Contains("verdant") || lower.Contains("hijau") || lower.Contains("green"))
                    return CharacterOrigin.Verdant;
                if (lower.Contains("human") || lower.Contains("manusia"))
                    return CharacterOrigin.Human;
            }

            if (!string.IsNullOrEmpty(fallbackCharacterId))
            {
                int hash = Math.Abs(fallbackCharacterId.GetHashCode()) % 3;
                if (hash == 0) return CharacterOrigin.Aquaris;
                if (hash == 1) return CharacterOrigin.Pyros;
                return CharacterOrigin.Verdant;
            }

            return CharacterOrigin.Aquaris;
        }

        public static string ToDisplayLabel(CharacterOrigin origin)
        {
            switch (origin)
            {
                case CharacterOrigin.Aquaris: return "Ras Biru (Aquaris)";
                case CharacterOrigin.Pyros: return "Ras Merah (Pyros)";
                case CharacterOrigin.Verdant: return "Ras Hijau (Verdant)";
                case CharacterOrigin.Human: return "Manusia (Human)";
                default: return "Shared";
            }
        }
    }
}
