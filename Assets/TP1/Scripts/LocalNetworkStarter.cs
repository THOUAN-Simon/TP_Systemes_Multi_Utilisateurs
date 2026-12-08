using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class LocalNetworkStarter : MonoBehaviour
{
    [SerializeField] private bool autoStartHostInEditor = false;
    [SerializeField] private string serverIpAddress = "127.0.0.1";
    [SerializeField] private ushort port = 7777;

    private void Start()
    {
        if (autoStartHostInEditor && Application.isEditor)
            StartAsHost();
    }

    private void StartAsHost()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
        NetworkManager.Singleton.StartHost();
    }

    private void StartAsServer()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
        NetworkManager.Singleton.StartServer();
    }

    private void StartAsClient()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData(serverIpAddress.Trim(), port);
        NetworkManager.Singleton.StartClient();
    }

    private void OnGUI()
    {
        if (NetworkManager.Singleton == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 220, 180));
        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            GUILayout.Label("IP du serveur :");
            serverIpAddress = GUILayout.TextField(serverIpAddress);

            if (GUILayout.Button("Start Host")) StartAsHost();
            if (GUILayout.Button("Start Server")) StartAsServer();
            if (GUILayout.Button("Start Client")) StartAsClient();
        }
        else
        {
            string mode = NetworkManager.Singleton.IsHost ? "Host" :
                          NetworkManager.Singleton.IsServer ? "Server" : "Client";
            GUILayout.Label($"Statut : {mode} ({serverIpAddress}:{port})");
            if (GUILayout.Button("Shutdown")) NetworkManager.Singleton.Shutdown();
        }
        GUILayout.EndArea();
    }
}