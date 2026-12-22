using UnityEngine;

/// <summary>
/// Gère la grille de construction utilisée pour aligner les bâtiments et vérifier qu'ils respectent les limites du terrain.
/// </summary>
public class GrilleConstruction : MonoBehaviour
{
    [SerializeField, Tooltip("Taille d'une case en unités Unity.")]
    private float tailleCase = 2f;

    [SerializeField, Tooltip("Collider du terrain recouvert par la grille.")]
    private MeshCollider terrain;

    /// <summary>
    /// Aligne la position du bâtiment sur la grille en tenant compte de sa largeur et de sa profondeur.
    /// </summary>
    /// <param name="position">La position à aligner sur la grille.</param>
    /// <param name="largeurCases">Le nombre de cases occupées en largeur.</param>
    /// <param name="profondeurCases">Le nombre de cases occupées en profondeur.</param>
    /// <returns>La position alignée sur la grille.</returns>
    /// <remarks>
    /// Documentation : <see href="https://docs.unity3d.com/ScriptReference/Mathf.Round.html">Unity - Mathf.Round</see>.
    /// Code écrit par moi avec l'aide de l'IA pour comprendre les concepts utilisés.
    /// </remarks>
    public Vector3 ObtenirPositionAlignee(Vector3 position, int largeurCases, int profondeurCases)
    {
        // Calcule le décalage nécessaire pour centrer le bâtiment sur la grille.
        float decalageX = (largeurCases - 1) * tailleCase / 2f;
        float decalageZ = (profondeurCases - 1) * tailleCase / 2f;

        // Arrondit la position aux coordonnées les plus proches de la grille.
        // Le décalage permet de tenir compte du centre du bâtiment plutôt que de son coin.
        float x = Mathf.Round((position.x - decalageX) / tailleCase) * tailleCase + decalageX;
        float z = Mathf.Round((position.z - decalageZ) / tailleCase) * tailleCase + decalageZ;

        return new Vector3(x, position.y, z);
    }

    /// <summary>
    /// Retourne la taille d'une case de la grille.
    /// </summary>
    /// <returns>La taille d'une case en unités Unity.</returns>
    public float ObtenirTailleCase()
    {
        return tailleCase;
    }

    /// <summary>
    /// Vérifie si le bâtiment se trouve entièrement à l'intérieur des limites du terrain.
    /// </summary>
    /// <param name="position">La position centrale du bâtiment.</param>
    /// <param name="largeurCases">Le nombre de cases occupées en largeur.</param>
    /// <param name="profondeurCases">Le nombre de cases occupées en profondeur.</param>
    /// <returns>True si le bâtiment se trouve entièrement dans les limites du terrain, sinon false.</returns>
    /// <remarks>
    /// Documentation : <see href="https://docs.unity3d.com/ScriptReference/Bounds.Contains.html">Unity - Bounds.Contains</see>.
    /// </remarks>
    public bool EstDansLimites(Vector3 position, int largeurCases, int profondeurCases)
    {
        Bounds limites = terrain.bounds;

        Vector3 taille = new Vector3(largeurCases * tailleCase, 0, profondeurCases * tailleCase);

        // Vérifie si les deux coins opposés du bâtiment se trouvent dans les limites du terrain.
        return limites.Contains(position - taille / 2f) && limites.Contains(position + taille / 2f);
    }
}
