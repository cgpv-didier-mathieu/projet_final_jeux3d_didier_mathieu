using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderImpots : MonoBehaviour
{
    [SerializeField, Tooltip("")]
    private Slider slider;

    [SerializeField, Tooltip("")]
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

    private void SurValeurChangee(float valeur)
    {
        economie.DefinirTauxImposition(valeur);
        MettreAJourTexte(valeur);
    }

    private void MettreAJourTexte(float valeur)
    {
        texteTaux.text = $"Impôt : {valeur} $ / habitant";
    }
}