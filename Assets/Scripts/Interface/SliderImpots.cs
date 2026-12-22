using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gère le réglage du taux d'imposition à l'aide d'un curseur et actualise son affichage.
/// </summary>
public class SliderImpots : MonoBehaviour
{
    [SerializeField, Tooltip("Curseur permettant de modifier le taux d'imposition.")]
    private Slider slider;

    [SerializeField, Tooltip("Texte affichant le montant de l'impôt par habitant.")]
    private TextMeshProUGUI texteTaux;

    private GestionnaireEconomie economie;

    private void Start()
    {
        economie = GestionnaireEconomie.Instance;
        slider.value = economie.TauxImposition;
        MettreAJourTexte(slider.value);
        slider.onValueChanged.AddListener(SurValeurChangee);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(SurValeurChangee);
    }

    /// <summary>
    /// Applique le nouveau taux d'imposition et actualise son affichage.
    /// </summary>
    /// <param name="valeur">Nouveau taux d'imposition sélectionné.</param>
    private void SurValeurChangee(float valeur)
    {
        economie.DefinirTauxImposition(valeur);
        MettreAJourTexte(valeur);
    }

    /// <summary>
    /// Met à jour le texte affichant le montant de l'impôt par habitant.
    /// </summary>
    /// <param name="valeur">Taux d'imposition actuel.</param>
    private void MettreAJourTexte(float valeur)
    {
        texteTaux.text = $"Impôt : {valeur} $ / habitant";
    }
}