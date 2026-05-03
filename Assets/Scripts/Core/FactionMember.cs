using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.Core
{
    public sealed class FactionMember : NetworkBehaviour
    {
        public NetworkVariable<int> Faction = new((int)FactionId.Raptors);

        public FactionId CurrentFaction => (FactionId)Faction.Value;

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                Faction.Value = FactionManager.Instance != null
                    ? (int)FactionManager.Instance.AssignFaction()
                    : (int)FactionId.Raptors;
            }
        }

        public bool IsEnemy(FactionMember other)
        {
            return other != null && other.Faction.Value != Faction.Value;
        }
    }
}
