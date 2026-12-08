using Unity.Netcode;
using UnityEngine;

public class LocalNetworkStarter : MonoBehaviour
{
    [SerializeField] private bool autoStartHostInEditor = true;

    private void Start()
    {
        if (autoStartHostInEditor && Application.isEditor)
        {
            NetworkManager.Singleton.StartHost();
        }
    }

    private void OnGUI()
    {
        if (NetworkManager.Singleton == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 180, 140));
        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            if (GUILayout.Button("Start Host (Local)")) NetworkManager.Singleton.StartHost();
            if (GUILayout.Button("Start Server")) NetworkManager.Singleton.StartServer();
            if (GUILayout.Button("Start Client")) NetworkManager.Singleton.StartClient();
        }
        else
        {
            string mode = NetworkManager.Singleton.IsHost ? "Host" :
                          NetworkManager.Singleton.IsServer ? "Server" : "Client";
            GUILayout.Label($"Statut : {mode}");
            if (GUILayout.Button("Shutdown")) NetworkManager.Singleton.Shutdown();
        }
        GUILayout.EndArea();
    }
}