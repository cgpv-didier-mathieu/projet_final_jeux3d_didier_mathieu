using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// 
/// </summary>
public class GestionnaireJeu : MonoBehaviour
{
    public event Action<int> ArgentModifie;
    public event Action<int> PopulationModifie;

    public static GestionnaireJeu Instance { get; private set; }

    [field: SerializeField, Tooltip("Référence au PlayerInput pour gérer les entrées")]
    public PlayerInput Controles { get; private set; }

    [field: SerializeField, Tooltip("Référence à la caméra principale")]
    public Camera CameraPrincipale { get; private set; }

    [SerializeField, Tooltip("")]
    private int argentDepart = 2000;

    public int Argent { get; private set; }

    public int Population { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        Argent = argentDepart;

        Population = 0;
    }

    public bool PeutPayer(int montant)
    {
        if (montant > Argent)
            return false;

        return true;
    }

    public void Depenser(int montant)
    {
        if (!PeutPayer(montant))
            return;

        Argent -= montant;
        ArgentModifie?.Invoke(Argent);
    }

    public void Gagner(int montant)
    {
        Argent += montant;
        ArgentModifie?.Invoke(Argent);
    }

    public void AjouterHabitants(int population)
    {
        Population += population;
        PopulationModifie?.Invoke(Population);
    }
}