// ============================================================
// SOURCE : Code entièrement généré par : Anthropic. (2026). Claude (version Sonnet 5.5, 19 décembre 2026) [Modèle massif de langage]. 
// Lien : https://claude.ai
// Date    : 2026-12-19
// Modifications : aucune
// Utilisation dans mon projet : Placement des routes.
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Gère le tracé temporaire des routes sur la carte.
/// Le joueur doit confirmer le tracé avant que les routes deviennent définitives.
/// </summary>
public class FabriquerRoute : MonoBehaviour
{
    public event System.Action PlacementCommence;

    [SerializeField, Tooltip("Données de la route.")]
    private DonneesBatiments donneesRoute;

    [SerializeField, Tooltip("Prefab de la route en coin.")]
    private GameObject prefabCoin;

    [SerializeField, Tooltip("Rotation de base du prefab coin.")]
    private float rotationBaseCoin = 0f;

    [SerializeField, Tooltip("Grille de placement.")]
    private GrilleConstruction grille;

    [SerializeField, Tooltip("Interface du jeu.")]
    private InterfaceJeu menuConstruction;

    [SerializeField, Tooltip("Panneau de confirmation de construction.")]
    private GameObject panneauConfirmation;

    [SerializeField, Tooltip("Texte du panneau de confirmation qui affiche le coût.")]
    private TextMeshProUGUI texteCout;

    [SerializeField, Tooltip("")]
    private GestionnaireSons gestionnaireSons;

    private GestionnaireJeu gestionnaireJeu;

    private bool modeRouteActif = false;

    // AJOUT PERSONNEL : numéro du dernier tracé confirmé (sert à détruire un tracé complet).
    private int compteurTrace = 0;

    // AJOUT PERSONNEL : permet à DemolitionRoute de savoir si le mode route est actif.
    public bool ModeRouteActif => modeRouteActif;
    private bool estEnTrainDeTracer = false;

    // Routes déjà construites.
    private readonly Dictionary<Vector2Int, GameObject> routesPlacees =
        new Dictionary<Vector2Int, GameObject>();

    // Routes temporaires du tracé actuel.
    private readonly Dictionary<Vector2Int, GameObject> routesApercus =
        new Dictionary<Vector2Int, GameObject>();

    // Direction des routes temporaires.
    private readonly Dictionary<Vector2Int, Vector2Int> directionsApercus =
        new Dictionary<Vector2Int, Vector2Int>();

    // Cases qui contiennent un coin temporaire.
    private readonly HashSet<Vector2Int> coinsApercus =
        new HashSet<Vector2Int>();

    // Coordonnées de la première et de la dernière case.
    private Vector2Int premieresCoordonnees;
    private Vector2Int dernieresCoordonnees;

    // Direction du premier déplacement.
    private Vector2Int premierPas = Vector2Int.zero;

    private Vector2Int pasPrecedent = Vector2Int.zero;

    private bool possedeDerniereCase = false;
    private bool boucleFermee = false;

    private float hauteurTrace;
    private int coutTrace = 0;

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;

