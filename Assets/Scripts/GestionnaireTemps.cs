using UnityEngine;
using System;

public class GestionnaireTemps : MonoBehaviour
{
    public event Action<int> TempsModifie;

    public static GestionnaireTemps Instance { get; private set; }

    public float TempsEcoule { get; private set; }

    private int dernieresSecondesAffichees;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        TempsEcoule = 0f;
        dernieresSecondesAffichees = 0;
    }

    private void Update()
    {
        TempsEcoule += Time.deltaTime;
        NotifierSiSecondeChangee();
    }

    private void NotifierSiSecondeChangee()
    {
        int secondes = Mathf.FloorToInt(TempsEcoule);

        if (secondes != dernieresSecondesAffichees)
        {
            dernieresSecondesAffichees = secondes;
            TempsModifie?.Invoke(secondes);
        }
    }
}