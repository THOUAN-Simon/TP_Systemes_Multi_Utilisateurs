using Unity.Netcode;
using UnityEngine;

public class NetworkDockDoor : NetworkBehaviour
{
    [SerializeField] private Transform[] movingPanels;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3.2f, 0f);
    [SerializeField] private float moveSpeed = 2f;

    private readonly NetworkVariable<bool> isOpen = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private Vector3[] closedLocalPositions;

    private void Awake()
    {
        closedLocalPositions = new Vector3[movingPanels.Length];
        for (int i = 0; i < movingPanels.Length; i++)
        {
            if (movingPanels[i] != null)
                closedLocalPositions[i] = movingPanels[i].localPosition;
        }
    }

    public override void OnNetworkSpawn()
    {
        // Met immédiatement la porte dans le bon état pour un client qui rejoint en cours de session
        ApplyPositionImmediate(isOpen.Value);
    }

    // Méthode publique à relier au Select Entered de votre bouton
    public void ToggleDoor()
    {
        if (!NetworkManager.Singleton || !NetworkManager.Singleton.IsListening)
            return;

        ToggleDoorServerRpc();
    }

    [Rpc(SendTo.Server)]
    private void ToggleDoorServerRpc()
    {
        isOpen.Value = !isOpen.Value;
    }

    private void Update()
    {
        for (int i = 0; i < movingPanels.Length; i++)
        {
            if (movingPanels[i] == null) continue;

            Vector3 target = isOpen.Value
                ? closedLocalPositions[i] + openOffset
                : closedLocalPositions[i];

            movingPanels[i].localPosition = Vector3.MoveTowards(
                movingPanels[i].localPosition,
                target,
                moveSpeed * Time.deltaTime
            );
        }
    }

    private void ApplyPositionImmediate(bool open)
    {
        for (int i = 0; i < movingPanels.Length; i++)
        {
            if (movingPanels[i] == null) continue;

            movingPanels[i].localPosition = open
                ? closedLocalPositions[i] + openOffset
                : closedLocalPositions[i];
        }
    }
}