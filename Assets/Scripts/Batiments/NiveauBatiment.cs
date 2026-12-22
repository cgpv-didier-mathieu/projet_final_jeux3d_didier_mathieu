using UnityEngine;

/// <summary>
/// Données d'un niveau d'amélioration d'un bâtiment (niveau 2, 3, etc.).
/// Les valeurs de revenu et d'habitants sont les valeurs TOTALES du bâtiment à ce niveau,
/// pas un bonus à ajouter.
/// </summary>
/// <remarks>
/// Idée inspirée de NiveauTour des notes de cours d'Alexandre Ouellet.
/// Source : https://cours-alexandre-ouellet.github.io/jeux-3d/abc/ameliorations-tour-donnees/
/// </remarks>
[CreateAssetMenu(fileName = "NiveauBatiment", menuName = "Scriptable Objects/NiveauBatiment")]
public class NiveauBatiment : ScriptableObject
{
    [field: Header("Informations du niveau.")]
    [field: SerializeField, Tooltip("Coût en argent pour atteindre ce niveau.")]
    public int CoutAmelioration { get; private set; }

    [field: SerializeField, Tooltip("Revenu par cycle du bâtiment une fois à ce niveau.")]
    public int RevenuParCycle { get; private set; }

    [field: SerializeField, Tooltip("Nombre total d'habitants du bâtiment à ce niveau.")]
    public int NouveauxHabitants { get; private set; }

    [field: SerializeField, Tooltip("Durée des travaux d'amélioration (en secondes).")]
    public float DureeAmelioration { get; private set; }

    [field: SerializeField, Tooltip("Prefab du modèle visuel de ce niveau (sans script ni collider).")]
    public GameObject PrefabVisuel { get; private set; }
}