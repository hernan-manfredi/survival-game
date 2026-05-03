using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.UI
{
    public sealed class MultiplayerMenu : MonoBehaviour
    {
        private void OnGUI()
        {
            if (NetworkManager.Singleton == null)
            {
                return;
            }

            var style = new GUIStyle(GUI.skin.button) { fontSize = 18 };
            GUILayout.BeginArea(new Rect(18f, 18f, 240f, 220f), GUI.skin.box);
            GUILayout.Label("Dino Factions Survival");

            if (!NetworkManager.Singleton.IsListening)
            {
                if (GUILayout.Button("Host", style, GUILayout.Height(42f)))
                {
                    NetworkManager.Singleton.StartHost();
                }

                if (GUILayout.Button("Client", style, GUILayout.Height(42f)))
                {
                    NetworkManager.Singleton.StartClient();
                }

                if (GUILayout.Button("Server", style, GUILayout.Height(42f)))
                {
                    NetworkManager.Singleton.StartServer();
                }
            }
            else
            {
                GUILayout.Label(NetworkManager.Singleton.IsHost ? "Running as Host" : "Connected");
                GUILayout.Label("WASD move, mouse look");
                GUILayout.Label("Click/E harvest or attack");
                GUILayout.Label("Esc unlocks cursor");
            }

            GUILayout.EndArea();
        }
    }
}
