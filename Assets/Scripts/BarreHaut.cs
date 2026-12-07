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

        MettreAJourArgent(gestionnaireJeu.Argent);
    }

    private void OnDestroy()
    {
        if (gestionnaireJeu != null)
        {
            gestionnaireJeu.ArgentModifie -= MettreAJourArgent;
        }
    }

    private void MettreAJourArgent(int argent)
    {
        texteArgent.text = argent.ToString() + " $";
    }
}
