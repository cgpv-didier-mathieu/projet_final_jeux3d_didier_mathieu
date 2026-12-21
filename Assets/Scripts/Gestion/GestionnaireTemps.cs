using UnityEngine;
using System;

/// <summary>
/// Gère le temps écoulé depuis le début de la partie et notifie les changements de secondes.
/// </summary>
public class GestionnaireTemps : MonoBehaviour
{
    #region Événements

    /// <summary>
    /// Déclenché lorsqu'une nouvelle seconde est atteinte.
    /// </summary>
    public event Action<int> TempsModifie;

    #endregion

    #region Paramètres

    // Suivi de l'affichage
    private int dernieresSecondesAffichees;

    #endregion

    #region Propriétés

    // Instance
    public static GestionnaireTemps Instance { get; private set; }

    // Temps

    /// <summary>
    /// Temps écoulé depuis le début de la partie, en secondes.
    /// </summary>
    public float TempsEcoule { get; private set; }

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

        TempsEcoule = 0f;
        dernieresSecondesAffichees = 0;
    }

    private void Update()
    {
        TempsEcoule += Time.deltaTime;
        NotifierSiSecondeChangee();
    }

    #endregion

    #region Notification du temps

    /// <summary>
    /// Vérifie si une nouvelle seconde est atteinte et notifie les abonnés.
    /// </summary>
    private void NotifierSiSecondeChangee()
    {
        int secondes = Mathf.FloorToInt(TempsEcoule);

        if (secondes != dernieresSecondesAffichees)
        {
            dernieresSecondesAffichees = secondes;
            TempsModifie?.Invoke(secondes);
        }
    }

    #endregion
}