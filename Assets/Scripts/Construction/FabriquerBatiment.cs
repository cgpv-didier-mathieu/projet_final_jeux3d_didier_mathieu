using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Gère le placement des bâtiments sur la carte, notamment leur déplacement et leur validation avant placement.
/// </summary>
/// <remarks>
/// Classe inspirée de la classe FabriqueTour des notes de cours d'Alexandre Ouellet, adaptée aux bâtiments
/// du simulateur de ville.
/// Source : <see href="https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/">420-5A4-VI Jeux 3D - Positionner les tours</see>.
/// </remarks>
public class FabriquerBatiment : MonoBehaviour
{
    #region Événements

    /// <summary>
    /// Déclenché lorsqu'un placement de bâtiment commence.
    /// </summary>
    /// <remarks>
    /// Inspiré de FabriquerRoute.cs
    /// </remarks>
    public event System.Action PlacementCommence;

    #endregion

    #region Paramètres

    // Gestionnaires
    [SerializeField, Tooltip("Gestionnaire des routes.")]
    private FabriquerRoute fabriquerRoute;

    [SerializeField, Tooltip("Gestionnaire des sons.")]
    private GestionnaireSons gestionnaireSons;

    private GestionnaireJeu gestionnaireJeu;
    private GestionnaireEconomie gestionnaireEconomie;

    // Interface
    [SerializeField, Tooltip("Interface du jeu.")]
    private InterfaceJeu menuConstruction;

    // Grille
    [SerializeField, Tooltip("Grille de placement")]
    private GrilleConstruction grille;

    private Vector2Int casesOccupees;

    // Données bâtiment
    private DonneesBatiments donneesBatiment;
    private bool batimentUniqueConstruit = false;

    // Placement en cours
    private GameObject batimentEnPlacement;
    private bool placementValide;
    private ValidateurPlacement validation;

    #endregion

    #region Propriétés

    /// <summary>
    /// Indique si un bâtiment est actuellement en cours de placement.
    /// </summary>
    public bool EstEnPlacement => batimentEnPlacement != null;

    #endregion

