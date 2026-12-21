using System;
using UnityEngine;
using EtatsBatiment;

/// <summary>
/// Gère les dimensions d'un bâtiment et détermine le nombre de cases qu'il occupe sur la grille.
/// </summary>
/// /// <remarks>
/// La structure de la machine à états s'inspire des notes de cours d'Alexandre Ouellet.
/// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/gestion-etats-tour/
/// </remarks>
public class Batiment : MonoBehaviour
{
    #region Événements

    /// <summary>
    /// Déclenché lorsque le bâtiment change de niveau.
    /// </summary>
    public event Action<Batiment> NiveauModifie;

    /// <summary>
    /// Déclenché lorsque le bâtiment est détruit.
    /// </summary>
    public event Action<Batiment> Detruit;

    #endregion

    #region Paramètres

    // Références visuelles
    [SerializeField, Tooltip("Contrôleur d'animation de l'échafaudage utilisé pendant une amélioration.")]
    private Animator animatorEchafaudage;

    [SerializeField, Tooltip("Modèle visuel du bâtiment à son niveau initial.")]
    private Transform modeleInitial;

    private Renderer[] renderersNiveau1;
    private GameObject visuelActuel;

    // Grille
    private GrilleConstruction grille;
    private int largeurCases;
    private int profondeurCases;

    // Données bâtiment
    private DonneesBatiments donnees;

    // Revenu et habitants
    private int revenuActuel;
    private int habitantsActuels;
    private bool revenuSuspendu;

    // État
    private EtatBatiment etatActuel;

    #endregion

    #region Propriétés

    // Données bâtiment

    /// <summary>
    /// Nom du bâtiment provenant de ses données.
    /// </summary>
    public string NomBatiment => donnees.Nom;

    // État

    /// <summary>
    /// Indique si le bâtiment a été placé sur la grille.
    /// </summary>
    public bool EstPlace { get; private set; }

    // Amélioration

    /// <summary>
    /// Niveau actuel d'amélioration du bâtiment.
    /// </summary>
    public int Niveau { get; private set; } = 1;

    /// <summary>
    /// Indique si une demande d'amélioration est en cours.
    /// </summary>
    public bool AmeliorationDemandee { get; private set; }

    /// <summary>
    /// Données du niveau d'amélioration visé.
    /// </summary>
    public NiveauBatiment NiveauVise { get; private set; }

    /// <summary>
    /// Temps écoulé depuis le début de l'amélioration.
    /// </summary>
    public float TempsAmelioration { get; set; }

    /// <summary>
    /// Indique si le bâtiment peut être amélioré.
    /// </summary>
    public bool PeutEtreAmeliore => EstPlace && !AmeliorationDemandee && Niveau - 1 < donnees.Ameliorations.Length;

    #endregion

    #region Cycle de vie Unity

    private void Awake()
    {
        if (modeleInitial != null)
            renderersNiveau1 = modeleInitial.GetComponentsInChildren<Renderer>(true);
        else
            renderersNiveau1 = new Renderer[0]; 

        etatActuel = new EtatConstruction();
        etatActuel.OnEntrer(this);
    }

    private void Update()
    {
        EtatBatiment prochainEtat = etatActuel.OnExecuter(this);

        if (prochainEtat != etatActuel)
        {
            etatActuel.OnSortir(this);
            etatActuel = prochainEtat;
            etatActuel.OnEntrer(this);
        }
    }

    #endregion

    #region Grille et dimensions

    /// <summary>
    /// Initialise les dimensions du bâtiment en calculant le nombre de cases qu'il occupe.
    /// </summary>
    public void Initialiser()
    {
        CalculerCasesOccupees();
    }

    /// <summary>
    /// Calcule le nombre de cases occupées par le bâtiment à partir des dimensions de ses Renderer.
    /// </summary>
    /// <remarks>
    /// Code écrit par moi avec l'aide de l'IA pour comprendre les concepts utilisés.
    /// Documentation :
    /// <see href="https://docs.unity3d.com/ScriptReference/Component.GetComponentsInChildren.html">Unity - GetComponentsInChildren</see>.
    /// <see href="https://docs.unity3d.com/ScriptReference/Renderer-bounds.html">Unity - Renderer.bounds</see>.
    /// <see href="https://docs.unity3d.com/ScriptReference/Bounds.Encapsulate.html">Unity - Bounds.Encapsulate</see>.
    /// <see href="https://docs.unity3d.com/ScriptReference/Mathf.CeilToInt.html">Unity - Mathf.CeilToInt</see>.
    /// </remarks>
    private void CalculerCasesOccupees()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return;

        if (grille == null)
            return;

