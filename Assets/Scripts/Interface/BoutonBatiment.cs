using TMPro;
using UnityEngine;

public class BoutonBatiment : MonoBehaviour
{
    [SerializeField, Tooltip("")]
    private DonneesBatiments donneesBatiment;

    [SerializeField, Tooltip("")]
    private TextMeshProUGUI nomTexte;

    [SerializeField, Tooltip("")]
    private TextMeshProUGUI coutTexte;

    [SerializeField, Tooltip("")]
    private FabriquerBatiment fabriquerBatiment;

    private void Start()
    {
        nomTexte.text = donneesBatiment.Nom;
        coutTexte.text = $"{donneesBatiment.Cout} $";
    }

    /// <summary>
    /// Sélectionne le bâtiment à construire.
    /// </summary>
    public void Selectionner()
    {
        fabriquerBatiment.AssignerBatimentPrefab(donneesBatiment);
    }
}