    #region Cycle de vie Unity

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;
        gestionnaireEconomie = GestionnaireEconomie.Instance;
    }

    #endregion

    #region Début du placement

    /// <summary>
    /// Choisit le bâtiment à construire et commence son placement.
    /// </summary>
    /// <param name="prefab">Le prefab du bâtiment choisi par le joueur.</param>
    public void AssignerBatimentPrefab(DonneesBatiments donnees)
    {
        fabriquerRoute.AnnulerModeRoute();

        if (donnees.EstUnique && batimentUniqueConstruit)
            return;

        menuConstruction.DeselectionnerBouton();
        AnnulerPlacementEnCours();
        donneesBatiment = donnees;
        CommencerPlacement();
    }

    /// <summary>
    /// Instancie le bâtiment et abonne les méthodes aux actions de la souris (déplacement, clic gauche et clic droit).
    /// </summary>
    /// <remarks>
    /// Inspiré des notes de cours d'Alexandre Ouellet.
    /// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/
    /// </remarks>
    public void CommencerPlacement()
    {
        PlacementCommence?.Invoke();
        batimentEnPlacement = Instantiate(donneesBatiment.Prefab);

        Batiment batiment = batimentEnPlacement.GetComponent<Batiment>();
        batiment.AssignerGrille(grille);
        batiment.AssignerDonnees(donneesBatiment);

        batiment.Initialiser();

        casesOccupees = batiment.ObtenirCasesOccupees();

        validation = batimentEnPlacement.GetComponent<ValidateurPlacement>();

        menuConstruction.AfficherGrille();

        InputActionAsset actions = gestionnaireJeu.Controles.actions;
        actions["DeplacerSouris"].performed += SuivreSouris;
        actions["ClicGauche"].canceled += PlacerBatiment;
        actions["ClicDroit"].performed += AnnulerPlacement;
        actions["TournerBatiment"].performed += TournerBatiment;
    }

    #endregion

    #region Déplacement et pose

    /// <summary>
    /// Déplace le bâtiment en cours de placement à la position de la souris sur la carte.
    /// Ne fait rien si la souris est au-dessus de l'interface.
    /// </summary>
    /// <remarks>
    /// Inspiré des notes de cours d'Alexandre Ouellet.
    /// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/
    /// </remarks>
    /// <param name="contexte">Le contexte de l'action de déplacement de la souris.</param>
    public void SuivreSouris(InputAction.CallbackContext contexte)
    {
        if (SourisSurUI())
            return;

        Vector2 positionSouris = contexte.ReadValue<Vector2>();
        Ray rayon = gestionnaireJeu.CameraPrincipale.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(rayon, out RaycastHit infoRaycast, float.MaxValue, LayerMask.GetMask("Map")))
        {
            batimentEnPlacement.transform.position = grille.ObtenirPositionAlignee(infoRaycast.point, casesOccupees.x, casesOccupees.y);

            bool horsLimites = !grille.EstDansLimites(batimentEnPlacement.transform.position, casesOccupees.x, casesOccupees.y);

            validation.DefinirHorsLimites(horsLimites);
        }
    }

    /// <summary>
    /// Place le bâtiment à la position pointée par la souris et termine le placement.
    /// </summary>
    /// <remarks>
    /// Inspiré des notes de cours d'Alexandre Ouellet.
    /// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/
    /// </remarks>
    /// <param name="contexte">Le contexte de l'action du clic gauche.</param>
    public void PlacerBatiment(InputAction.CallbackContext contexte)
    {
        if (SourisSurUI())
            return;

        if (!validation.PeutEtrePlace())
            return;

        if (!gestionnaireJeu.PeutPayer(donneesBatiment.Cout))
            return;

        Vector2 positionSouris = Mouse.current.position.ReadValue();
        Ray rayon = gestionnaireJeu.CameraPrincipale.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(rayon, out RaycastHit infoRaycast, Mathf.Infinity, LayerMask.GetMask("Map")))
        {

            batimentEnPlacement.transform.position = grille.ObtenirPositionAlignee(infoRaycast.point, casesOccupees.x, casesOccupees.y);

            gestionnaireJeu.Depenser(donneesBatiment.Cout);
            gestionnaireJeu.AjouterHabitants(donneesBatiment.NouveauxHabitants);
            gestionnaireEconomie.AjouterRevenu(donneesBatiment.RevenuParCycle);

            if (donneesBatiment.EstUnique)
                batimentUniqueConstruit = true;

            validation.enabled = false;
            if (donneesBatiment.EstUnique)
                batimentEnPlacement.GetComponent<Batiment>().Detruit += SurUniqueDetruit;

            batimentEnPlacement.GetComponent<Batiment>().Placer();
            gestionnaireSons.JouerSonPlacement();
            batimentEnPlacement = null;
            menuConstruction.DeselectionnerBouton();
            menuConstruction.MasquerGrille();
            DesabonnerEvenements();
        }
    }

    /// <summary>
    /// Fait pivoter le bâtiment en cours de placement de 90 degrés et ajuste les dimensions des cases occupées.
    /// </summary>
    /// <param name="contexte">Contexte de l'action de rotation du bâtiment.</param>
    public void TournerBatiment(InputAction.CallbackContext contexte)
    {
        if (batimentEnPlacement == null)
            return;

        batimentEnPlacement.transform.Rotate(0f, 90f, 0f);
        casesOccupees = new Vector2Int(casesOccupees.y, casesOccupees.x);
    }

    #endregion

    #region Annulation et désabonnement

    /// <summary>
    /// Détruit le bâtiment en cours de placement, s'il y en a un, et désélectionne le bouton du menu.
    /// </summary>
    public void AnnulerPlacementEnCours()
    {
        if (batimentEnPlacement != null)
        {
            Destroy(batimentEnPlacement);
            batimentEnPlacement = null;
            menuConstruction.DeselectionnerBouton();
            menuConstruction.MasquerGrille();
            DesabonnerEvenements();
        }
    }

    /// <summary>
    /// Annule le placement du bâtiment lors du clic droit et se désabonne des événements.
    /// </summary>
    /// <remarks>
    /// Inspiré des notes de cours d'Alexandre Ouellet.
    /// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/
    /// </remarks>
    /// <param name="contexte">Le contexte de l'action du clic droit.</param>
    public void AnnulerPlacement(InputAction.CallbackContext contexte)
    {
        AnnulerPlacementEnCours();
        DesabonnerEvenements();
    }

    /// <summary>
    /// Se désabonne des événements liés au placement du bâtiment.
    /// </summary>
    /// <remarks>
    /// Auteur : Alexandre Ouellet.
    /// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/
    /// </remarks>
    private void DesabonnerEvenements()
    {
        if (gestionnaireJeu.Controles == null)
            return;

        InputActionAsset actions = gestionnaireJeu.Controles.actions;
        actions["DeplacerSouris"].performed -= SuivreSouris;
        actions["ClicGauche"].canceled -= PlacerBatiment;
        actions["ClicDroit"].performed -= AnnulerPlacement;
        actions["TournerBatiment"].performed -= TournerBatiment;
    }

    #endregion

    #region Bâtiment unique

    /// <summary>
    /// Réinitialise l'état de construction lorsqu'un bâtiment unique est détruit.
    /// </summary>
    /// <param name="batiment">Bâtiment unique qui vient d'être détruit.</param>
    private void SurUniqueDetruit(Batiment batiment)
    {
        batimentUniqueConstruit = false;
        batiment.Detruit -= SurUniqueDetruit;
    }

    #endregion

    #region Interface utilisateur

    /// <summary>
    /// Vérifie si la souris se trouve au-dessus d'un élément de l'interface.
    /// Cette fonction a été générée par IA, car les exemples trouvés en ligne étaient désuets et ne fonctionnaient pas.
    /// </summary>
    /// <remarks>
    /// Code généré par : Anthropic. (2026). Claude Sonnet 5.5 (version du 18 novembre 2026) [Modèle massif
    /// de langage]. https://claude.ai
    /// </remarks>
    /// <returns>True si la souris est au-dessus de l'interface, sinon false.</returns>
    public bool SourisSurUI()
    {
        PointerEventData donnees = new PointerEventData(EventSystem.current);
        donnees.position = Mouse.current.position.ReadValue();

        List<RaycastResult> resultats = new List<RaycastResult>();
        EventSystem.current.RaycastAll(donnees, resultats);

        return resultats.Count > 0;
    }

    #endregion
}