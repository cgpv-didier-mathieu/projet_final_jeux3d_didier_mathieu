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
    /// 
    /// </summary>
    public event Action<Batiment> NiveauModifie;

    /// <summary>
    /// 
    /// </summary>
    public event Action<Batiment> Detruit;

    #endregion

    #region Paramètres

    // Références visuelles
    [SerializeField, Tooltip("")]
    private Animator animatorEchafaudage;

    [SerializeField, Tooltip("")]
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
    public string NomBatiment => donnees.Nom;

    // État
    public bool EstPlace { get; private set; }

    // Amélioration
    public int Niveau { get; private set; } = 1;
    public bool AmeliorationDemandee { get; private set; }
    public NiveauBatiment NiveauVise { get; private set; }
    public float TempsAmelioration { get; set; }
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
    /// 
    /// </summary>
    /// <param name="donnees"></param>
    public void AssignerDonnees(DonneesBatiments donnees)
    {
        this.donnees = donnees;
        revenuActuel = donnees.RevenuParCycle;
        habitantsActuels = donnees.NouveauxHabitants;
    }

    /// <summary>
    /// 
    /// </summary>
    public void Placer()
    {
        EstPlace = true;
    }

    #endregion

    #region Amélioration
    
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public NiveauBatiment ObtenirProchainNiveau()
    {
        if (Niveau - 1 >= donnees.Ameliorations.Length)
            return null;

        return donnees.Ameliorations[Niveau - 1];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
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
    /// 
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
    /// 
    /// </summary>
    public void SuspendreRevenu()
    {
        GestionnaireEconomie.Instance.AjouterRevenu(-revenuActuel);
        revenuSuspendu = true;
    }

    public void Detruire()
    {
        if (!revenuSuspendu)
            GestionnaireEconomie.Instance.AjouterRevenu(-revenuActuel);

        GestionnaireJeu.Instance.AjouterHabitants(-habitantsActuels);

        Detruit?.Invoke(this);
        Destroy(gameObject);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="niveau"></param>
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
    /// 
    /// </summary>
    public void AfficherEchafaudage()
    {
        if (animatorEchafaudage != null)
            animatorEchafaudage.SetBool("EnAmelioration", true);
    }

    /// <summary>
    /// 
    /// </summary>
    public void MasquerEchafaudage()
    {
        if (animatorEchafaudage != null)
            animatorEchafaudage.SetBool("EnAmelioration", false);
    }

    /// <summary>
    /// 
    /// </summary>
    public void AppliquerVisuelNiveauVise()
    {
        if (NiveauVise == null)
            return;

        AppliquerApparence(NiveauVise);
    }

    #endregion
}