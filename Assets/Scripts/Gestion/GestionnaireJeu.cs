using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// Gère les ressources principales de la ville, notamment l'argent et la population.
/// </summary>
public class GestionnaireJeu : MonoBehaviour
{
    #region Événements

    /// <summary>
    /// Déclenché lorsque la quantité d'argent du joueur est modifiée.
    /// </summary>
    public event Action<int> ArgentModifie;

    /// <summary>
    /// Déclenché lorsque la population de la ville est modifiée.
    /// </summary>
    public event Action<int> PopulationModifie;

    #endregion

    #region Paramètres

    // Économie
    [SerializeField, Tooltip("Quantité d'argent disponible au début de la partie.")]
    private int argentDepart = 2000;

    #endregion

    #region Propriétés

    // Instance
    public static GestionnaireJeu Instance { get; private set; }

    // Références
    [field: SerializeField, Tooltip("Référence au PlayerInput pour gérer les entrées")]
    public PlayerInput Controles { get; private set; }

    [field: SerializeField, Tooltip("Référence à la caméra principale")]
    public Camera CameraPrincipale { get; private set; }

    // Ressources de la ville

    /// <summary>
    /// Quantité actuelle d'argent disponible pour le joueur.
    /// </summary>
    public int Argent { get; private set; }

    /// <summary>
    /// Nombre actuel d'habitants dans la ville.
    /// </summary>
    public int Population { get; private set; }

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

        Argent = argentDepart;

        Population = 0;
    }

    #endregion

    #region Argent

    /// <summary>
    /// Vérifie si le joueur possède suffisamment d'argent pour payer un montant.
    /// </summary>
    /// <param name="montant">Montant à vérifier.</param>
    /// <returns>True si le joueur peut payer, sinon false.</returns>
    public bool PeutPayer(int montant)
    {
        if (montant > Argent)
            return false;

        return true;
    }

    /// <summary>
    /// Retire un montant de l'argent du joueur si ses ressources sont suffisantes.
    /// </summary>
    /// <param name="montant">Montant à retirer.</param>
    public void Depenser(int montant)
    {
        if (!PeutPayer(montant))
            return;

        Argent -= montant;
        ArgentModifie?.Invoke(Argent);
    }

    /// <summary>
    /// Ajoute un montant à l'argent du joueur et actualise l'événement associé.
    /// </summary>
    /// <param name="montant">Montant à ajouter.</param>
    public void Gagner(int montant)
    {
        Argent += montant;
        ArgentModifie?.Invoke(Argent);
    }

    #endregion

    #region Population

    /// <summary>
    /// Modifie la population de la ville et actualise l'événement associé.
    /// </summary>
    /// <param name="population">Nombre d'habitants à ajouter ou à retirer.</param>
    public void AjouterHabitants(int population)
    {
        Population += population;
        PopulationModifie?.Invoke(Population);
    }

    #endregion
}