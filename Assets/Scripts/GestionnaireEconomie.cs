using UnityEngine;
using System;
using System.Collections;

public class GestionnaireEconomie : MonoBehaviour
{
    public event Action<int> RevenuModifie;
    public event Action<int> CycleTermine;

    public static GestionnaireEconomie Instance { get; private set; }

    [SerializeField, Tooltip("")]
    private float dureeCycle = 10f;

    [SerializeField, Tooltip("")]
    private float tauxImposition = 2f;

    public int RevenuBatiments { get; private set; }

    public int RevenuTotal => RevenuBatiments + CalculerImpots();

    private GestionnaireJeu gestionnaireJeu;

    private bool partieEnCours;

    public float TauxImposition => tauxImposition;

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

    public void AjouterRevenu(int montant)
    {
        RevenuBatiments += montant;
        RevenuModifie?.Invoke(RevenuTotal);
    }

    public void ArreterCycles()
    {
        partieEnCours = false;
    }

    private int CalculerImpots()
    {
        if (gestionnaireJeu == null)
            return 0;

        return Mathf.RoundToInt(gestionnaireJeu.Population * tauxImposition);
    }

    private void SurPopulationModifiee(int population)
    {
        RevenuModifie?.Invoke(RevenuTotal);
    }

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

    public void DefinirTauxImposition(float taux)
    {
        tauxImposition = taux;
        RevenuModifie?.Invoke(RevenuTotal);
    }
}