using TMPro;
using UnityEngine;

/// <summary>
/// Gère l'affichage des ressources de la ville et du temps écoulé dans la barre supérieure.
/// </summary>
public class BarreHaut : MonoBehaviour
{
    #region Paramètres

    // Gestionnaires
    private GestionnaireJeu gestionnaireJeu;
    private GestionnaireEconomie gestionnaireEconomie;
    private GestionnaireTemps gestionnaireTemps;

    // Ressources de la ville
    [SerializeField, Tooltip("Texte affichant la quantité d'argent disponible.")] 
    private TextMeshProUGUI texteArgent;

    [SerializeField, Tooltip("Texte affichant le revenu total par cycle.")] 
    private TextMeshProUGUI texteRevenu;

    [SerializeField, Tooltip("Texte affichant le nombre d'habitants de la ville.")] 
    private TextMeshProUGUI textePopulation;

    // Temps
    [SerializeField, Tooltip("Texte affichant le temps écoulé depuis le début de la partie.")] 
    private TextMeshProUGUI texteTemps;

    #endregion

    #region Cycle de vie Unity

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;
        gestionnaireEconomie = GestionnaireEconomie.Instance;
        gestionnaireTemps = GestionnaireTemps.Instance;

        gestionnaireJeu.ArgentModifie += MettreAJourArgent;
        gestionnaireJeu.PopulationModifie += MettreAJourPopulation;
        gestionnaireEconomie.RevenuModifie += MettreAJourRevenu;
        gestionnaireTemps.TempsModifie += MettreAJourTemps;

        MettreAJourArgent(gestionnaireJeu.Argent);
        MettreAJourPopulation(gestionnaireJeu.Population);
        MettreAJourRevenu(gestionnaireEconomie.RevenuTotal);
        MettreAJourTemps(Mathf.FloorToInt(gestionnaireTemps.TempsEcoule));
    }

    private void OnDestroy()
    {
        if (gestionnaireJeu != null)
        {
            gestionnaireJeu.ArgentModifie -= MettreAJourArgent;
            gestionnaireJeu.PopulationModifie -= MettreAJourPopulation;
        }

        if (gestionnaireEconomie != null)
            gestionnaireEconomie.RevenuModifie -= MettreAJourRevenu;

        if (gestionnaireTemps != null)
            gestionnaireTemps.TempsModifie -= MettreAJourTemps;
    }

    #endregion

    #region Mise à jour de l'affichage

    /// <summary>
    /// Met à jour l'affichage de l'argent disponible.
    /// </summary>
    /// <param name="argent">Quantité actuelle d'argent.</param>
    private void MettreAJourArgent(int argent)
    {
        texteArgent.text = argent.ToString() + " $";
    }

    /// <summary>
    /// Met à jour l'affichage de la population.
    /// </summary>
    /// <param name="population">Nombre actuel d'habitants.</param>
    private void MettreAJourPopulation(int population)
    {
        textePopulation.text = population.ToString();
    }

    /// <summary>
    /// Met à jour l'affichage du revenu généré par cycle.
    /// </summary>
    /// <param name="revenu">Montant du revenu total par cycle.</param>
    private void MettreAJourRevenu(int revenu)
    {
        texteRevenu.text = "+" + revenu + " $ / cycle";
    }

    /// <summary>
    /// Convertit le temps écoulé en minutes et secondes pour mettre à jour son affichage.
    /// </summary>
    /// <param name="secondes">Temps écoulé en secondes.</param>
    private void MettreAJourTemps(int secondes)
    {
        int minutes = secondes / 60;
        int reste = secondes % 60;
        texteTemps.text = minutes + ":" + reste.ToString("00");
    }

    #endregion
}
