using DinoSurvival.Core;
using DinoSurvival.Survival;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.UI
{
    public sealed class SurvivalHud : MonoBehaviour
    {
        private void OnGUI()
        {
            if (NetworkManager.Singleton == null || NetworkManager.Singleton.LocalClient == null)
            {
                return;
            }

            var player = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (player == null ||
                !player.TryGetComponent<SurvivalStats>(out var stats) ||
                !player.TryGetComponent<FactionMember>(out var faction))
            {
                return;
            }

            GUILayout.BeginArea(new Rect(18f, Screen.height - 150f, 260f, 132f), GUI.skin.box);
            GUILayout.Label($"Faction: {faction.CurrentFaction}");
            GUILayout.Label($"Health: {stats.Health.Value:0}");
            GUILayout.Label($"Hunger: {stats.Hunger.Value:0}");
            GUILayout.Label($"Thirst: {stats.Thirst.Value:0}");
            GUILayout.Label($"Stamina: {stats.Stamina.Value:0}");
            GUILayout.EndArea();
        }
    }
}
