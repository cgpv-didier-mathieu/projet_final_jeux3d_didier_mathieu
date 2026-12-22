using UnityEngine;

/// <summary>
/// Gère l'affichage des éléments visuels de l'échafaudage d'un bâtiment.
/// </summary>
public class GestionnaireEchafaudage : MonoBehaviour
{
    // Liste des Renderer appartenant aux éléments visuels de l'échafaudage.
    private Renderer[] renderers;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);

        Afficher(false);
    }

    /// <summary>
    /// Active ou désactive l'affichage des Renderer de l'échafaudage.
    /// </summary>
    /// <param name="visible">Indique si les éléments visuels doivent être visibles.</param>
    public void Afficher(bool visible)
    {
        foreach (Renderer rendu in renderers)
        {
            rendu.enabled = visible;
        }
    }

    /// <summary>
    /// Affiche l'échafaudage en activant ses Renderer.
    /// </summary>
    public void AfficherEchafaudage()
    {
        Afficher(true);
    }

    /// <summary>
    /// Cache l'échafaudage en désactivant ses Renderer.
    /// </summary>
    public void CacherEchafaudage()
    {
        Afficher(false);
    }
}
