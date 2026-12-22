using UnityEngine;

/// <summary>
/// Gère l'activation de la lumière d'une maison selon le cycle jour et nuit.
/// </summary>
public class LumiereMaison : MonoBehaviour
{
    [SerializeField, Tooltip("Référence à la lumière de la maison.")]
    private Light lumiere;

    private CycleJourNuit cycle;

    private void Start()
    {
        lumiere.enabled = cycle.EstNuit;
    }

    private void Awake()
    {
        cycle = FindAnyObjectByType<CycleJourNuit>();
    }

    private void OnEnable()
    {
        cycle.ChangementJourNuit += ReagirChangement;
    }

    private void OnDisable()
    {
        cycle.ChangementJourNuit -= ReagirChangement;
    }

    /// <summary>
    /// Active ou désactive la lumière selon le moment de la journée.
    /// </summary>
    /// <param name="estNuit">Indique si la nuit est en cours.</param>
    private void ReagirChangement(bool estNuit)
    {
        lumiere.enabled = estNuit;
    }
}