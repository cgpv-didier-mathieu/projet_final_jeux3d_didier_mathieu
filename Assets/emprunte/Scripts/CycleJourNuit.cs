// ============================================================
// SOURCE : Code entièrement généré par : Anthropic. (2026). Claude (version Sonnet 5.5, 20 décembre 2026) [Modèle massif de langage]. 
// Lien : https://claude.ai
// Date    : 2026-12-20
// Modifications : aucune
// Utilisation dans mon projet : Fait tourner ma source de lumière pour faire jour/nuit.
// ============================================================

using System;
using System.Collections;
using UnityEngine;

public class CycleJourNuit : MonoBehaviour
{
    [SerializeField] private Light soleil;
    [SerializeField] private float dureeCycle = 100f;
    [SerializeField] private float angleDepart = 50f;
    [SerializeField] private float intensiteMax = 1f;

    public bool EstNuit => estNuit;

    // Événement : prévient les autres scripts (UI, lampadaires...) du changement.
    // true = la nuit tombe, false = le jour se lève
    public event Action<bool> ChangementJourNuit;

    private bool estNuit;

    private void Start()
    {
        StartCoroutine(TournerSoleil());
    }

    private IEnumerator TournerSoleil()
    {
        // On commence au temps qui correspond à l'angle de départ
        float tempsEcoule = dureeCycle * (angleDepart / 360f);

        while (true)
        {
            tempsEcoule += Time.deltaTime;

            // Proportion du cycle (0 à 1) multipliée par 360 = angle en degrés
            float angle = (tempsEcoule / dureeCycle) * 360f;
            angle = Mathf.Repeat(angle, 360f); // revient à 0 après 360

            soleil.transform.rotation = Quaternion.Euler(angle, -30f, 0f);

            MettreAJourIntensite(angle);
            VerifierChangement(angle);

            yield return null; // reprend à la prochaine image
        }
    }

    private void MettreAJourIntensite(float angle)
    {
        // sin(angle) vaut 1 à midi (90°) et devient négatif la nuit.
        // Clamp01 le limite entre 0 et 1, donc intensité = 0 la nuit.
        float hauteur = Mathf.Clamp01(Mathf.Sin(angle * Mathf.Deg2Rad));
        soleil.intensity = hauteur * intensiteMax;
    }

    private void VerifierChangement(float angle)
    {
        bool nuitMaintenant = angle > 180f;

        // On ne déclenche l'événement que lorsque l'état CHANGE
        if (nuitMaintenant != estNuit)
        {
            estNuit = nuitMaintenant;
            ChangementJourNuit?.Invoke(estNuit);
        }
    }
}