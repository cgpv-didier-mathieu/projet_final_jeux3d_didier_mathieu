using UnityEngine;

/// <summary>
/// Affiche visuellement la grille de construction en recouvrant le terrain
/// avec une texture répétée.
/// </summary>
public class AffichageGrille : MonoBehaviour
{
    [SerializeField, Tooltip("La grille logique, pour connaître la taille d'une case.")]
    private GrilleConstruction grille;

    [SerializeField, Tooltip("Le terrain à recouvrir.")]
    private MeshCollider terrain;

    private Renderer affichage;

    /// <summary>
    /// Récupère le Renderer de la grille et masque son affichage au démarrage.
    /// </summary>
    private void Awake()
    {
        affichage = GetComponent<Renderer>();
        affichage.enabled = false;
    }

    /// <summary>
    /// Initialise l'affichage de la grille en fonction des dimensions et de la position du terrain.
    /// </summary>
    /// <remarks>
    /// Méthode générée entièrement par : Anthropic. (2026). Claude Sonnet 5.5 (version du 30 novembre 2026) [Modèle massif
    /// de langage]. https://claude.ai
    /// </remarks>
    private void Start()
    {
        Bounds limites = terrain.bounds;
        float tailleCase = grille.ObtenirTailleCase();

        transform.position = new Vector3(limites.center.x, limites.max.y + 0.05f, limites.center.z);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        transform.localScale = new Vector3(limites.size.x, limites.size.z, 1f);

        Material materiau = GetComponent<Renderer>().material;
        materiau.mainTextureScale = new Vector2(limites.size.x / tailleCase, limites.size.z / tailleCase);

        materiau.mainTextureOffset = new Vector2(limites.min.x / tailleCase - 0.5f, limites.min.z / tailleCase - 0.5f);
    }

    /// <summary>
    /// Affiche la grille de construction.
    /// </summary>
    public void Afficher()
    {
        affichage.enabled = true;
    }

    /// <summary>
    /// Masque la grille de construction.
    /// </summary>
    public void Masquer()
    {
        affichage.enabled = false;
    }
}