
using UnityEngine;

public class Batiment : MonoBehaviour
{
    private GrilleConstruction grille;
    private int largeurCases;
    private int profondeurCases;

    public void Initialiser()
    {
        CalculerCasesOccupees();
    }

    private void CalculerCasesOccupees()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return;

        if (grille == null)
            return;

        Bounds limites = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            limites.Encapsulate(renderer.bounds);
        }

        largeurCases = Mathf.CeilToInt(limites.size.x / grille.ObtenirTailleCase());
        profondeurCases = Mathf.CeilToInt(limites.size.z / grille.ObtenirTailleCase());
    }

    public void AssignerGrille(GrilleConstruction grille)
    {
        this.grille = grille;
    }

    public Vector2Int ObtenirCasesOccupees()
    {
        return new Vector2Int(largeurCases, profondeurCases);
    }
}
