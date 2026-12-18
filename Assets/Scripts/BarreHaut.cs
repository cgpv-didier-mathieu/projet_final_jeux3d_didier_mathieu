using TMPro;
using UnityEngine;

public class BarreHaut : MonoBehaviour
{
    [SerializeField, Tooltip("")] 
    private TextMeshProUGUI texteArgent;

    [SerializeField, Tooltip("")] 
    private TextMeshProUGUI texteRevenu;

    [SerializeField, Tooltip("")] 
    private TextMeshProUGUI textePopulation;

    [SerializeField, Tooltip("")] 
    private TextMeshProUGUI texteTemps;

    private GestionnaireJeu gestionnaireJeu;

    private GestionnaireEconomie gestionnaireEconomie;

    private GestionnaireTemps gestionnaireTemps;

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

    private void MettreAJourArgent(int argent)
    {
        texteArgent.text = argent.ToString() + " $";
    }

    private void MettreAJourPopulation(int population)
    {
        textePopulation.text = population.ToString();
    }

    private void MettreAJourRevenu(int revenu)
    {
        texteRevenu.text = "+" + revenu + " $ / cycle";
    }

    private void MettreAJourTemps(int secondes)
    {
        int minutes = secondes / 60;
        int reste = secondes % 60;
        texteTemps.text = minutes + ":" + reste.ToString("00");
    }
}
