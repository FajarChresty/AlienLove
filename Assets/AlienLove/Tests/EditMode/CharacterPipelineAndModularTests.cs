using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AlienLove.Matchmaking;
using AlienLove.UI;

namespace AlienLove.Matchmaking.Tests
{
    public class CharacterPipelineAndModularTests
    {
        [TearDown]
        public void TearDown()
        {
            PersonalCharacterCatalog.ResetToDefaults();
        }

        [Test]
        public void CharacterDataLoader_LoadsDefaultJsonDataset_Successfully()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var interview = new InterviewContent();
            var scheduler = new ProgressionScheduler();

            CharacterLoadReport report;
            bool ok = CharacterDataLoader.LoadDefaultDataset(repo, db, interview, scheduler, out report);

            Assert.IsTrue(ok, "LoadDefaultDataset harus berhasil: " + string.Join("; ", report.errors));
            Assert.AreEqual(12, report.clientsLoaded);
            Assert.AreEqual(30, report.candidatesLoaded);
            Assert.AreEqual(5, report.personalCharactersLoaded);
            Assert.GreaterOrEqual(report.interviewsLoaded, 36);
            Assert.AreEqual(42, repo.Count);
            Assert.Greater(scheduler.UnlockedClients.Count, 0);
            Assert.Greater(db.GetAvailableCandidates().Count, 0);

            var lyra = PersonalCharacterCatalog.GetById("NPC_LYRA");
            Assert.IsNotNull(lyra);
            Assert.AreEqual("ACC_NPC_LYRA_APRON", lyra.appearance.accessoryPartId);
        }

        [Test]
        public void CharacterDataLoader_LoadsFromScriptableObjectCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<CharacterCatalogAsset>();
            var clientAsset = ScriptableObject.CreateInstance<CharacterAsset>();
            clientAsset.role = CharacterRole.Client;
            clientAsset.unlockDay = 1;
            clientAsset.record = new CharacterRecord
            {
                characterId = "SO_CLIENT_01",
                displayName = "Vela",
                originId = "Ras Biru (Aquaris)",
                actualTraits = new int[TraitCatalog.TraitCount],
                partnerPreferences = new int[TraitCatalog.TraitCount],
                dealBreakerId = "smokes"
            };
            clientAsset.interviews.Add(new InterviewEntry
            {
                topicId = "intro",
                question = "Halo?",
                answer = "Halo juga!"
            });

            var candAsset = ScriptableObject.CreateInstance<CharacterAsset>();
            candAsset.role = CharacterRole.Candidate;
            candAsset.unlockDay = 1;
            candAsset.record = new CharacterRecord
            {
                characterId = "SO_CAND_01",
                displayName = "Orin",
                originId = "Ras Hijau (Verdant)",
                actualTraits = new int[TraitCatalog.TraitCount],
                partnerPreferences = new int[TraitCatalog.TraitCount],
                dealBreakerId = "messy"
            };

            catalog.clients.Add(clientAsset);
            catalog.candidates.Add(candAsset);

            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var interview = new InterviewContent();
            var scheduler = new ProgressionScheduler();

            CharacterLoadReport report;
            bool ok = CharacterDataLoader.LoadFromCatalogAsset(catalog, repo, db, interview, scheduler, out report);

            Assert.IsTrue(ok, string.Join("; ", report.errors));
            Assert.AreEqual(1, report.clientsLoaded);
            Assert.AreEqual(1, report.candidatesLoaded);
            Assert.IsNotNull(repo.Get("SO_CLIENT_01"));
            Assert.IsTrue(db.IsRegistered("SO_CAND_01"));

