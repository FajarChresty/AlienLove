using System;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public class EconomyManager : GameEconomyManager
    {
        private static EconomyManager economySubInstance;
        public static new EconomyManager Instance
        {
            get
            {
                if (economySubInstance == null)
                {
                    economySubInstance = FindFirstObjectByType<EconomyManager>();
                    if (economySubInstance == null)
                    {
                        var baseInst = GameEconomyManager.Instance;
                        if (baseInst is EconomyManager em)
                        {
                            economySubInstance = em;
                        }
                        else
                        {
                            GameObject go = baseInst != null ? baseInst.gameObject : new GameObject("EconomyManager");
                            economySubInstance = go.GetComponent<EconomyManager>();
                            if (economySubInstance == null)
                            {
                                economySubInstance = go.AddComponent<EconomyManager>();
                            }
                        }
                    }
                }
                return economySubInstance;
            }
        }
    }
}
