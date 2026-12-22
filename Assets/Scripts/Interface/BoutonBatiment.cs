using TMPro;
using UnityEngine;

/// <summary>
/// Gère l'affichage et la sélection d'un bâtiment dans le menu de construction.
/// </summary>
public class BoutonBatiment : MonoBehaviour
{
    [SerializeField, Tooltip("Données du bâtiment associé au bouton.")]
    private DonneesBatiments donneesBatiment;

    [SerializeField, Tooltip("Texte affichant le nom du bâtiment.")]
    private TextMeshProUGUI nomTexte;

    [SerializeField, Tooltip("Texte affichant le coût de construction du bâtiment.")]
    private TextMeshProUGUI coutTexte;

    [SerializeField, Tooltip("Gestionnaire responsable du placement des bâtiments.")]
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
