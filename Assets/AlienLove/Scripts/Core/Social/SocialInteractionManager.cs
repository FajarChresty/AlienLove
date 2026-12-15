using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public class SocialInteractionManager : MonoBehaviour
    {
        private static SocialInteractionManager instance;
        public static SocialInteractionManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<SocialInteractionManager>();
                    if (instance == null)
                    {
                        var go = new GameObject("SocialInteractionManager");
                        instance = go.AddComponent<SocialInteractionManager>();
                    }
                }
                return instance;
            }
        }

        private readonly Dictionary<string, PersonalRelationshipState> states = new Dictionary<string, PersonalRelationshipState>();
        private GameEconomyManager boundEconomy;
        private int fallbackRemainingSlots = DailyScheduleService.MaxDailyActionSlots;

        public event Action<string, PersonalRelationshipState> OnRelationshipChanged;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            InitializeDefaults();
        }

        private void Start()
        {
            boundEconomy = GameEconomyManager.Instance;
            if (boundEconomy != null)
            {
                boundEconomy.OnDayOrPhaseChanged += HandleDayOrPhaseChanged;
            }
        }

        private void OnDestroy()
        {
            if (boundEconomy != null)
            {
                boundEconomy.OnDayOrPhaseChanged -= HandleDayOrPhaseChanged;
                boundEconomy = null;
            }
            if (instance == this) instance = null;
        }

        private void InitializeDefaults()
        {
            foreach (var def in PersonalCharacterCatalog.GetAll())
            {
                if (!states.ContainsKey(def.characterId))
                {
                    states[def.characterId] = new PersonalRelationshipState
                    {
                        characterId = def.characterId,
                        bondPoints = 0,
                        talkedToday = false,
                        didActivityToday = false,
                        totalInteractions = 0
                    };
                }
            }
        }

        private void HandleDayOrPhaseChanged(int day, DayPhase phase)
        {
            if (phase == DayPhase.WorkHours)
            {
                ResetDailyFlags();
            }
        }

        public void ResetDailyFlags()
        {
            foreach (var kv in states)
            {
                kv.Value.talkedToday = false;
                kv.Value.didActivityToday = false;
            }
            fallbackRemainingSlots = DailyScheduleService.MaxDailyActionSlots;
        }

        public int GetCurrentDay()
        {
            if (CalendarManager.HasInstance && CalendarManager.Instance != null)
            {
                return CalendarManager.Instance.CurrentDay;
            }
            if (GameEconomyManager.HasInstance && GameEconomyManager.Instance != null)
            {
                return GameEconomyManager.Instance.CurrentDay;
            }
            return 1;
        }

        public bool IsNpcAvailableToday(string characterId)
        {
            return DailyScheduleService.IsNpcAvailableOnDay(characterId, GetCurrentDay());
        }

        public int GetRemainingActionSlots()
        {
            if (CalendarManager.HasInstance && CalendarManager.Instance != null)
            {
                return CalendarManager.Instance.RemainingActionSlots;
            }
            return fallbackRemainingSlots;
        }

        public int GetMaxActionSlots()
        {
            return DailyScheduleService.MaxDailyActionSlots;
        }

        public PersonalRelationshipState GetState(string characterId)
        {
            InitializeDefaults();
            PersonalRelationshipState st;
            if (states.TryGetValue(characterId, out st)) return st;
            return null;
        }

        public string GetBondRankLabel(string characterId)
        {
            var def = PersonalCharacterCatalog.GetById(characterId);
            var st = GetState(characterId);
            if (st == null) return "Asing";

            int pts = st.bondPoints;
            if (pts >= 60) return def != null && def.isRomanceInterest ? "Dekat (Romantis)" : "Sahabat Dekat";
            if (pts >= 30) return "Teman Dekat";
            if (pts >= 10) return "Kenalan";
            return "Baru Kenal";
        }

        public bool TryInteract(string characterId, SocialActivityType activityType, out string dialogueOutput)
        {
            InitializeDefaults();
            var def = PersonalCharacterCatalog.GetById(characterId);
            var st = GetState(characterId);
            if (def == null || st == null)
            {
                dialogueOutput = "Karakter tidak ditemukan.";
                return false;
            }

            int day = GetCurrentDay();
            if (!DailyScheduleService.IsNpcAvailableOnDay(characterId, day))
            {
                dialogueOutput = DailyScheduleService.GetNpcUnavailableReason(characterId, day);
                return false;
            }

            if (activityType == SocialActivityType.FreeChat)
            {
                int idx = st.totalInteractions % Mathf.Max(1, def.chatLines.Count);
                dialogueOutput = def.chatLines.Count > 0 ? def.chatLines[idx] : "Halo!";
                if (!st.talkedToday)
                {
                    st.talkedToday = true;
                    st.bondPoints += 3;
                }
                st.totalInteractions++;
                OnRelationshipChanged?.Invoke(characterId, st);
                return true;
            }

            if (st.didActivityToday)
            {
                dialogueOutput = string.Format("Anda sudah melakukan kegiatan sosial bersama {0} hari ini. Coba lagi besok!", def.displayName);
                return false;
            }

            if (GetRemainingActionSlots() <= 0)
            {
                dialogueOutput = string.Format("Slot waktu bebas hari ini sudah habis (0/{0})! Kembalilah ke Apartemen untuk beristirahat.",
                    GetMaxActionSlots());
                return false;
            }

            int cost = activityType == SocialActivityType.SimpleSocial ? def.simpleActivityCost : def.specialActivityCost;
            string actName = activityType == SocialActivityType.SimpleSocial ? def.simpleActivityName : def.specialActivityName;

            var eco = GameEconomyManager.Instance;
            if (eco != null)
            {
                string ecoFeedback;
                if (!eco.TryPurchaseActivity(actName + " (" + def.displayName + ")", cost, out ecoFeedback))
                {
                    dialogueOutput = ecoFeedback;
                    return false;
                }
            }

            if (CalendarManager.HasInstance && CalendarManager.Instance != null)
            {
                string slotError;
                if (!CalendarManager.Instance.TryConsumeActionSlot(actName, out slotError))
                {
                    dialogueOutput = slotError;
                    return false;
                }
            }
            else
            {
                fallbackRemainingSlots = Mathf.Max(0, fallbackRemainingSlots - 1);
            }

            st.didActivityToday = true;
            st.totalInteractions++;
            st.bondPoints += activityType == SocialActivityType.SimpleSocial ? 12 : 25;

            dialogueOutput = activityType == SocialActivityType.SimpleSocial
                ? def.simpleActivityResponse
                : def.specialActivityResponse;

            OnRelationshipChanged?.Invoke(characterId, st);
            return true;
        }

        public List<PersonalRelationshipState> GetStatesSnapshot()
        {
            InitializeDefaults();
            var list = new List<PersonalRelationshipState>();
            foreach (var kv in states)
            {
                list.Add(new PersonalRelationshipState
                {
                    characterId = kv.Value.characterId,
                    bondPoints = kv.Value.bondPoints,
                    talkedToday = kv.Value.talkedToday,
                    didActivityToday = kv.Value.didActivityToday,
                    totalInteractions = kv.Value.totalInteractions
                });
            }
            return list;
        }

        public void RestoreStates(IEnumerable<PersonalRelationshipState> loadedStates)
        {
            InitializeDefaults();
            if (loadedStates == null) return;
            foreach (var item in loadedStates)
            {
                if (item != null && states.ContainsKey(item.characterId))
                {
                    states[item.characterId] = new PersonalRelationshipState
                    {
                        characterId = item.characterId,
                        bondPoints = item.bondPoints,
                        talkedToday = item.talkedToday,
                        didActivityToday = item.didActivityToday,
                        totalInteractions = item.totalInteractions
                    };
                }
            }
        }

        public void ResetAllRelationships()
        {
            states.Clear();
            InitializeDefaults();
        }
    }
}
