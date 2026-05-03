using DinoSurvival.Crafting;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.UI
{
    public sealed class CraftingHud : MonoBehaviour
    {
        private Vector2 scroll;

        private void OnGUI()
        {
            if (NetworkManager.Singleton == null ||
                NetworkManager.Singleton.LocalClient == null ||
                RecipeDatabase.Instance == null)
            {
                return;
            }

            var player = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (player == null || !player.TryGetComponent<PlayerCrafting>(out var crafting))
            {
                return;
            }

            GUILayout.BeginArea(new Rect(Screen.width - 292f, 18f, 274f, 250f), GUI.skin.box);
            GUILayout.Label("Crafting");
            scroll = GUILayout.BeginScrollView(scroll);
            foreach (var recipe in RecipeDatabase.Instance.Recipes)
            {
                if (GUILayout.Button(recipe.DisplayName, GUILayout.Height(34f)))
                {
                    crafting.RequestCraft(recipe.Id);
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
