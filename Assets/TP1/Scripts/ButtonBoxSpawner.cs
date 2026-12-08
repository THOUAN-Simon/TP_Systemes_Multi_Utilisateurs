using Unity.Netcode;
using UnityEngine;

public class ButtonBoxSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject boxPrefab;
    [SerializeField] private Transform spawnPoint;

    // Méthode publique visible dans l'Inspector (Select Entered du bouton)
    public void RequestSpawnBox()
    {
        Debug.Log("1 - Bouton cliqué");
        if (!NetworkManager.Singleton || !NetworkManager.Singleton.IsListening)
            return;

        SpawnBoxServerRpc();
    }

    // RPC exécutée par le serveur (ou l'Owner/SessionOwner selon votre mode réseau)
    [Rpc(SendTo.Server)]
    private void SpawnBoxServerRpc()
    {
        Debug.Log("2 - RPC exécutée");
        if (boxPrefab == null) return;

        Transform target = spawnPoint != null ? spawnPoint : transform;
        NetworkObject instance = Instantiate(boxPrefab, target.position, target.rotation);
        instance.Spawn();
    }
}