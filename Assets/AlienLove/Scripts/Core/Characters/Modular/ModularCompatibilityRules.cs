using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public static class ModularCompatibilityRules
    {
        public static bool IsPartCompatibleWithOrigin(ModularPartDefinition part, CharacterOrigin origin, string characterId = null)
        {
            if (part == null) return false;

            if (part.scope == AssetScope.CharacterSpecific)
            {
                if (string.IsNullOrEmpty(characterId) || part.allowedCharacterIds == null)
                    return false;
                if (!part.allowedCharacterIds.Contains(characterId))
                    return false;
                return part.allowedOrigins == null || part.allowedOrigins.Count == 0 || part.allowedOrigins.Contains(origin);
            }

            if (part.scope == AssetScope.OriginSpecific)
            {
                return part.allowedOrigins != null && part.allowedOrigins.Contains(origin);
            }

            if (part.allowedOrigins != null && part.allowedOrigins.Count > 0)
            {
                return part.allowedOrigins.Contains(origin) || part.allowedOrigins.Contains(CharacterOrigin.Shared);
            }

            return true;
        }

        public static bool IsPartCompatibleWithContext(
            ModularPartDefinition part,
            CharacterOrigin origin,
            string characterId,
            BodyBuildCategory? bodyBuild,
            HeadShapeCategory? headShape,
            ICollection<string> selectedPartIds,
            ICollection<string> collectedTags,
            out string reason)
        {
            reason = null;

            if (part == null)
            {
                reason = "Part null.";
                return false;
            }

            if (!IsPartCompatibleWithOrigin(part, origin, characterId))
            {
                reason = string.Format("Part '{0}' ({1}) tidak kompatibel dengan origin {2}.", part.partId, part.scope, origin);
                return false;
            }

            if (bodyBuild.HasValue && part.requiredBodyBuilds != null && part.requiredBodyBuilds.Count > 0)
            {
                if (!part.requiredBodyBuilds.Contains(bodyBuild.Value))
                {
                    reason = string.Format("Part '{0}' membutuhkan BodyBuild [{1}], tetapi body saat ini {2}.",
                        part.partId, string.Join(", ", part.requiredBodyBuilds), bodyBuild.Value);
                    return false;
                }
            }

            if (headShape.HasValue && part.requiredHeadShapes != null && part.requiredHeadShapes.Count > 0)
            {
                if (!part.requiredHeadShapes.Contains(headShape.Value))
                {
                    reason = string.Format("Part '{0}' membutuhkan HeadShape [{1}], tetapi head saat ini {2}.",
                        part.partId, string.Join(", ", part.requiredHeadShapes), headShape.Value);
                    return false;
                }
            }

            if (selectedPartIds != null && part.incompatiblePartIds != null)
            {
                for (int i = 0; i < part.incompatiblePartIds.Count; i++)
                {
                    string conflictId = part.incompatiblePartIds[i];
                    if (selectedPartIds.Contains(conflictId))
                    {
                        reason = string.Format("Part '{0}' konflik dengan part '{1}'.", part.partId, conflictId);
                        return false;
                    }
                }
            }

            if (part.requiredPartTags != null && part.requiredPartTags.Count > 0)
            {
                if (collectedTags == null)
                {
                    reason = string.Format("Part '{0}' membutuhkan tag anatomi [{1}].", part.partId, string.Join(", ", part.requiredPartTags));
                    return false;
                }

                for (int i = 0; i < part.requiredPartTags.Count; i++)
                {
                    if (!collectedTags.Contains(part.requiredPartTags[i]))
                    {
                        reason = string.Format("Part '{0}' membutuhkan tag anatomi '{1}'.", part.partId, part.requiredPartTags[i]);
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool IsAssemblyValid(ModularCharacterRecipe recipe, ModularPartLibrary library, out List<string> errors)
        {
            errors = new List<string>();
            if (recipe == null)
            {
                errors.Add("Recipe null.");
                return false;
            }
            if (library == null)
            {
                errors.Add("ModularPartLibrary null.");
                return false;
            }

            var bodyPart = library.GetPart(recipe.bodyPartId);
            var headPart = library.GetPart(recipe.headPartId);

            if (bodyPart == null) errors.Add("Body part wajib diisi dan ditemukan di library.");
            if (headPart == null) errors.Add("Head part wajib diisi dan ditemukan di library.");
            if (library.GetPart(recipe.eyesPartId) == null) errors.Add("Eyes part wajib diisi dan ditemukan di library.");
            if (library.GetPart(recipe.clothingPartId) == null) errors.Add("Clothing part wajib diisi dan ditemukan di library.");

            BodyBuildCategory? bodyBuild = bodyPart != null ? bodyPart.providedBodyBuild : (BodyBuildCategory?)null;
            HeadShapeCategory? headShape = headPart != null ? headPart.providedHeadShape : (HeadShapeCategory?)null;

            var selectedIds = new HashSet<string>();
            var collectedTags = new HashSet<string>();
            var orderedCategories = new[]
            {
                PortraitLayerCategory.Body,
                PortraitLayerCategory.Head,
                PortraitLayerCategory.Eyes,
                PortraitLayerCategory.Hair,
                PortraitLayerCategory.BiologicalFeatures,
                PortraitLayerCategory.Clothing,
                PortraitLayerCategory.Accessories
            };

            for (int i = 0; i < orderedCategories.Length; i++)
            {
                string id = recipe.GetPartId(orderedCategories[i]);
                if (string.IsNullOrEmpty(id)) continue;
                var p = library.GetPart(id);
                if (p == null)
                {
                    errors.Add(string.Format("Layer {0}: partId '{1}' tidak ditemukan di library.", orderedCategories[i], id));
                    continue;
                }
                if (p.category != orderedCategories[i])
                {
                    errors.Add(string.Format("Layer {0}: part '{1}' berkategori {2}.", orderedCategories[i], id, p.category));
                }
                selectedIds.Add(id);
                if (p.partTags != null)
                {
                    for (int t = 0; t < p.partTags.Count; t++) collectedTags.Add(p.partTags[t]);
                }
            }

            for (int i = 0; i < orderedCategories.Length; i++)
            {
                string id = recipe.GetPartId(orderedCategories[i]);
                if (string.IsNullOrEmpty(id)) continue;
                var part = library.GetPart(id);
                if (part == null) continue;

                string reason;
                if (!IsPartCompatibleWithContext(part, recipe.origin, recipe.characterId, bodyBuild, headShape, selectedIds, collectedTags, out reason))
                {
                    errors.Add(reason);
                }
            }

            return errors.Count == 0;
        }
    }
}
