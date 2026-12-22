using UnityEngine;

/// <summary>
/// Joue les sons liés à la construction (bâtiments et routes).
/// Source : https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/audiosource/playoneshot.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class GestionnaireSons : MonoBehaviour
{
    [SerializeField, Tooltip("Source audio utilisée pour jouer les sons.")]
    private AudioSource sourceSon;

    [SerializeField, Tooltip("Son joué lors du placement d'un bâtiment ou d'une route.")] 
    private AudioClip sonPlacement;

    /// <summary>
    /// Joue le son associé au placement d'un bâtiment ou d'une route.
    /// </summary>
    public void JouerSonPlacement()
    {
        sourceSon.PlayOneShot(sonPlacement);
    }
}