using UnityEngine;

/// <summary>
/// Mémorise à quel tracé appartient un segment de route.
/// </summary>
public class Route : MonoBehaviour
{
    /// <summary>Numéro du tracé confirmé auquel appartient ce segment.</summary>
    public int Groupe { get; set; }
}