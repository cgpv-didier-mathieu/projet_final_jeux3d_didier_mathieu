using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// Contrôle les éléments interactifs UI du menu du bas.
/// </summary>
public class InterfaceJeu : MonoBehaviour
{
    [SerializeField, Tooltip("Barre du bas principale.")]
    private GameObject panneauPrincipal;

    [SerializeField, Tooltip("Section du menu d'aide.")]
    private GameObject menuAide;

    [SerializeField, Tooltip("Grille de construction à afficher.")]
    private AffichageGrille affichageGrille;

    [SerializeField, Tooltip("Gestionnaire du placement des bâtiments.")]
    private FabriquerBatiment fabriquerBatiment;

    [SerializeField, Tooltip("Gestionnaire des routes.")]
    private FabriquerRoute fabriquerRoute;

    [SerializeField, Tooltip("Mode démolition.")]
    private ModeDemolition modeDemolition;

    // La barre d'en bas active (ex: service).
    private GameObject panneauActif;

    // Le composant Outline d'un bouton de la barre active.
    private Outline outlineActif;

    private bool aideActif;

    private GestionnaireJeu gestionnaireJeu;

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;

        panneauPrincipal.SetActive(true);
        menuAide.SetActive(true);
        aideActif = true;

        gestionnaireJeu.Controles.actions["MenuAide"].performed += BasculerMenuAide;
    }

    /// <summary>
    /// Ouvre un sous-menu et masque le panneau principal. Le sous-menu ouvert devient le panneau actif.
    /// </summary>
    /// <param name="sousMenu">Le sous-menu à afficher.</param>
    public void Ouvrir(GameObject sousMenu)
    {
        panneauPrincipal.SetActive(false);
        sousMenu.SetActive(true);
        panneauActif = sousMenu;
    }

    /// <summary>
    /// Masque le sous-menu actif et affiche le panneau principal.
    /// </summary>
    public void Retour()
    {
        fabriquerBatiment.AnnulerPlacementEnCours();

        if (fabriquerRoute != null)
            fabriquerRoute.AnnulerModeRoute();

        if (modeDemolition != null)
            modeDemolition.DesactiverMode();

        if (panneauActif != null)
        {
            panneauActif.SetActive(false);
            panneauActif = null;
        }
        panneauPrincipal.SetActive(true);
    }

    /// <summary>
    /// Sélectionne un bouton en activant son contour.
    /// </summary>
    /// <param name="bouton">Le bouton à mettre en évidence.</param>
    public void SelectionnerBouton(GameObject bouton)
    {
        DeselectionnerBouton();

        outlineActif = bouton.GetComponent<Outline>();

        if (outlineActif != null)
        {
            outlineActif.enabled = true;
        }
    }

    /// <summary>
    /// Désélectionne le bouton actif en désactivant son contour, s'il y en a un.
    /// </summary>
    public void DeselectionnerBouton()
    {
        if (outlineActif != null)
        {
            outlineActif.enabled = false;
            outlineActif = null;
        }
    }

    /// <summary>
    /// Active ou désactive l'affichage du menu d'aide.
    /// </summary>
    /// <param name="contexte">Le contexte de l'action déclenchée par l'utilisateur.</param>
    private void BasculerMenuAide(InputAction.CallbackContext contexte)
    {
        aideActif = !aideActif;
        menuAide.SetActive(aideActif);
    }

    /// <summary>
    /// Affiche la grille de construction.
    /// </summary>
    public void AfficherGrille()
    {
        affichageGrille.Afficher();
    }

    /// <summary>
    /// Masque la grille de construction.
    /// </summary>
    public void MasquerGrille()
    {
        affichageGrille.Masquer();
    }
}