            Object.DestroyImmediate(clientAsset);
            Object.DestroyImmediate(candAsset);
            Object.DestroyImmediate(catalog);
        }

        [Test]
        public void CharacterDataLoader_RejectsInvalidJsonTraits()
        {
            string badJson = "{\"clients\":[{\"characterId\":\"BAD_01\",\"displayName\":\"Bad\",\"actualTraits\":[1,2],\"partnerPreferences\":[0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}]}";
            var repo = new CharacterRepository();
            CharacterLoadReport report;

            bool ok = CharacterDataLoader.LoadFromJson(badJson, repo, null, null, null, out report);

            Assert.IsFalse(ok);
            Assert.IsTrue(report.HasErrors);
            Assert.AreEqual(0, repo.Count);
        }

        [Test]
        public void ModularCompatibilityRules_EnforcesOriginHeadBodyAndTagConstraints()
        {
            var lib = ModularPartLibrary.CreateDefaultPlaceholderLibrary();

            // 1. Origin-specific biological feature: Pyros horns cannot be used on Aquaris
            var invalidOriginRecipe = new ModularCharacterRecipe
            {
                characterId = "TEST_01",
                origin = CharacterOrigin.Aquaris,
                bodyPartId = "BODY_SHARED_AVG",
                headPartId = "HEAD_SHARED_OVAL",
                eyesPartId = "EYES_SHARED_CALM",
                hairPartId = "HAIR_SHARED_SHORT",
                biologicalPartId = "BIO_PYROS_HORNS",
                clothingPartId = "CLOTH_SHARED_CASUAL"
            };
            List<string> errors;
            Assert.IsFalse(ModularCompatibilityRules.IsAssemblyValid(invalidOriginRecipe, lib, out errors));

            // 2. Hair <-> HeadShape incompatibility: Bob hair requires Oval/Round, not Angular
            var invalidHairHead = new ModularCharacterRecipe
            {
                characterId = "TEST_02",
                origin = CharacterOrigin.Pyros,
                bodyPartId = "BODY_SHARED_AVG",
                headPartId = "HEAD_PYROS_ANGULAR",
                eyesPartId = "EYES_SHARED_CALM",
                hairPartId = "HAIR_SHARED_BOB",
                biologicalPartId = "BIO_PYROS_HORNS",
                clothingPartId = "CLOTH_SHARED_CASUAL"
            };
            Assert.IsFalse(ModularCompatibilityRules.IsAssemblyValid(invalidHairHead, lib, out errors));

            // 3. Clothing <-> BodyBuild incompatibility: Coat cannot fit Broad body
            var invalidClothBody = new ModularCharacterRecipe
            {
                characterId = "TEST_03",
                origin = CharacterOrigin.Pyros,
                bodyPartId = "BODY_PYROS_BROAD",
                headPartId = "HEAD_PYROS_ANGULAR",
                eyesPartId = "EYES_SHARED_CALM",
                hairPartId = "HAIR_SHARED_SHORT",
                biologicalPartId = "BIO_PYROS_HORNS",
                clothingPartId = "CLOTH_SHARED_COAT"
            };
            Assert.IsFalse(ModularCompatibilityRules.IsAssemblyValid(invalidClothBody, lib, out errors));

            // 4. CharacterSpecific accessory only allowed for NPC_LYRA
            var invalidCharAcc = new ModularCharacterRecipe
            {
                characterId = "OTHER_CHAR",
                origin = CharacterOrigin.Aquaris,
                bodyPartId = "BODY_SHARED_AVG",
                headPartId = "HEAD_SHARED_OVAL",
                eyesPartId = "EYES_SHARED_CALM",
                hairPartId = "HAIR_SHARED_SHORT",
                biologicalPartId = "BIO_AQUARIS_FINS",
                clothingPartId = "CLOTH_SHARED_CASUAL",
                accessoryPartId = "ACC_NPC_LYRA_APRON"
            };
            Assert.IsFalse(ModularCompatibilityRules.IsAssemblyValid(invalidCharAcc, lib, out errors));

            // 5. Incompatible part conflict: Visor conflicts with Quad Eyes
            var invalidConflict = new ModularCharacterRecipe
            {
                characterId = "TEST_05",
                origin = CharacterOrigin.Pyros,
                bodyPartId = "BODY_SHARED_AVG",
                headPartId = "HEAD_PYROS_ANGULAR",
                eyesPartId = "EYES_PYROS_QUAD",
                hairPartId = "HAIR_SHARED_SHORT",
                biologicalPartId = "BIO_PYROS_HORNS",
                clothingPartId = "CLOTH_SHARED_CASUAL",
                accessoryPartId = "ACC_SHARED_VISOR"
            };
            Assert.IsFalse(ModularCompatibilityRules.IsAssemblyValid(invalidConflict, lib, out errors));

            // 6. Required anatomical tag: Horn Ring requires has_horns
            var validHornRing = new ModularCharacterRecipe
            {
                characterId = "TEST_06",
                origin = CharacterOrigin.Pyros,
                bodyPartId = "BODY_SHARED_AVG",
                headPartId = "HEAD_PYROS_ANGULAR",
                eyesPartId = "EYES_SHARED_SHARP",
                hairPartId = "HAIR_SHARED_SPIKY",
                biologicalPartId = "BIO_PYROS_HORNS",
                clothingPartId = "CLOTH_PYROS_HARNESS",
                accessoryPartId = "ACC_PYROS_HORNRING"
            };
            Assert.IsTrue(ModularCompatibilityRules.IsAssemblyValid(validHornRing, lib, out errors), string.Join("; ", errors));
        }

        [Test]
        public void ModularCharacterAssembler_BuildsValidRecipesAndPortraitsForAllOrigins()
        {
            var assembler = new ModularCharacterAssembler();
            string[] origins = { "Ras Biru (Aquaris)", "Ras Merah (Pyros)", "Ras Hijau (Verdant)" };

            for (int i = 0; i < origins.Length; i++)
            {
                string id = "CHAR_TEST_" + i;
                var recipe = assembler.BuildDeterministicRecipe(id, origins[i]);
                List<string> errors;
                Assert.IsTrue(assembler.ValidateRecipe(recipe, out errors), string.Join("; ", errors));

                var layers = assembler.GetOrderedLayers(recipe);
                Assert.GreaterOrEqual(layers.Count, 5);

                Sprite sprite = assembler.AssemblePortrait(recipe, 64);
                Assert.IsNotNull(sprite);
                Assert.IsNotNull(sprite.texture);
            }

            // Personal character bespoke accessory
            var lyraSprite = AlienAvatarService.Instance.GetPortraitForCharacter(
                "Ras Biru (Aquaris)", "NPC_LYRA",
                new ModularAppearanceData { accessoryPartId = "ACC_NPC_LYRA_APRON" });
            Assert.IsNotNull(lyraSprite);
        }
    }
}
