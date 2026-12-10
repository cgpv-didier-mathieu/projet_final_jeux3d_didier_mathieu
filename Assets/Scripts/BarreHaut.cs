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

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;
        gestionnaireJeu.ArgentModifie += MettreAJourArgent;
        gestionnaireJeu.PopulationModifie += MettreAJourPopulation;

        MettreAJourArgent(gestionnaireJeu.Argent);
        MettreAJourPopulation(gestionnaireJeu.Population);
    }

    private void OnDestroy()
    {
        if (gestionnaireJeu != null)
        {
            gestionnaireJeu.ArgentModifie -= MettreAJourArgent;
            gestionnaireJeu.PopulationModifie -= MettreAJourPopulation;
        }
    }

    private void MettreAJourArgent(int argent)
    {
        texteArgent.text = argent.ToString() + " $";
    }

    private void MettreAJourPopulation(int population)
    {
        textePopulation.text = population.ToString();
    }
}
