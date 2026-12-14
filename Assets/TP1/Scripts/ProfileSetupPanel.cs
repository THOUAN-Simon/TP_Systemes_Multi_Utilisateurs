using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ProfileSetupPanel : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private string defaultTitle = "Choisissez votre profil";
    [SerializeField] private bool hideOnConfirm = true;

    [Header("Événements (après validation serveur)")]
    [SerializeField] private UnityEvent onChefAtelierConfirmed;
    [SerializeField] private UnityEvent onOperateurConfirmed;

    private ProfilJoueur localPlayer;

    private void OnEnable()
    {
        if (titleText != null && !string.IsNullOrEmpty(defaultTitle))
            titleText.text = defaultTitle;

        ProfilJoueur.OnLocalPlayerSpawned += BindLocalPlayer;
        if (ProfilJoueur.LocalInstance != null)
            BindLocalPlayer(ProfilJoueur.LocalInstance);
    }

    private void OnDisable()
    {
        ProfilJoueur.OnLocalPlayerSpawned -= BindLocalPlayer;
        UnbindLocalPlayer();
    }

    private void BindLocalPlayer(ProfilJoueur joueur)
    {
        UnbindLocalPlayer();
        localPlayer = joueur;
        localPlayer.OnProfilAttribue += HandleProfilAttribue;
        localPlayer.OnProfilRefuse += HandleProfilRefuse;
    }

    private void UnbindLocalPlayer()
    {
        if (localPlayer == null) return;
        localPlayer.OnProfilAttribue -= HandleProfilAttribue;
        localPlayer.OnProfilRefuse -= HandleProfilRefuse;
        localPlayer = null;
    }

    // À relier au OnClick() du bouton "Chef d'Atelier"
    public void SelectChefAtelier() => Demander(Profil.ChefAtelier);

    // À relier au OnClick() du bouton "Opérateur"
    public void SelectOperateur() => Demander(Profil.Operateur);

    private void Demander(Profil demande)
    {
        if (localPlayer == null)
        {
            if (titleText != null)
                titleText.text = "En attente de connexion au serveur...";
            return;
        }

        localPlayer.DemanderProfil(demande);
    }

    private void HandleProfilAttribue(Profil profil)
    {
        if (profil == Profil.ChefAtelier)
            onChefAtelierConfirmed?.Invoke();
        else if (profil == Profil.Operateur)
            onOperateurConfirmed?.Invoke();

        if (hideOnConfirm)
            gameObject.SetActive(false);
    }

    private void HandleProfilRefuse(string raison)
    {
        if (titleText != null)
            titleText.text = raison;
    }
}