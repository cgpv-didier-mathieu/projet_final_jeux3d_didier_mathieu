using UnityEngine;

/// <summary>
/// Gère les dimensions d'un bâtiment et détermine le nombre de cases qu'il occupe sur la grille.
/// </summary>
public class Batiment : MonoBehaviour
{
    private GrilleConstruction grille;
    private int largeurCases;
    private int profondeurCases;

    /// <summary>
    /// Initialise les dimensions du bâtiment en calculant le nombre de cases qu'il occupe.
    /// </summary>
    public void Initialiser()
    {
        CalculerCasesOccupees();
    }

    /// <summary>
    /// Calcule le nombre de cases occupées par le bâtiment à partir des dimensions de ses Renderer.
    /// </summary>
    /// <remarks>
    /// Code écrit par moi avec l'aide de l'IA pour comprendre les concepts utilisés.
    /// Documentation :
    /// <see href="https://docs.unity3d.com/ScriptReference/Component.GetComponentsInChildren.html">Unity - GetComponentsInChildren</see>.
    /// <see href="https://docs.unity3d.com/ScriptReference/Renderer-bounds.html">Unity - Renderer.bounds</see>.
    /// <see href="https://docs.unity3d.com/ScriptReference/Bounds.Encapsulate.html">Unity - Bounds.Encapsulate</see>.
    /// <see href="https://docs.unity3d.com/ScriptReference/Mathf.CeilToInt.html">Unity - Mathf.CeilToInt</see>.
    /// </remarks>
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

    /// <summary>
    /// Assigne la grille utilisée pour calculer les dimensions du bâtiment.
    /// </summary>
    /// <param name="grille">La grille de construction à utiliser.</param>
    public void AssignerGrille(GrilleConstruction grille)
    {
        this.grille = grille;
    }

    /// <summary>
    /// Retourne le nombre de cases occupées par le bâtiment.
    /// </summary>
    /// <returns>Le nombre de cases occupées en largeur et en profondeur.</returns>
    public Vector2Int ObtenirCasesOccupees()
    {
        return new Vector2Int(largeurCases, profondeurCases);
    }
}
