using UnityEngine;
using UnityEngine.SceneManagement;

public class GestionnaireMenu : MonoBehaviour
{
    [SerializeField, Tooltip("Panneau avec les boutons du menu.")]
    private GameObject panneauMenu;

    [SerializeField, Tooltip("Panneau qui explique les contrôles.")]
    private GameObject panneauConsignes;

    [SerializeField, Tooltip("Nom de la scène du jeu.")]
    private string nomSceneJeu = "SceneJeu";

    private void Start()
    {
        Time.timeScale = 1f;

        panneauMenu.SetActive(true);
        panneauConsignes.SetActive(false);
    }

    public void Jouer()
    {
        SceneManager.LoadScene(nomSceneJeu);
    }

    public void AfficherConsignes()
    {
        panneauMenu.SetActive(false);
        panneauConsignes.SetActive(true);
    }

    public void FermerConsignes()
    {
        panneauConsignes.SetActive(false);
        panneauMenu.SetActive(true);
    }

    public void Quitter()
    {
        Application.Quit();

        // Application.Quit ne fait rien dans l'éditeur : on arrête le mode Play à la place.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}