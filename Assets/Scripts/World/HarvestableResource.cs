using DinoSurvival.Items;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.World
{
    public sealed class HarvestableResource : NetworkBehaviour
    {
        [SerializeField] private string itemId = "wood";
        [SerializeField] private Rarity rarity = Rarity.Common;
        [SerializeField] private int baseYield = 2;
        [SerializeField] private float health = 20f;

        public void Configure(string id, Rarity resourceRarity, int yield)
        {
            itemId = id;
            rarity = resourceRarity;
            baseYield = yield;
        }

        public int Harvest(float power)
        {
            if (!IsServer)
            {
                return 0;
            }

            health -= power;
            var amount = Mathf.Max(1, Mathf.RoundToInt(baseYield * rarity.PowerMultiplier() * power / 10f));

            if (health <= 0f)
            {
                NetworkObject.Despawn();
            }

            return amount;
        }

        public string ItemId => itemId;
    }
}
