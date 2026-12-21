using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanneauAmelioration : MonoBehaviour
{
    [SerializeField, Tooltip("Source des bâtiments sélectionnés.")]
    private SelectionBatiment selection;

    [SerializeField, Tooltip("Le panneau à afficher ou cacher.")]
    private GameObject panneau;

    [SerializeField, Tooltip("Texte de la question.")]
    private TextMeshProUGUI texteQuestion;

    [SerializeField, Tooltip("Bouton Oui, désactivé si l'amélioration est impossible.")]
    private Button boutonOui;

    [SerializeField, Tooltip("")]
    private FabriquerRoute fabriquerRoute;

    private Batiment batimentSelectionne;

    private void Start()
    {
        selection.BatimentSelectionne += Afficher;
        fabriquerRoute.PlacementCommence += Fermer;
        panneau.SetActive(false);
    }

    private void OnDestroy()
    {
        if (selection != null)
            selection.BatimentSelectionne -= Afficher;

        if (fabriquerRoute != null)
            fabriquerRoute.PlacementCommence -= Fermer;
    }

    private void Afficher(Batiment batiment)
    {
        batimentSelectionne = batiment;
        NiveauBatiment prochain = batiment.ObtenirProchainNiveau();

        if (prochain == null)
        {
            texteQuestion.text = $"{batiment.NomBatiment} est au niveau maximum.";
            boutonOui.interactable = false;
        }
        else if (!GestionnaireJeu.Instance.PeutPayer(prochain.CoutAmelioration))
        {
            texteQuestion.text = $"Argent insuffisant pour améliorer {batiment.NomBatiment} ({prochain.CoutAmelioration} $).";
            boutonOui.interactable = false;
        }
        else
        {
            texteQuestion.text = $"Voulez-vous améliorer {batiment.NomBatiment} au niveau {batiment.Niveau + 1} pour {prochain.CoutAmelioration} $ ?";
            boutonOui.interactable = batiment.PeutEtreAmeliore;
        }

        panneau.SetActive(true);
    }

    public void Confirmer()
    {
        if (batimentSelectionne != null)
            batimentSelectionne.Ameliorer();

        Fermer();
    }

    public void Fermer()
    {
        panneau.SetActive(false);
        batimentSelectionne = null;
    }
}