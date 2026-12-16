using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public static class CharacterDataLoader
    {
        public const string DefaultCatalogResourcePath = "Data/CharacterCatalog";
        public const string DefaultJsonResourcePath = "Data/characters_dataset";

        public static bool LoadDefaultDataset(
            CharacterRepository repo,
            CandidateDatabase db,
            InterviewContent interview,
            ProgressionScheduler scheduler,
            out CharacterLoadReport report)
        {
            var catalogAsset = Resources.Load<CharacterCatalogAsset>(DefaultCatalogResourcePath);
            if (catalogAsset != null)
            {
                return LoadFromCatalogAsset(catalogAsset, repo, db, interview, scheduler, out report);
            }

            var jsonAsset = Resources.Load<TextAsset>(DefaultJsonResourcePath);
            if (jsonAsset != null && !string.IsNullOrEmpty(jsonAsset.text))
            {
                bool ok = LoadFromJson(jsonAsset.text, repo, db, interview, scheduler, out report);
                report.sourceName = "Resources/" + DefaultJsonResourcePath;
                return ok;
            }

            report = new CharacterLoadReport { sourceName = "None" };
            report.errors.Add("Asset CharacterCatalog maupun JSON characters_dataset tidak ditemukan di Resources/Data.");
            return false;
        }

        public static bool LoadFromCatalogAsset(
            CharacterCatalogAsset catalog,
            CharacterRepository repo,
            CandidateDatabase db,
            InterviewContent interview,
            ProgressionScheduler scheduler,
            out CharacterLoadReport report)
        {
            if (catalog == null)
            {
                report = new CharacterLoadReport { sourceName = "NullCatalog" };
                report.errors.Add("CharacterCatalogAsset null.");
                return false;
            }

            bool hasAssetEntries = (catalog.clients != null && catalog.clients.Count > 0) ||
                                   (catalog.candidates != null && catalog.candidates.Count > 0);

            if (!hasAssetEntries && catalog.jsonDataset != null && !string.IsNullOrEmpty(catalog.jsonDataset.text))
            {
                bool ok = LoadFromJson(catalog.jsonDataset.text, repo, db, interview, scheduler, out report);
                report.sourceName = catalog.name + " (JSON)";
                return ok;
            }

            var dataset = new CharacterDatasetJson();
            if (catalog.clients != null)
            {
                for (int i = 0; i < catalog.clients.Count; i++)
                {
                    var asset = catalog.clients[i];
                    if (asset == null || asset.record == null) continue;
                    dataset.clients.Add(CharacterJsonEntry.FromCharacterRecord(asset.record, asset.interviews, asset.unlockDay));
                }
            }
            if (catalog.candidates != null)
            {
                for (int i = 0; i < catalog.candidates.Count; i++)
                {
                    var asset = catalog.candidates[i];
                    if (asset == null || asset.record == null) continue;
                    dataset.candidates.Add(CharacterJsonEntry.FromCharacterRecord(asset.record, asset.interviews, asset.unlockDay));
                }
            }
            if (catalog.personalCharacters != null)
            {
                for (int i = 0; i < catalog.personalCharacters.Count; i++)
                {
                    var pAsset = catalog.personalCharacters[i];
                    if (pAsset != null && pAsset.definition != null)
                    {
                        dataset.personalCharacters.Add(pAsset.definition);
                    }
                }
            }

            bool result = PopulateFromDataset(dataset, repo, db, interview, scheduler, out report);
            report.sourceName = catalog.name;
            return result;
        }

        public static bool LoadFromJson(
            string json,
            CharacterRepository repo,
            CandidateDatabase db,
            InterviewContent interview,
            ProgressionScheduler scheduler,
            out CharacterLoadReport report)
        {
            report = new CharacterLoadReport { sourceName = "JSON" };
            if (string.IsNullOrEmpty(json))
            {
                report.errors.Add("String JSON kosong.");
                return false;
            }

            CharacterDatasetJson dataset;
            try
            {
                dataset = JsonUtility.FromJson<CharacterDatasetJson>(json);
            }
            catch (Exception ex)
            {
                report.errors.Add("Gagal parse JSON dataset: " + ex.Message);
                return false;
            }

            if (dataset == null)
            {
                report.errors.Add("Hasil deserialisasi JSON null.");
                return false;
            }

            return PopulateFromDataset(dataset, repo, db, interview, scheduler, out report);
        }

        public static bool PopulateFromDataset(
            CharacterDatasetJson dataset,
            CharacterRepository repo,
            CandidateDatabase db,
            InterviewContent interview,
            ProgressionScheduler scheduler,
            out CharacterLoadReport report)
        {
            report = new CharacterLoadReport { sourceName = "Dataset" };
            if (dataset == null || repo == null)
            {
                report.errors.Add("Dataset atau CharacterRepository null.");
                return false;
            }

            var explicitClientDays = new List<KeyValuePair<int, string>>();
            var defaultScheduleClients = new List<string>();
            var explicitCandidateDays = new List<KeyValuePair<int, string>>();
            var defaultScheduleCandidates = new List<string>();

            if (dataset.clients != null)
            {
                for (int i = 0; i < dataset.clients.Count; i++)
                {
                    var entry = dataset.clients[i];
                    if (entry == null) continue;
                    var record = entry.ToCharacterRecord();
                    string err;
                    if (!repo.TryAdd(record, out err))
                    {
                        report.errors.Add("Client '" + entry.characterId + "': " + err);
                        continue;
                    }

                    report.clientsLoaded++;
                    report.clientIds.Add(record.characterId);

                    if (entry.unlockDay > 0)
                        explicitClientDays.Add(new KeyValuePair<int, string>(entry.unlockDay, record.characterId));
                    else
                        defaultScheduleClients.Add(record.characterId);

                    if (interview != null)
                    {
                        int added = RegisterInterviews(interview, record, entry.interviews);
                        report.interviewsLoaded += added;
                    }
                }
            }

            if (dataset.candidates != null)
            {
                for (int i = 0; i < dataset.candidates.Count; i++)
                {
                    var entry = dataset.candidates[i];
                    if (entry == null) continue;
                    var record = entry.ToCharacterRecord();
                    string err;
                    if (!repo.TryAdd(record, out err))
                    {
                        report.errors.Add("Candidate '" + entry.characterId + "': " + err);
                        continue;
                    }

                    report.candidatesLoaded++;
                    report.candidateIds.Add(record.characterId);

                    if (entry.unlockDay > 0)
                        explicitCandidateDays.Add(new KeyValuePair<int, string>(entry.unlockDay, record.characterId));
                    else
                        defaultScheduleCandidates.Add(record.characterId);

                    if (interview != null && entry.interviews != null && entry.interviews.Count > 0)
                    {
                        report.interviewsLoaded += RegisterInterviews(interview, record, entry.interviews);
                    }
                }
            }

            if (scheduler != null)
            {
                scheduler.SetupDefaultSchedule(defaultScheduleClients, defaultScheduleCandidates);
                for (int i = 0; i < explicitClientDays.Count; i++)
                {
                    scheduler.ScheduleClient(explicitClientDays[i].Key, explicitClientDays[i].Value);
                }
                for (int i = 0; i < explicitCandidateDays.Count; i++)
                {
                    scheduler.ScheduleCandidate(explicitCandidateDays[i].Key, explicitCandidateDays[i].Value);
                }
                scheduler.UnlockDay(1, db);
            }
            else if (db != null)
            {
                for (int i = 0; i < report.candidateIds.Count; i++)
                {
                    string err;
                    db.RegisterRegular(report.candidateIds[i], out err);
                }
            }

            if (dataset.personalCharacters != null && dataset.personalCharacters.Count > 0)
            {
                PersonalCharacterCatalog.LoadFromDefinitions(dataset.personalCharacters);
                report.personalCharactersLoaded = dataset.personalCharacters.Count;
            }

            return !report.HasErrors;
        }

        public static string ExportToJson(CharacterDatasetJson dataset, bool prettyPrint = true)
        {
            return dataset == null ? "{}" : JsonUtility.ToJson(dataset, prettyPrint);
        }

        private static int RegisterInterviews(InterviewContent content, CharacterRecord c, List<InterviewEntry> entries)
        {
            if (entries != null && entries.Count > 0)
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    if (entries[i] != null) content.AddEntry(c.characterId, entries[i]);
                }
                return entries.Count;
            }

            var cv = c.GetDisplayedCv();
            string social = TraitCatalog.GetByIndex(0).GetLabel(cv.statedTraits[0]);
            string prefSocial = TraitCatalog.GetByIndex(0).GetLabel(cv.statedPartnerPreferences[0]);
            bool lying = c.IsDeceptive;

            content.AddEntry(c.characterId, new InterviewEntry
            {
                topicId = "intro",
                question = "Ceritakan sedikit tentang diri Anda.",
                answer = "Kalau boleh jujur, saya ini orangnya \"" + social + "\".",
                clue = lying ? "(Ia mengalihkan pandangan sebentar.)" : "",
                repeatAnswer = "Seperti yang tadi saya bilang.",
                internalStatementMatchesFact = !lying
            });

            content.AddEntry(c.characterId, new InterviewEntry
            {
                topicId = "partner",
                question = "Seperti apa pasangan yang Anda cari?",
                answer = "Saya mencari pasangan yang \"" + prefSocial + "\".",
                prerequisiteTopicId = "intro",
                repeatAnswer = "Saya sudah menjawab itu tadi, ya.",
                internalStatementMatchesFact = true
            });

            content.AddEntry(c.characterId, new InterviewEntry
            {
                topicId = "habit",
                question = "Apa kebiasaan Anda sehari-hari?",
                answer = "Biasa saja, tidak ada yang spesial.",
                clue = lying ? "(Jawabannya terdengar terlalu singkat.)" : "",
                internalStatementMatchesFact = !lying
            });

            return 3;
        }
    }
}
