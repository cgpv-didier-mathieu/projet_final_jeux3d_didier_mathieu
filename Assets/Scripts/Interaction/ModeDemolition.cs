using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Mode démolition. Le joueur clique sur un bâtiment ou une route et confirme sa destruction.
/// Un indicateur visuel est affiché tant que le mode est actif.
/// </summary>
public class ModeDemolition : MonoBehaviour
{
    #region Paramètres

    // Gestionnaires
    [SerializeField, Tooltip("Gestionnaire des routes.")]
    private FabriquerRoute fabriquerRoute;

    [SerializeField, Tooltip("Gestionnaire des bâtiments (sert à ignorer les clics sur l'UI).")]
    private FabriquerBatiment fabriquerBatiment;

    private GestionnaireJeu gestionnaireJeu;

    // Interface
    [SerializeField, Tooltip("Panneau de confirmation.")]
    private GameObject panneau;

    [SerializeField, Tooltip("Texte de la question.")]
    private TextMeshProUGUI texteQuestion;

    [SerializeField, Tooltip("Filtre rouge et texte affichés pendant le mode démolition.")]
    private GameObject indicateurMode;

    // Cible de démolition
    private Batiment batimentCible;
    private int groupeRouteCible;

    #endregion

    #region Propriétés

    /// <summary>
    /// Indique si le mode démolition est actuellement actif.
    /// </summary>
    public bool ModeActif { get; private set; }

    #endregion

    #region Cycle de vie Unity

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;

        InputActionAsset actions = gestionnaireJeu.Controles.actions;
        actions["ClicGauche"].performed += DetecterCible;
        actions["ClicDroit"].performed += QuitterMode;

        fabriquerBatiment.PlacementCommence += DesactiverMode;
        fabriquerRoute.PlacementCommence += DesactiverMode;

        panneau.SetActive(false);
        indicateurMode.SetActive(false);
    }

    private void OnDestroy()
    {
        if (fabriquerBatiment != null)
            fabriquerBatiment.PlacementCommence -= DesactiverMode;

        if (fabriquerRoute != null)
            fabriquerRoute.PlacementCommence -= DesactiverMode;

        if (gestionnaireJeu != null && gestionnaireJeu.Controles != null)
        {
            InputActionAsset actions = gestionnaireJeu.Controles.actions;
            actions["ClicGauche"].performed -= DetecterCible;
            actions["ClicDroit"].performed -= QuitterMode;
        }
    }

    #endregion

    #region Activation du mode

    /// <summary>
    /// Appelé par le bouton « Démolition ».
    /// </summary>
    public void ActiverMode()
    {
        fabriquerRoute.AnnulerModeRoute();
        fabriquerBatiment.AnnulerPlacementEnCours();

        ModeActif = true;
        indicateurMode.SetActive(true);
    }

    /// <summary>
    /// Quitte le mode démolition, ferme le panneau et cache l'indicateur.
    /// </summary>
    public void DesactiverMode()
    {
        ModeActif = false;
        ReinitialiserCible();
        panneau.SetActive(false);
        indicateurMode.SetActive(false);
    }

    /// <summary>
    /// Quitte le mode démolition avec le clic droit.
    /// Si le panneau de confirmation est ouvert, le premier clic droit ferme seulement le panneau.
    /// </summary>
    private void QuitterMode(InputAction.CallbackContext contexte)
    {
        if (!ModeActif)
            return;

        if (panneau.activeSelf)
        {
            Annuler();
            return;
        }

        DesactiverMode();
    }

    #endregion

    #region Sélection de la cible

    /// <summary>
    /// Cherche un bâtiment, puis une route, sous la souris et demande confirmation.
    /// Méthode partiellement générée par : Anthropic. (2026). Claude Sonnet 5.5 (décembre 2026) [Modèle massif
    /// de langage]. https://claude.ai
    /// </summary>
    private void DetecterCible(InputAction.CallbackContext contexte)
    {
        if (!ModeActif || panneau.activeSelf)
            return;

        // Ignore les clics si un autre mode est en cours.
        if (fabriquerRoute.ModeRouteActif || fabriquerBatiment.EstEnPlacement)
            return;

        if (fabriquerBatiment.SourisSurUI())
            return;

        Ray rayon = gestionnaireJeu.CameraPrincipale.ScreenPointToRay(Mouse.current.position.ReadValue());

        // 1. Un bâtiment ? (même couche que SelectionBatiment)
        if (Physics.Raycast(rayon, out RaycastHit infosBatiment, Mathf.Infinity, LayerMask.GetMask("Batiment")))
        {
            Batiment batiment = infosBatiment.collider.GetComponentInParent<Batiment>();

            if (batiment != null && batiment.EstPlace)
            {
                ReinitialiserCible();
                batimentCible = batiment;
                texteQuestion.text = $"Voulez-vous vraiment détruire {batiment.NomBatiment} ?";
                panneau.SetActive(true);
                return;
            }
        }

        // 2. Sinon, une route ?
        if (Physics.Raycast(rayon, out RaycastHit infosRoute))
        {
            Route route = infosRoute.collider.GetComponentInParent<Route>();

            if (route != null)
            {
                ReinitialiserCible();
                groupeRouteCible = route.Groupe;
                texteQuestion.text = "Voulez-vous vraiment détruire ce tracé de route ?";
                panneau.SetActive(true);
            }
        }
    }

    /// <summary>
    /// Réinitialise la cible de démolition en supprimant toute sélection actuelle.
    /// </summary>
    private void ReinitialiserCible()
    {
        batimentCible = null;
        groupeRouteCible = 0;
    }

    #endregion

    #region Confirmation

    /// <summary>
    /// Appelé par le bouton « Oui ».
    /// </summary>
    public void Confirmer()
    {
        if (batimentCible != null)
            batimentCible.Detruire();
        else if (groupeRouteCible > 0)
            fabriquerRoute.DetruireGroupe(groupeRouteCible);

        ReinitialiserCible();
        panneau.SetActive(false);
    }

    /// <summary>
    /// Appelé par le bouton « Non ».
    /// </summary>
    public void Annuler()
    {
        ReinitialiserCible();
        panneau.SetActive(false);
    }

    #endregion
}