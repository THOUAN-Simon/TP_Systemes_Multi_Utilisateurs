using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(ProfilJoueur))]
public class AvatarReseau : NetworkBehaviour
{
    [Header("Visuel")]
    [SerializeField] private GameObject visuelRoot;
    [SerializeField] private Renderer rendererDistinctif;
    [SerializeField] private TMP_Text etiquetteText;

    [Header("Calibration")]
    [SerializeField] private float hauteurYeuxDesktop = 1.60f;

    [Header("Couleurs par profil")]
    [SerializeField] private Color couleurAucun = Color.gray;
    [SerializeField] private Color couleurChefAtelier = new Color(1f, 0.55f, 0f);
    [SerializeField] private Color couleurOperateur = new Color(0.15f, 0.55f, 1f);

    private ProfilJoueur profilJoueur;

    private void Awake()
    {
        profilJoueur = GetComponent<ProfilJoueur>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            if (visuelRoot != null)
                visuelRoot.SetActive(false);

            foreach (var r in GetComponentsInChildren<Renderer>(true))
                r.enabled = false;

            if (etiquetteText != null)
                etiquetteText.gameObject.SetActive(false);
        }
        else
        {
            foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
                smr.updateWhenOffscreen = true;
        }

        profilJoueur.OnProfilAttribue += AppliquerApparence;
        AppliquerApparence(profilJoueur.ProfilActuel);
    }

    public override void OnNetworkDespawn()
    {
        if (profilJoueur != null)
            profilJoueur.OnProfilAttribue -= AppliquerApparence;
    }

    private void LateUpdate()
    {
        if (Camera.main == null) return;

        if (IsOwner)
        {
            Vector3 pos = Camera.main.transform.position;
            if (!XRSettings.isDeviceActive && pos.y < 0.5f)
                pos.y += hauteurYeuxDesktop;

            transform.SetPositionAndRotation(pos, Camera.main.transform.rotation);
        }
        else if (etiquetteText != null)
        {
            Transform labelTransform = etiquetteText.transform.parent;
            labelTransform.LookAt(labelTransform.position + Camera.main.transform.forward);
        }
    }

    private void AppliquerApparence(Profil profil)
    {
        Color couleur = couleurAucun;
        string libelle = $"Joueur {OwnerClientId}";

        if (profil == Profil.ChefAtelier)
        {
            couleur = couleurChefAtelier;
            libelle = $"Chef d'Atelier (J{OwnerClientId})";
        }
        else if (profil == Profil.Operateur)
        {
            couleur = couleurOperateur;
            libelle = $"Opérateur (J{OwnerClientId})";
        }

        if (rendererDistinctif != null)
            rendererDistinctif.material.color = couleur;

        if (etiquetteText != null)
            etiquetteText.text = libelle;
    }
}