using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    [CreateAssetMenu(fileName = "ModularPartLibrary", menuName = "AlienLove/Modular Part Library")]
    public class ModularPartLibraryAsset : ScriptableObject
    {
        public List<ModularPartDefinition> parts = new List<ModularPartDefinition>();

        public ModularPartLibrary BuildRuntimeLibrary()
        {
            var lib = new ModularPartLibrary();
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i] != null && !string.IsNullOrEmpty(parts[i].partId))
                {
                    lib.RegisterPart(parts[i]);
                }
            }
            return lib;
        }
    }

    public class ModularPartLibrary
    {
        private readonly Dictionary<string, ModularPartDefinition> partsById = new Dictionary<string, ModularPartDefinition>();
        private readonly Dictionary<PortraitLayerCategory, List<ModularPartDefinition>> partsByCategory =
            new Dictionary<PortraitLayerCategory, List<ModularPartDefinition>>();

        public int Count { get { return partsById.Count; } }

        public void RegisterPart(ModularPartDefinition part)
        {
            if (part == null || string.IsNullOrEmpty(part.partId)) return;
            partsById[part.partId] = part;

            List<ModularPartDefinition> list;
            if (!partsByCategory.TryGetValue(part.category, out list))
            {
                list = new List<ModularPartDefinition>();
                partsByCategory[part.category] = list;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].partId == part.partId)
                {
                    list[i] = part;
                    return;
                }
            }
            list.Add(part);
        }

        public ModularPartDefinition GetPart(string partId)
        {
            if (string.IsNullOrEmpty(partId)) return null;
            ModularPartDefinition part;
            return partsById.TryGetValue(partId, out part) ? part : null;
        }

        public List<ModularPartDefinition> GetCompatibleParts(
            PortraitLayerCategory category,
            CharacterOrigin origin,
            string characterId = null,
            BodyBuildCategory? bodyBuild = null,
            HeadShapeCategory? headShape = null,
            ICollection<string> selectedPartIds = null,
            ICollection<string> collectedTags = null)
        {
            var result = new List<ModularPartDefinition>();
            List<ModularPartDefinition> list;
            if (!partsByCategory.TryGetValue(category, out list)) return result;

            for (int i = 0; i < list.Count; i++)
            {
                string _;
                if (ModularCompatibilityRules.IsPartCompatibleWithContext(
                    list[i], origin, characterId, bodyBuild, headShape, selectedPartIds, collectedTags, out _))
                {
                    result.Add(list[i]);
                }
            }
            return result;
        }

        public static ModularPartLibrary CreateDefaultPlaceholderLibrary()
        {
            var lib = new ModularPartLibrary();

            // 1. BODY (Shared builds + origin anatomical baselines)
            lib.RegisterPart(Part("BODY_SHARED_SLIM", "Tubuh Ramping", PortraitLayerCategory.Body, AssetScope.Shared,
                bodyBuild: BodyBuildCategory.Slim, variant: 0, tag: "slim"));
            lib.RegisterPart(Part("BODY_SHARED_AVG", "Tubuh Standar", PortraitLayerCategory.Body, AssetScope.Shared,
                bodyBuild: BodyBuildCategory.Average, variant: 1, tag: "average"));
            lib.RegisterPart(Part("BODY_SHARED_ATHLETIC", "Tubuh Atletis", PortraitLayerCategory.Body, AssetScope.Shared,
                bodyBuild: BodyBuildCategory.Athletic, variant: 2, tag: "athletic"));
            lib.RegisterPart(Part("BODY_PYROS_BROAD", "Tubuh Kekar Pyros", PortraitLayerCategory.Body, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros }, bodyBuild: BodyBuildCategory.Broad, variant: 3, tag: "broad"));

            // 2. HEAD (Shared + Origin-specific skull/jaw structures)
            lib.RegisterPart(Part("HEAD_SHARED_OVAL", "Kepala Oval", PortraitLayerCategory.Head, AssetScope.Shared,
                headShape: HeadShapeCategory.Oval, variant: 0, tag: "oval"));
            lib.RegisterPart(Part("HEAD_SHARED_ROUND", "Kepala Bulat", PortraitLayerCategory.Head, AssetScope.Shared,
                headShape: HeadShapeCategory.Round, variant: 1, tag: "round"));
            lib.RegisterPart(Part("HEAD_PYROS_ANGULAR", "Kepala Tegas Pyros", PortraitLayerCategory.Head, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros, CharacterOrigin.Human }, headShape: HeadShapeCategory.Angular, variant: 2, tag: "angular"));
            lib.RegisterPart(Part("HEAD_AQUARIS_ELONGATED", "Kepala Ramping Aquaris", PortraitLayerCategory.Head, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Aquaris, CharacterOrigin.Verdant }, headShape: HeadShapeCategory.Elongated, variant: 3, tag: "elongated"));

            // 3. EYES (Shared + Origin-specific eye configurations)
            lib.RegisterPart(Part("EYES_SHARED_CALM", "Mata Tenang", PortraitLayerCategory.Eyes, AssetScope.Shared, variant: 0, tag: "calm"));
            lib.RegisterPart(Part("EYES_SHARED_SHARP", "Mata Tajam", PortraitLayerCategory.Eyes, AssetScope.Shared, variant: 1, tag: "sharp"));
            lib.RegisterPart(Part("EYES_AQUARIS_LUMINOUS", "Mata Bioluminesen Aquaris", PortraitLayerCategory.Eyes, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, variant: 2, tag: "luminous"));
            lib.RegisterPart(Part("EYES_PYROS_QUAD", "Mata Ganda Pyros", PortraitLayerCategory.Eyes, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros }, variant: 3, tag: "quad_eyes"));
            lib.RegisterPart(Part("EYES_VERDANT_WIDE", "Mata Lebar Verdant", PortraitLayerCategory.Eyes, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Verdant }, variant: 4, tag: "wide"));

            // 4. HAIR (Some hairstyles require specific head shapes per Sub-GDD 11.3)
            lib.RegisterPart(Part("HAIR_SHARED_SHORT", "Rambut Pendek Rapi", PortraitLayerCategory.Hair, AssetScope.Shared, variant: 0, tag: "short"));
            lib.RegisterPart(Part("HAIR_SHARED_BOB", "Rambut Bob", PortraitLayerCategory.Hair, AssetScope.Shared,
                reqHeads: new[] { HeadShapeCategory.Oval, HeadShapeCategory.Round }, variant: 1, tag: "bob"));
            lib.RegisterPart(Part("HAIR_SHARED_LONG", "Rambut Panjang Mengalir", PortraitLayerCategory.Hair, AssetScope.Shared, variant: 2, tag: "long"));
            lib.RegisterPart(Part("HAIR_SHARED_SPIKY", "Rambut Berduri", PortraitLayerCategory.Hair, AssetScope.Shared,
                reqHeads: new[] { HeadShapeCategory.Angular, HeadShapeCategory.Oval, HeadShapeCategory.Elongated }, variant: 3, tag: "spiky"));
            lib.RegisterPart(Part("HAIR_AQUARIS_WAVE", "Rambut Gelombang Aquaris", PortraitLayerCategory.Hair, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, reqHeads: new[] { HeadShapeCategory.Elongated, HeadShapeCategory.Oval }, variant: 4, tag: "wave"));

            // 5. BIOLOGICAL FEATURES (Origin-specific evolutionary traits per Sub-GDD 2.2 & 11.3)
            lib.RegisterPart(Part("BIO_AQUARIS_FINS", "Sirip Telinga & Insang Aquaris", PortraitLayerCategory.BiologicalFeatures, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, partTags: new[] { "has_fins" }, renderOrder: 42, variant: 0, tag: "fins"));
            lib.RegisterPart(Part("BIO_AQUARIS_ANTENNA", "Antena Sensor Air Aquaris", PortraitLayerCategory.BiologicalFeatures, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, partTags: new[] { "has_antennae" }, renderOrder: 44, variant: 1, tag: "antennae"));
            lib.RegisterPart(Part("BIO_PYROS_HORNS", "Tanduk Kristal Pyros", PortraitLayerCategory.BiologicalFeatures, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros }, partTags: new[] { "has_horns" }, renderOrder: 45, variant: 2, tag: "horns"));
            lib.RegisterPart(Part("BIO_PYROS_CREST", "Jambul Sisik Pyros", PortraitLayerCategory.BiologicalFeatures, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros }, partTags: new[] { "has_crest" }, renderOrder: 43, variant: 3, tag: "crest"));
            lib.RegisterPart(Part("BIO_VERDANT_TENDRILS", "Sulur Daun Verdant", PortraitLayerCategory.BiologicalFeatures, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Verdant }, partTags: new[] { "has_tendrils" }, renderOrder: 44, variant: 4, tag: "tendrils"));
            lib.RegisterPart(Part("BIO_VERDANT_CROWN", "Mahkota Spora Verdant", PortraitLayerCategory.BiologicalFeatures, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Verdant }, partTags: new[] { "has_spores" }, renderOrder: 46, variant: 5, tag: "spores"));

            // 6. CLOTHING (Some designs require specific body proportions per Sub-GDD 11.3)
            lib.RegisterPart(Part("CLOTH_SHARED_CASUAL", "Jaket Kasual 5351", PortraitLayerCategory.Clothing, AssetScope.Shared, variant: 0, tag: "casual"));
            lib.RegisterPart(Part("CLOTH_SHARED_COAT", "Mantel Kerah Tinggi", PortraitLayerCategory.Clothing, AssetScope.Shared,
                reqBodies: new[] { BodyBuildCategory.Slim, BodyBuildCategory.Average, BodyBuildCategory.Athletic }, variant: 1, tag: "coat"));
            lib.RegisterPart(Part("CLOTH_SHARED_VEST", "Rompi Utilitas", PortraitLayerCategory.Clothing, AssetScope.Shared,
                reqBodies: new[] { BodyBuildCategory.Average, BodyBuildCategory.Athletic, BodyBuildCategory.Broad }, variant: 2, tag: "vest"));
            lib.RegisterPart(Part("CLOTH_AQUARIS_TUNIC", "Tunik Aliran Aquaris", PortraitLayerCategory.Clothing, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, variant: 3, tag: "tunic"));
            lib.RegisterPart(Part("CLOTH_PYROS_HARNESS", "Jaket Pelabuhan Pyros", PortraitLayerCategory.Clothing, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros }, variant: 4, tag: "harness"));
            lib.RegisterPart(Part("CLOTH_VERDANT_ROBE", "Jubah Botani Verdant", PortraitLayerCategory.Clothing, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Verdant }, variant: 5, tag: "robe"));

            // 7. ACCESSORIES (Shared + Origin/Anatomical-compatible + Character-specific)
            lib.RegisterPart(Part("ACC_SHARED_NONE", "Tanpa Aksesori", PortraitLayerCategory.Accessories, AssetScope.Shared, variant: 0, tag: "none"));
            lib.RegisterPart(Part("ACC_SHARED_VISOR", "Visor Holo", PortraitLayerCategory.Accessories, AssetScope.Shared,
                incompatible: new[] { "EYES_PYROS_QUAD" }, variant: 1, tag: "visor"));
            lib.RegisterPart(Part("ACC_SHARED_SCARF", "Syal Stasiun", PortraitLayerCategory.Accessories, AssetScope.Shared, variant: 2, tag: "scarf"));
            lib.RegisterPart(Part("ACC_PYROS_HORNRING", "Cincin Tanduk Pyros", PortraitLayerCategory.Accessories, AssetScope.OriginSpecific,
                origins: new[] { CharacterOrigin.Pyros }, reqTags: new[] { "has_horns" }, variant: 3, tag: "horn_ring"));

            // Character-Specific bespoke accessories for the 5 Important Personal Characters (Sub-GDD 10.2 & 11.3)
            lib.RegisterPart(Part("ACC_NPC_LYRA_APRON", "Celemek Barista Lyra", PortraitLayerCategory.Accessories, AssetScope.CharacterSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, charIds: new[] { "NPC_LYRA" }, variant: 4, tag: "apron"));
            lib.RegisterPart(Part("ACC_NPC_SERA_PRESS", "Lensa Jurnalis Sera", PortraitLayerCategory.Accessories, AssetScope.CharacterSpecific,
                origins: new[] { CharacterOrigin.Verdant }, charIds: new[] { "NPC_SERA" }, variant: 5, tag: "press_lens"));
            lib.RegisterPart(Part("ACC_NPC_BRAM_GOGGLES", "Kacamata Mekanik Bram", PortraitLayerCategory.Accessories, AssetScope.CharacterSpecific,
                origins: new[] { CharacterOrigin.Pyros }, charIds: new[] { "NPC_BRAM" }, variant: 6, tag: "goggles"));
            lib.RegisterPart(Part("ACC_NPC_NORA_MONOCLE", "Monokel Arsiparis Nora", PortraitLayerCategory.Accessories, AssetScope.CharacterSpecific,
                origins: new[] { CharacterOrigin.Aquaris }, charIds: new[] { "NPC_NORA" }, variant: 7, tag: "monocle"));
            lib.RegisterPart(Part("ACC_NPC_KAELEN_HEADPHONES", "Headphone Lo-Fi Kaelen", PortraitLayerCategory.Accessories, AssetScope.CharacterSpecific,
                origins: new[] { CharacterOrigin.Pyros }, charIds: new[] { "NPC_KAELEN" }, variant: 8, tag: "headphones"));

            return lib;
        }

        private static ModularPartDefinition Part(
            string id,
            string name,
            PortraitLayerCategory category,
            AssetScope scope,
            CharacterOrigin[] origins = null,
            string[] charIds = null,
            BodyBuildCategory bodyBuild = BodyBuildCategory.Average,
            HeadShapeCategory headShape = HeadShapeCategory.Oval,
            BodyBuildCategory[] reqBodies = null,
            HeadShapeCategory[] reqHeads = null,
            string[] incompatible = null,
            string[] partTags = null,
            string[] reqTags = null,
            int renderOrder = 0,
            int variant = 0,
            string tag = null)
        {
            var p = new ModularPartDefinition
            {
                partId = id,
                displayName = name,
                category = category,
                scope = scope,
                providedBodyBuild = bodyBuild,
                providedHeadShape = headShape,
                renderOrder = renderOrder,
                placeholderVariant = variant,
                placeholderShapeTag = tag
            };
            if (origins != null) p.allowedOrigins.AddRange(origins);
            if (charIds != null) p.allowedCharacterIds.AddRange(charIds);
            if (reqBodies != null) p.requiredBodyBuilds.AddRange(reqBodies);
            if (reqHeads != null) p.requiredHeadShapes.AddRange(reqHeads);
            if (incompatible != null) p.incompatiblePartIds.AddRange(incompatible);
            if (partTags != null) p.partTags.AddRange(partTags);
            if (reqTags != null) p.requiredPartTags.AddRange(reqTags);
            return p;
        }
    }
}
