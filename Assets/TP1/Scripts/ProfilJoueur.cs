using System;
using Unity.Netcode;
using UnityEngine;

public enum Profil
{
    Aucun,
    ChefAtelier,
    Operateur
}

public class ProfilJoueur : NetworkBehaviour
{
    public static ProfilJoueur LocalInstance { get; private set; }
    public static event Action<ProfilJoueur> OnLocalPlayerSpawned;

    private readonly NetworkVariable<Profil> profil = new NetworkVariable<Profil>(
        Profil.Aucun,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public Profil ProfilActuel => profil.Value;

    public event Action<Profil> OnProfilAttribue;
    public event Action<string> OnProfilRefuse;
    public event Action<string> OnAvertissementZone;

    public override void OnNetworkSpawn()
    {
        profil.OnValueChanged += OnProfilChanged;

        if (IsOwner)
        {
            LocalInstance = this;
            OnLocalPlayerSpawned?.Invoke(this);
        }
    }

    public override void OnNetworkDespawn()
    {
        profil.OnValueChanged -= OnProfilChanged;

        if (IsOwner && LocalInstance == this)
            LocalInstance = null;
    }

    private void OnProfilChanged(Profil ancien, Profil nouveau)
    {
        if (nouveau != Profil.Aucun)
            OnProfilAttribue?.Invoke(nouveau);
    }

    /// <summary>
    /// Appelé côté client (par exemple depuis ProfileSetupPanel).
    /// </summary>
    public void DemanderProfil(Profil demande)
    {
        if (!IsOwner || demande == Profil.Aucun)
            return;

        DemanderProfilServerRpc(demande);
    }

    [Rpc(SendTo.Server)]
    private void DemanderProfilServerRpc(Profil demande)
    {
        if (demande == Profil.ChefAtelier && ExisteDejaUnChefAtelier(OwnerClientId))
        {
            Debug.Log($"[Server] Refus ChefAtelier pour le client {OwnerClientId} (déjà attribué).");
            NotifierRefusOwnerRpc("Chef d'Atelier déjà pris. Choisissez Opérateur.");
            return;
        }

        profil.Value = demande;
        Debug.Log($"[Server] Profil {demande} attribué au client {OwnerClientId}.");
    }

    [Rpc(SendTo.Owner)]
    private void NotifierRefusOwnerRpc(string raison)
    {
        Debug.LogWarning($"[Client] Demande refusée : {raison}");
        OnProfilRefuse?.Invoke(raison);
    }

    private bool ExisteDejaUnChefAtelier(ulong demandeurId)
    {
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.ClientId == demandeurId)
                continue;

            if (client.PlayerObject != null &&
                client.PlayerObject.TryGetComponent(out ProfilJoueur autre) &&
                autre.ProfilActuel == Profil.ChefAtelier)
            {
                return true;
            }
        }
        return false;
    }

    [Rpc(SendTo.Owner)]
    public void RenvoyerHorsZoneOwnerRpc(Vector3 positionEntree, Quaternion rotationEntree, string message)
    {
        Debug.LogWarning($"[Avertissement Zone] {message}");
        OnAvertissementZone?.Invoke(message);

        Camera cam = Camera.main;
        if (cam == null) return;

        // Récupère la racine du rig local (XR Interaction Setup (MP Variant))
        Transform rigRoot = cam.transform.root;

        // Compense le déplacement physique (room-scale) de la tête par rapport au centre du rig
        Vector3 decalageHorizontal = cam.transform.position - rigRoot.position;
        decalageHorizontal.y = 0f;

        CharacterController cc = rigRoot.GetComponentInChildren<CharacterController>();
        if (cc != null) cc.enabled = false;

        rigRoot.SetPositionAndRotation(positionEntree - decalageHorizontal, rotationEntree);

        if (cc != null) cc.enabled = true;
    }
}