        Bounds limites = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            limites.Encapsulate(renderer.bounds);
        }

        largeurCases = Mathf.CeilToInt(limites.size.x / grille.ObtenirTailleCase());
        profondeurCases = Mathf.CeilToInt(limites.size.z / grille.ObtenirTailleCase());
    }

    /// <summary>
    /// Assigne la grille utilisée pour calculer les dimensions du bâtiment.
    /// </summary>
    /// <param name="grille">La grille de construction à utiliser.</param>
    public void AssignerGrille(GrilleConstruction grille)
    {
        this.grille = grille;
    }

    /// <summary>
    /// Retourne le nombre de cases occupées par le bâtiment.
    /// </summary>
    /// <returns>Le nombre de cases occupées en largeur et en profondeur.</returns>
    public Vector2Int ObtenirCasesOccupees()
    {
        return new Vector2Int(largeurCases, profondeurCases);
    }

    #endregion

    #region Données et placement

    /// <summary>
    /// Assigne les données du bâtiment et initialise ses revenus et sa population.
    /// </summary>
    /// <param name="donnees">Les données associées au bâtiment.</param>
    public void AssignerDonnees(DonneesBatiments donnees)
    {
        this.donnees = donnees;
        revenuActuel = donnees.RevenuParCycle;
        habitantsActuels = donnees.NouveauxHabitants;
    }

    /// <summary>
    /// Indique que le bâtiment a été placé sur la grille.
    /// </summary>
    public void Placer()
    {
        EstPlace = true;
    }

    #endregion

    #region Amélioration

    /// <summary>
    /// Retourne les données du prochain niveau d'amélioration disponible.
    /// </summary>
    /// <returns>Les données du prochain niveau ou null si aucun niveau n'est disponible.</returns>
    public NiveauBatiment ObtenirProchainNiveau()
    {
        if (Niveau - 1 >= donnees.Ameliorations.Length)
            return null;

        return donnees.Ameliorations[Niveau - 1];
    }

    /// <summary>
    /// Demande une amélioration du bâtiment si les conditions sont respectées et que le joueur peut la payer.
    /// </summary>
    /// <returns>True si l'amélioration a été demandée, sinon false.</returns>
    public bool Ameliorer()
    {
        if (!PeutEtreAmeliore)
            return false;

        NiveauBatiment cible = ObtenirProchainNiveau();
        GestionnaireJeu jeu = GestionnaireJeu.Instance;

        if (!jeu.PeutPayer(cible.CoutAmelioration))
            return false;

        jeu.Depenser(cible.CoutAmelioration);
        NiveauVise = cible;
        AmeliorationDemandee = true;
        return true;
    }

    /// <summary>
    /// Applique les changements associés au nouveau niveau du bâtiment (revenus et habitants).
    /// </summary>
    public void AppliquerNiveauVise()
    {
        if (NiveauVise == null)
            return;

        revenuSuspendu = false;

        GestionnaireJeu.Instance.AjouterHabitants(NiveauVise.NouveauxHabitants - habitantsActuels);

        revenuActuel = NiveauVise.RevenuParCycle;
        habitantsActuels = NiveauVise.NouveauxHabitants;
        GestionnaireEconomie.Instance.AjouterRevenu(revenuActuel);

        Niveau++;
        NiveauVise = null;
        AmeliorationDemandee = false;

        NiveauModifie?.Invoke(this);
    }

    #endregion

    #region Revenu et destruction

    /// <summary>
    /// Suspend les revenus générés par le bâtiment en retirant son revenu actuel du total de l'économie.
    /// </summary>
    public void SuspendreRevenu()
    {
        GestionnaireEconomie.Instance.AjouterRevenu(-revenuActuel);
        revenuSuspendu = true;
    }

    /// <summary>
    /// Retire les revenus et les habitants associés au bâtiment, déclenche son événement de destruction et supprime son objet.
    /// </summary>
    public void Detruire()
    {
        if (!revenuSuspendu)
            GestionnaireEconomie.Instance.AjouterRevenu(-revenuActuel);

        GestionnaireJeu.Instance.AjouterHabitants(-habitantsActuels);

        Detruit?.Invoke(this);
        Destroy(gameObject);
    }

    /// <summary>
    /// Remplace le modèle visuel actuel du bâtiment par celui correspondant au niveau indiqué.
    /// </summary>
    /// <param name="niveau">Le niveau dont le modèle visuel doit être appliqué.</param>
    private void AppliquerApparence(NiveauBatiment niveau)
    {
        if (niveau.PrefabVisuel == null)
            return;

        foreach (Renderer rendu in renderersNiveau1)
        {
            rendu.enabled = false;
        }

        if (visuelActuel != null)
            Destroy(visuelActuel);

        visuelActuel = Instantiate(niveau.PrefabVisuel, transform);
    }

    #endregion

    #region Visuels

    /// <summary>
    /// Active l'animation de l'échafaudage pendant l'amélioration du bâtiment.
    /// </summary>
    public void AfficherEchafaudage()
    {
        if (animatorEchafaudage != null)
            animatorEchafaudage.SetBool("EnAmelioration", true);
    }

    /// <summary>
    /// Désactive l'animation de l'échafaudage lorsque l'amélioration est terminée.
    /// </summary>
    public void MasquerEchafaudage()
    {
        if (animatorEchafaudage != null)
            animatorEchafaudage.SetBool("EnAmelioration", false);
    }

    /// <summary>
    /// Applique le modèle visuel correspondant au niveau d'amélioration visé.
    /// </summary>
    public void AppliquerVisuelNiveauVise()
    {
        if (NiveauVise == null)
            return;

        AppliquerApparence(NiveauVise);
    }

    #endregion
}