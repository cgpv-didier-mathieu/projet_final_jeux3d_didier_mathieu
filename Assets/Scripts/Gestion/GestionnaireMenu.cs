using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gère les interactions du menu principal, notamment la navigation entre les panneaux et le lancement du jeu.
/// </summary>
public class GestionnaireMenu : MonoBehaviour
{
    #region Paramètres

    [SerializeField, Tooltip("Panneau avec les boutons du menu.")]
    private GameObject panneauMenu;

    [SerializeField, Tooltip("Panneau qui explique les contrôles.")]
    private GameObject panneauConsignes;

    [SerializeField, Tooltip("Nom de la scène du jeu.")]
    private string nomSceneJeu = "SceneJeu";

    #endregion

    #region Cycle de vie Unity

    private void Start()
    {
        Time.timeScale = 1f;

        panneauMenu.SetActive(true);
        panneauConsignes.SetActive(false);
    }

    #endregion

    #region Contrôles

    /// <summary>
    /// Charge la scène du jeu.
    /// </summary>
    public void Jouer()
    {
        SceneManager.LoadScene(nomSceneJeu);
    }

    /// <summary>
    /// Affiche le panneau présentant les instructions du jeu.
    /// </summary>
    public void AfficherConsignes()
    {
        panneauMenu.SetActive(false);
        panneauConsignes.SetActive(true);
    }

    /// <summary>
    /// Ferme le panneau des consignes et retourne au menu principal.
    /// </summary>
    public void FermerConsignes()
    {
        panneauConsignes.SetActive(false);
        panneauMenu.SetActive(true);
    }

    /// <summary>
    /// Ferme l'application.
    /// </summary>
    public void Quitter()
    {
        Application.Quit();

        // Source : Projet personnel cours jeux2d
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    #endregion
}