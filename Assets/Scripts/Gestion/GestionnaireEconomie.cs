using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// Gère l'économie du jeu.
/// </summary>
public class GestionnaireEconomie : MonoBehaviour
{
    #region Événements

    /// <summary>
    /// Déclenché lorsque le revenu total est modifié.
    /// </summary>
    public event Action<int> RevenuModifie;

    /// <summary>
    /// Déclenché lorsqu'un cycle de revenus est terminé.
    /// </summary>
    public event Action<int> CycleTermine;

    #endregion

    #region Paramètres

    // Économie
    [SerializeField, Tooltip("Durée en secondes entre chaque cycle de revenus.")]
    private float dureeCycle = 6f;

    [SerializeField, Tooltip("Montant des impôts générés par habitant.")]
    private float tauxImposition = 2f;

    // Gestionnaires
    private GestionnaireJeu gestionnaireJeu;

    // État de la partie
    private bool partieEnCours;

    #endregion

    #region Propriétés

    // Instance
    public static GestionnaireEconomie Instance { get; private set; }

    // Revenus

    /// <summary>
    /// Revenu généré par l'ensemble des bâtiments.
    /// </summary>
    public int RevenuBatiments { get; private set; }

    /// <summary>
    /// Revenu total provenant des bâtiments et des impôts.
    /// </summary>
    public int RevenuTotal => RevenuBatiments + CalculerImpots();

    // Impôts

    /// <summary>
    /// Taux d'imposition appliqué à chaque habitant.
    /// </summary>
    public float TauxImposition => tauxImposition;

    #endregion

    #region Cycle de vie Unity

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        RevenuBatiments = 0;
    }

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;
        gestionnaireJeu.PopulationModifie += SurPopulationModifiee;

        partieEnCours = true;
        StartCoroutine(CycleRevenus());
    }

    private void OnDestroy()
    {
        if (gestionnaireJeu != null)
            gestionnaireJeu.PopulationModifie -= SurPopulationModifiee;
    }

    #endregion

    #region Revenus et cycles

    /// <summary>
    /// Ajoute un montant aux revenus générés par les bâtiments.
    /// </summary>
    /// <param name="montant">Montant à ajouter aux revenus.</param>
    public void AjouterRevenu(int montant)
    {
        RevenuBatiments += montant;
        RevenuModifie?.Invoke(RevenuTotal);
    }

    /// <summary>
    /// Exécute les cycles de revenus tant que la partie est en cours.
    /// </summary>
    /// <returns>Une attente correspondant à la durée de chaque cycle.</returns>
    private IEnumerator CycleRevenus()
    {
        while (partieEnCours)
        {
            yield return new WaitForSeconds(dureeCycle);

            int montant = RevenuTotal;

            if (montant >= 0)
                gestionnaireJeu.Gagner(montant);
            else
                gestionnaireJeu.Depenser(-montant);

            CycleTermine?.Invoke(montant);
        }
    }

    /// <summary>
    /// Arrête l'exécution des cycles de revenus.
    /// </summary>
    public void ArreterCycles()
    {
        partieEnCours = false;
    }

    #endregion

    #region Impôts et population

    /// <summary>
    /// Définit le taux d'imposition et actualise le revenu total.
    /// </summary>
    /// <param name="taux">Nouveau taux d'imposition.</param>
    public void DefinirTauxImposition(float taux)
    {
        tauxImposition = taux;
        RevenuModifie?.Invoke(RevenuTotal);
    }

    /// <summary>
    /// Calcule les impôts générés à partir de la population actuelle.
    /// </summary>
    /// <returns>Le montant total des impôts.</returns>
    private int CalculerImpots()
    {
        if (gestionnaireJeu == null)
            return 0;

        return Mathf.RoundToInt(gestionnaireJeu.Population * tauxImposition);
    }

    /// <summary>
    /// Actualise le revenu total lorsque la population change.
    /// </summary>
    /// <param name="population">Nouvelle population de la ville.</param>
    private void SurPopulationModifiee(int population)
    {
        RevenuModifie?.Invoke(RevenuTotal);
    }

    #endregion
}