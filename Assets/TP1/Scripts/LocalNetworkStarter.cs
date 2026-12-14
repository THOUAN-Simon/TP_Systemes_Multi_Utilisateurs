using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class LocalNetworkStarter : MonoBehaviour
{
    public enum StartupMode { Manual, AutoHost, AutoClient, AutoServer }

    [SerializeField] private StartupMode editorStartupMode = StartupMode.AutoHost;
    [SerializeField] private string serverIpAddress = "127.0.0.1";
    [SerializeField] private ushort port = 7777;
    [SerializeField] private GameObject xrRigToDisableOnServer;

    private void Start()
    {
        var nm = NetworkManager.Singleton;
        if (nm != null)
        {
            nm.OnClientConnectedCallback += id => Debug.Log($"[Netcode] Client connecté (ID: {id})");
            nm.OnClientDisconnectCallback += id => Debug.LogWarning($"[Netcode] Client déconnecté (ID: {id})");
        }

        string[] args = Environment.GetCommandLineArgs();
        bool launchAsServer = Application.isBatchMode || Array.IndexOf(args, "-server") >= 0;

        if (launchAsServer)
        {
            if (xrRigToDisableOnServer != null)
                xrRigToDisableOnServer.SetActive(false);

            StartAsServer();
            return;
        }

        if (Application.isEditor)
        {
            if (editorStartupMode == StartupMode.AutoHost) StartAsHost();
            else if (editorStartupMode == StartupMode.AutoClient) StartAsClient();
            else if (editorStartupMode == StartupMode.AutoServer) StartAsServer();
        }
    }

    private void StartAsServer()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
        NetworkManager.Singleton.StartServer();
        Debug.Log($"[Server] Démarré sur le port UDP {port}");
    }

    private void StartAsClient()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData(serverIpAddress.Trim(), port);
        NetworkManager.Singleton.StartClient();
        Debug.Log($"[Client] Connexion vers {serverIpAddress.Trim()}:{port}");
    }

    private void StartAsHost()
    {
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
        NetworkManager.Singleton.StartHost();
        Debug.Log($"[Host] Démarré en local sur le port UDP {port}");
    }

    private void OnGUI()
    {
        if (NetworkManager.Singleton == null || Application.isBatchMode) return;

        GUILayout.BeginArea(new Rect(10, 10, 220, 180));
        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            GUILayout.Label("IP du serveur :");
            serverIpAddress = GUILayout.TextField(serverIpAddress);

            if (GUILayout.Button("Start Host")) StartAsHost();
            if (GUILayout.Button("Start Client")) StartAsClient();
            if (GUILayout.Button("Start Server")) StartAsServer();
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

    private void OnApplicationQuit()
    {
        ShutdownSafely();
    }

    private void OnDestroy()
    {
        ShutdownSafely();
    }

    private void ShutdownSafely()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }
    }
}