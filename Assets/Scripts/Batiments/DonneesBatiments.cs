using UnityEngine;

/// <summary>
/// Contient les données associées à un type de bâtiment.
/// </summary>
[CreateAssetMenu(fileName = "DonneesBatiments", menuName = "Scriptable Objects/DonneesBatiments")]
public class DonneesBatiments : ScriptableObject
{
    [field: Header("Informations du bâtiment.")]
    [field: SerializeField, Tooltip("Nom du bâtiment.")]
    public string Nom { get; private set; }

    [field: SerializeField, Tooltip("Coût nécessaire pour construire le bâtiment.")]
    public int Cout { get; private set; }

    [field: SerializeField, Tooltip("Revenu généré par le bâtiment à chaque cycle.")]
    public int RevenuParCycle { get; private set; }

    [field: SerializeField, Tooltip("Nombre d'habitants ajoutés à la population lors de la construction du bâtiment.")]
    public int NouveauxHabitants { get; private set; }

    [field: SerializeField, Tooltip("Indique si un seul exemplaire de ce bâtiment peut être construit.s")]
    public bool EstUnique { get; private set; }

    [field: Header("Affichage du bâtiment.")]
    [field: SerializeField, Tooltip("Prefab utilisé pour créer le bâtiment dans la scène.")]
    public GameObject Prefab { get; private set; }

    [field: Header("Améliorations du bâtiment.")]
    [field: SerializeField, Tooltip("Liste des niveaux d'amélioration disponibles pour ce bâtiment.")]
    public NiveauBatiment[] Ameliorations { get; private set; }
}