        if (panneauConfirmation != null)
            panneauConfirmation.SetActive(false);
    }

    /// <summary>
    /// Active le mode de construction des routes.
    /// </summary>
    public void CommencerPlacement()
    {
        PlacementCommence?.Invoke();

        DesabonnerEvenements();

        AnnulerRoute();

        modeRouteActif = true;

        menuConstruction.AfficherGrille();

        InputActionAsset actions = gestionnaireJeu.Controles.actions;

        actions["ClicGauche"].started += DebuterTrace;
        actions["ClicGauche"].canceled += TerminerTrace;
        actions["DeplacerSouris"].performed += SuivreSouris;
        actions["ClicDroit"].performed += AnnulerPlacement;
    }

    /// <summary>
    /// Désactive complètement le mode route.
    /// </summary>
    public void AnnulerModeRoute()
    {
        if (!modeRouteActif)
            return;

        AnnulerRoute();

        modeRouteActif = false;
        estEnTrainDeTracer = false;

        menuConstruction.MasquerGrille();
        menuConstruction.DeselectionnerBouton();

        DesabonnerEvenements();
    }

    /// <summary>
    /// Se désabonne des événements du joueur.
    /// </summary>
    private void DesabonnerEvenements()
    {
        if (gestionnaireJeu == null ||
            gestionnaireJeu.Controles == null)
            return;

        InputActionAsset actions = gestionnaireJeu.Controles.actions;

        actions["ClicGauche"].started -= DebuterTrace;
        actions["ClicGauche"].canceled -= TerminerTrace;
        actions["DeplacerSouris"].performed -= SuivreSouris;
        actions["ClicDroit"].performed -= AnnulerPlacement;
    }

    /// <summary>
    /// Réinitialise les informations du tracé.
    /// </summary>
    private void ReinitialiserTrace()
    {
        possedeDerniereCase = false;
        premierPas = Vector2Int.zero;
        pasPrecedent = Vector2Int.zero;
        boucleFermee = false;
    }

    /// <summary>
    /// Commence un nouveau tracé.
    /// </summary>
    private void DebuterTrace(InputAction.CallbackContext contexte)
    {
        if (!modeRouteActif)
            return;

        if (panneauConfirmation != null &&
            panneauConfirmation.activeSelf)
            return;

        if (SourisSurUI())
            return;

        AnnulerRoute();

        estEnTrainDeTracer = true;

        if (Mouse.current != null)
            TenterPoserRoutes(Mouse.current.position.ReadValue());
    }

    /// <summary>
    /// Termine le tracé et demande une confirmation.
    /// </summary>
    private void TerminerTrace(InputAction.CallbackContext contexte)
    {
        if (!estEnTrainDeTracer)
            return;

        estEnTrainDeTracer = false;

        ReinitialiserTrace();

        if (routesApercus.Count > 0 && panneauConfirmation != null)
        {
            // AJOUT PERSONNEL : affiche le coût avant la confirmation.
            if (texteCout != null)
                texteCout.text = $"Construire {routesApercus.Count} routes pour {coutTrace} $ ?";

            panneauConfirmation.SetActive(true);
        }
    }

    /// <summary>
    /// Suit les déplacements de la souris.
    /// </summary>
    private void SuivreSouris(InputAction.CallbackContext contexte)
    {
        if (!estEnTrainDeTracer)
            return;

        TenterPoserRoutes(contexte.ReadValue<Vector2>());
    }

    /// <summary>
    /// Annule le placement avec le clic droit.
    /// </summary>
    private void AnnulerPlacement(InputAction.CallbackContext contexte)
    {
        if (panneauConfirmation != null &&
            panneauConfirmation.activeSelf)
        {
            AnnulerRoute();
        }
        else
        {
            AnnulerModeRoute();
        }
    }

    /// <summary>
    /// Trouve les cases traversées par la souris.
    /// </summary>
    private void TenterPoserRoutes(Vector2 positionEcran)
    {
        if (boucleFermee)
            return;

        Ray rayon = gestionnaireJeu.CameraPrincipale.ScreenPointToRay(positionEcran);

        if (!Physics.Raycast(
            rayon,
            out RaycastHit infoRaycast,
            float.MaxValue,
            LayerMask.GetMask("Map")))
            return;

        Vector3 positionCase = grille.ObtenirPositionAlignee(
            infoRaycast.point, 1, 1);

        Vector2Int cible = ObtenirCoordonneesCase(positionCase);

        hauteurTrace = positionCase.y;

        if (!possedeDerniereCase)
        {
            TenterPoserCase(cible, Vector2Int.zero);
            return;
        }

        while (cible != dernieresCoordonnees)
        {
            Vector2Int pas = ObtenirPas(cible - dernieresCoordonnees);

            Vector2Int prochaineCase = dernieresCoordonnees + pas;

            // Vérifie si le tracé revient sur sa première case.
            if (prochaineCase == premieresCoordonnees)
            {
                FermerBoucle(pas);
                return;
            }

            if (!TenterPoserCase(prochaineCase, pas))
                return;
        }
    }

    /// <summary>
    /// Ferme la boucle lorsque le joueur revient sur la première case.
    /// </summary>
    private void FermerBoucle(Vector2Int pas)
    {
        if (routesApercus.Count < 3)
            return;

        if (prefabCoin == null)
        {
            Debug.LogWarning("Le prefab de coin n'est pas assigné.");
            return;
        }

        // La première direction doit être connue.
        if (premierPas == Vector2Int.zero)
        {
            Debug.LogWarning("Impossible de fermer la boucle : direction initiale inconnue.");
            return;
        }

        // Direction du dernier segment vers la première case.
        Vector2Int directionRetour = pas * -1;

        // Les deux directions doivent former un angle droit.
        int produitScalaire =
            premierPas.x * directionRetour.x +
            premierPas.y * directionRetour.y;

        if (produitScalaire != 0)
        {
            Debug.LogWarning("Impossible de fermer la boucle : les directions ne forment pas un angle droit.");
            return;
        }

        // Transforme la dernière route en coin si nécessaire.
        MettreAJourDerniereRoute(pas);

        // Récupère la première route.
        GameObject ancienneRoute = routesApercus[premieresCoordonnees];

        Vector3 positionPremiereRoute = ancienneRoute.transform.position;

        // Détruit l'ancienne route droite.
        Destroy(ancienneRoute);

        // Crée le coin avec les deux directions qui doivent se rejoindre.
        Quaternion rotationPremierCoin =
            ObtenirRotationCoin(directionRetour, premierPas);

        GameObject premierCoin = Instantiate(
            prefabCoin,
            positionPremiereRoute,
            rotationPremierCoin);

        routesApercus[premieresCoordonnees] = premierCoin;

        directionsApercus[premieresCoordonnees] = Vector2Int.zero;

        coinsApercus.Add(premieresCoordonnees);

        boucleFermee = true;

        Debug.Log(
            "Boucle de route fermée. Direction initiale : " +
            premierPas + " | Direction retour : " + directionRetour);
    }

    /// <summary>
    /// Détermine la direction du déplacement.
    /// </summary>
    private Vector2Int ObtenirPas(Vector2Int difference)
    {
        if (Mathf.Abs(difference.x) >= Mathf.Abs(difference.y))
        {
            return new Vector2Int(
                (int)Mathf.Sign(difference.x), 0);
        }

        return new Vector2Int(
            0, (int)Mathf.Sign(difference.y));
    }

    /// <summary>
    /// Prépare une route temporaire sur une case.
    /// </summary>
    private bool TenterPoserCase(Vector2Int coordonnees, Vector2Int pas)
    {
        Vector3 position = ObtenirPositionCase(coordonnees);

        if (routesPlacees.ContainsKey(coordonnees))
            return false;

        if (routesApercus.ContainsKey(coordonnees))
            return false;

        if (!CaseEstLibre(position, coordonnees))
            return false;

        if (!gestionnaireJeu.PeutPayer(
            coutTrace + donneesRoute.Cout))
        {
            Debug.LogWarning("Pas assez d'argent pour construire cette route.");
            return false;
        }

        // Mémorise la première case du tracé.
        if (!possedeDerniereCase)
        {
            premieresCoordonnees = coordonnees;
        }
        else
        {
            // Mémorise la direction de sortie de la première case.
            if (routesApercus.Count == 1)
            {
                premierPas = pas;
            }

            MettreAJourDerniereRoute(pas);
        }

        // Crée une route temporaire.
        GameObject route = Instantiate(
            donneesRoute.Prefab,
            position,
            ObtenirRotationDroite(pas));

        routesApercus.Add(coordonnees, route);
        directionsApercus.Add(coordonnees, pas);

        coutTrace += donneesRoute.Cout;

        dernieresCoordonnees = coordonnees;
        possedeDerniereCase = true;

        pasPrecedent = pas;

        return true;
    }

    /// <summary>
    /// Met à jour la route précédente selon la direction du tracé.
    /// </summary>
    private void MettreAJourDerniereRoute(Vector2Int pas)
    {
        if (coinsApercus.Contains(dernieresCoordonnees))
            return;

        // Première direction connue de cette route.
        if (pasPrecedent == Vector2Int.zero)
        {
            directionsApercus[dernieresCoordonnees] = pas;

            routesApercus[dernieresCoordonnees].transform.rotation =
                ObtenirRotationDroite(pas);

            return;
        }

        // Si la direction change, on remplace la route par un coin.
        if (pasPrecedent != pas && prefabCoin != null)
        {
            Vector3 position =
                routesApercus[dernieresCoordonnees].transform.position;

            Destroy(routesApercus[dernieresCoordonnees]);

            GameObject coin = Instantiate(
                prefabCoin,
                position,
                ObtenirRotationCoin(pasPrecedent * -1, pas));

            routesApercus[dernieresCoordonnees] = coin;

            directionsApercus[dernieresCoordonnees] =
                Vector2Int.zero;

            coinsApercus.Add(dernieresCoordonnees);
        }
        else
        {
            routesApercus[dernieresCoordonnees].transform.rotation =
                ObtenirRotationDroite(pas);

            directionsApercus[dernieresCoordonnees] = pas;
        }
    }

    /// <summary>
    /// Confirme et construit toutes les routes temporaires.
    /// </summary>
    public void ConfirmerRoute()
    {
        if (routesApercus.Count == 0)
        {
            AnnulerRoute();
            return;
        }

        if (!gestionnaireJeu.PeutPayer(coutTrace))
        {
            Debug.LogWarning("Pas assez d'argent pour confirmer la route.");
            return;
        }

        // AJOUT PERSONNEL : chaque tracé confirmé reçoit un numéro de groupe.
        compteurTrace++;

        foreach (KeyValuePair<Vector2Int, GameObject> route in routesApercus)
        {
            Vector2Int coordonnees = route.Key;
            GameObject objetRoute = route.Value;

            objetRoute.transform.position = ObtenirPositionCase(coordonnees);

            routesPlacees[coordonnees] = objetRoute;

            // AJOUT PERSONNEL : mémorise le groupe sur chaque segment.
            objetRoute.AddComponent<Route>().Groupe = compteurTrace;

            gestionnaireJeu.Depenser(donneesRoute.Cout);
        }

        routesApercus.Clear();
        directionsApercus.Clear();
        coinsApercus.Clear();

        coutTrace = 0;

        if (panneauConfirmation != null)
            panneauConfirmation.SetActive(false);

        ReinitialiserTrace();

        gestionnaireSons.JouerSonPlacement();
    }

    /// <summary>
    /// AJOUT PERSONNEL : détruit tous les segments d'un tracé confirmé.
    /// </summary>
    /// <param name="groupe">Le numéro du tracé à détruire.</param>
    public void DetruireGroupe(int groupe)
    {
        List<Vector2Int> aRetirer = new List<Vector2Int>();

        foreach (KeyValuePair<Vector2Int, GameObject> paire in routesPlacees)
        {
            Route route = paire.Value.GetComponent<Route>();

            if (route != null && route.Groupe == groupe)
            {
                Destroy(paire.Value);
                aRetirer.Add(paire.Key);
            }
        }

        // Libère les cases pour pouvoir reconstruire au même endroit.
        foreach (Vector2Int cle in aRetirer)
            routesPlacees.Remove(cle);
    }

    /// <summary>
    /// Annule le tracé temporaire sans dépenser d'argent.
    /// </summary>
    public void AnnulerRoute()
    {
        foreach (GameObject route in routesApercus.Values)
        {
            if (route != null)
                Destroy(route);
        }

        routesApercus.Clear();
        directionsApercus.Clear();
        coinsApercus.Clear();

        coutTrace = 0;

        estEnTrainDeTracer = false;

        ReinitialiserTrace();

        if (panneauConfirmation != null)
            panneauConfirmation.SetActive(false);
    }

    /// <summary>
    /// Convertit une position du monde en coordonnées de case.
    /// </summary>
    private Vector2Int ObtenirCoordonneesCase(Vector3 position)
    {
        float tailleCase = grille.ObtenirTailleCase();

        return new Vector2Int(
            Mathf.RoundToInt(position.x / tailleCase),
            Mathf.RoundToInt(position.z / tailleCase));
    }

    /// <summary>
    /// Convertit des coordonnées de case en position du monde.
    /// </summary>
    private Vector3 ObtenirPositionCase(Vector2Int coordonnees)
    {
        float tailleCase = grille.ObtenirTailleCase();

        return new Vector3(
            coordonnees.x * tailleCase,
            hauteurTrace,
            coordonnees.y * tailleCase);
    }

    /// <summary>
    /// Vérifie que la case est libre et dans les limites.
    /// </summary>
    private bool CaseEstLibre(
        Vector3 positionCase,
        Vector2Int coordonnees)
    {
        if (!grille.EstDansLimites(positionCase, 1, 1))
            return false;

        if (routesPlacees.ContainsKey(coordonnees) ||
            routesApercus.ContainsKey(coordonnees))
            return false;

        float moitie = grille.ObtenirTailleCase() / 2f * 0.9f;

        Vector3 centre = positionCase + Vector3.up;
        Vector3 demiTaille = new Vector3(moitie, 1f, moitie);

        Collider[] contacts = Physics.OverlapBox(
            centre, demiTaille);

        foreach (Collider contact in contacts)
        {
            if (contact.CompareTag("Batiment"))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Retourne la rotation d'une route droite.
    /// </summary>
    private Quaternion ObtenirRotationDroite(Vector2Int pas)
    {
        if (pas.x != 0)
            return Quaternion.Euler(0f, 90f, 0f);

        return Quaternion.identity;
    }

    /// <summary>
    /// Retourne la rotation d'un coin.
    /// </summary>
    private Quaternion ObtenirRotationCoin(
        Vector2Int premierCote,
        Vector2Int deuxiemeCote)
    {
        bool nord = premierCote == Vector2Int.up ||
                    deuxiemeCote == Vector2Int.up;

        bool est = premierCote == Vector2Int.right ||
                   deuxiemeCote == Vector2Int.right;

        bool sud = premierCote == Vector2Int.down ||
                   deuxiemeCote == Vector2Int.down;

        bool ouest = premierCote == Vector2Int.left ||
                     deuxiemeCote == Vector2Int.left;

        float angle = 0f;

        if (nord && est)
            angle = 0f;
        else if (est && sud)
            angle = 90f;
        else if (sud && ouest)
            angle = 180f;
        else if (ouest && nord)
            angle = 270f;

        return Quaternion.Euler(
            0f, angle + rotationBaseCoin, 0f);
    }

    /// <summary>
    /// Vérifie si la souris se trouve sur l'interface.
    /// </summary>
    private bool SourisSurUI()
    {
        if (EventSystem.current == null || Mouse.current == null)
            return false;

        PointerEventData donnees =
            new PointerEventData(EventSystem.current);

        donnees.position = Mouse.current.position.ReadValue();

        List<RaycastResult> resultats =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(donnees, resultats);

        return resultats.Count > 0;
    }

    private void OnDestroy()
    {
        DesabonnerEvenements();
    }
}