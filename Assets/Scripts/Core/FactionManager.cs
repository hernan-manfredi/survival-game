using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DinoSurvival.Core
{
    public sealed class FactionManager : MonoBehaviour
    {
        public static FactionManager Instance { get; private set; }

        private readonly Dictionary<FactionId, int> population = new()
        {
            { FactionId.Raptors, 0 },
            { FactionId.Triceratops, 0 },
            { FactionId.Pterans, 0 },
            { FactionId.Rexborn, 0 }
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public FactionId AssignFaction()
        {
            var faction = population.OrderBy(pair => pair.Value).First().Key;
            population[faction]++;
            return faction;
        }
    }
}
