using UnityEngine;

[CreateAssetMenu(fileName = "DonneesBatiments", menuName = "Scriptable Objects/DonneesBatiments")]
public class DonneesBatiments : ScriptableObject
{
    [field: SerializeField, Tooltip("")]
    public string Nom { get; private set; }

    [field: SerializeField, Tooltip("")]
    public int Cout { get; private set; }

    [field: SerializeField, Tooltip("")]
    public int RevenuParCycle { get; private set; }

    [field: SerializeField, Tooltip("")]
    public int NouveauxHabitants { get; private set; }

    [field: SerializeField, Tooltip("")]
    public bool EstUnique { get; private set; }

    [Header("")]
    [field: SerializeField, Tooltip("")]
    public GameObject Prefab { get; private set; }

    [Header("")]
    [field: SerializeField, Tooltip("")]
    public NiveauBatiment[] Ameliorations { get; private set; }
}
