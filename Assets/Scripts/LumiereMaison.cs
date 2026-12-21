using UnityEngine;

public class LumiereMaison : MonoBehaviour
{
    [SerializeField] private Light lumiere;

    private CycleJourNuit cycle;

    private void Start()
    {
        lumiere.enabled = cycle.EstNuit;
    }

    private void Awake()
    {
        cycle = FindFirstObjectByType<CycleJourNuit>();
    }

    private void OnEnable()
    {
        cycle.ChangementJourNuit += ReagirChangement;
    }

    private void OnDisable()
    {
        cycle.ChangementJourNuit -= ReagirChangement;
    }

    private void ReagirChangement(bool estNuit)
    {
        lumiere.enabled = estNuit;
    }
}