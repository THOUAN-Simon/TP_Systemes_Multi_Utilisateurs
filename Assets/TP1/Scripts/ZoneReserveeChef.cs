using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZoneReserveeChef : NetworkBehaviour
{
    [Header("1. Confort Client (Téléportation)")]
    [Tooltip("Colliders portant les composants TeleportationArea du bureau et de la zone haute.")]
    [SerializeField] private Collider[] collidersTeleportationChef;

    [Header("2. Règle Serveur (Zone interdite & Renvoi)")]
    [SerializeField] private Transform pointEntreeZone;
    [SerializeField] private string messageAvertissement = "Accès réservé au Chef d'Atelier !";

    [Header("3. Affichage Avertissement (Optionnel)")]
    [SerializeField] private GameObject panneauAvertissement;
    [SerializeField] private TMP_Text texteAvertissement;
    [SerializeField] private float dureeAffichage = 4f;

    private BoxCollider zoneCollider;
    private ProfilJoueur joueurLocal;
    private readonly Dictionary<ulong, float> dernierRenvoiParClient = new Dictionary<ulong, float>();
    private float timerMasquage;

    private void Awake()
    {
        zoneCollider = GetComponent<BoxCollider>();
        zoneCollider.isTrigger = true;

        // Le collider bloqueur est actif par défaut tant que le joueur n'est pas Chef d'Atelier
        DefinirTeleportationActive(true);

        if (panneauAvertissement != null)
            panneauAvertissement.SetActive(false);
    }

    public override void OnNetworkSpawn()
    {
        ProfilJoueur.OnLocalPlayerSpawned += LierJoueurLocal;
        if (ProfilJoueur.LocalInstance != null)
            LierJoueurLocal(ProfilJoueur.LocalInstance);
    }

    public override void OnNetworkDespawn()
    {
        ProfilJoueur.OnLocalPlayerSpawned -= LierJoueurLocal;
        if (joueurLocal != null)
        {
            joueurLocal.OnProfilAttribue -= SurProfilChange;
            joueurLocal.OnAvertissementZone -= AfficherAvertissement;
            joueurLocal = null;
        }
    }

    private void LierJoueurLocal(ProfilJoueur joueur)
    {
        if (joueurLocal != null)
        {
            joueurLocal.OnProfilAttribue -= SurProfilChange;
            joueurLocal.OnAvertissementZone -= AfficherAvertissement;
        }

        joueurLocal = joueur;
        joueurLocal.OnProfilAttribue += SurProfilChange;
        joueurLocal.OnAvertissementZone += AfficherAvertissement;
        SurProfilChange(joueurLocal.ProfilActuel);
    }

    private void SurProfilChange(Profil nouveauProfil)
    {
        // Désactive le bloqueur uniquement pour le Chef d'Atelier
        DefinirTeleportationActive(nouveauProfil != Profil.ChefAtelier);
    }

    private void DefinirTeleportationActive(bool actif)
    {
        if (collidersTeleportationChef == null) return;
        foreach (var col in collidersTeleportationChef)
        {
            if (col != null)
                col.enabled = actif;
        }
    }

    private void FixedUpdate()
    {
        if (!IsServer || pointEntreeZone == null) return;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null) continue;
            if (!client.PlayerObject.TryGetComponent(out ProfilJoueur profil)) continue;

            // Seul le Chef d'Atelier est autorisé dans la zone
            if (profil.ProfilActuel == Profil.ChefAtelier) continue;

            Vector3 posJoueur = client.PlayerObject.transform.position;
            bool estDansLaZone = Vector3.Distance(zoneCollider.ClosestPoint(posJoueur), posJoueur) < 0.001f;

            if (estDansLaZone)
            {
                if (dernierRenvoiParClient.TryGetValue(client.ClientId, out float dernierTemps) &&
                    Time.time - dernierTemps < 1.0f)
                {
                    continue;
                }

                dernierRenvoiParClient[client.ClientId] = Time.time;
                Debug.Log($"[Server] Opérateur (ID {client.ClientId}) détecté dans {name} -> renvoi à l'entrée.");
                profil.RenvoyerHorsZoneOwnerRpc(pointEntreeZone.position, pointEntreeZone.rotation, messageAvertissement);
            }
        }
    }

    private void Update()
    {
        if (panneauAvertissement != null && panneauAvertissement.activeSelf && Time.time >= timerMasquage)
        {
            panneauAvertissement.SetActive(false);
        }
    }

    private void AfficherAvertissement(string message)
    {
        if (texteAvertissement != null)
            texteAvertissement.text = message;

        if (panneauAvertissement != null)
        {
            panneauAvertissement.SetActive(true);
            timerMasquage = Time.time + dureeAffichage;
        }
    }
}