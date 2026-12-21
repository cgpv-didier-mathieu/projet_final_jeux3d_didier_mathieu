using UnityEngine;

/// <summary>
/// Joue les sons liés à la construction (bâtiments et routes).
/// Source : https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/audiosource/playoneshot.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class GestionnaireSons : MonoBehaviour
{
    [SerializeField] private AudioSource sourceSon;
    [SerializeField] private AudioClip sonPlacement;

    public void JouerSonPlacement()
    {
        sourceSon.PlayOneShot(sonPlacement);
    }
}