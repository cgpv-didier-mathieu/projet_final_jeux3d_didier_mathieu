using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Gère la sélection des bâtiments avec la souris et notifie les autres composants du bâtiment sélectionné.
/// </summary>
public class SelectionBatiment : MonoBehaviour
{
    #region Événements

    /// <summary>
    /// Déclenché lorsqu'un bâtiment est sélectionné.
    /// </summary>
    public event Action<Batiment> BatimentSelectionne;

    #endregion

    #region Paramètres

    // Gestionnaires
    private GestionnaireJeu gestionnaireJeu;

    // Modes qui bloquent la sélection
    [SerializeField, Tooltip("Sert à savoir si un placement est en cours et si la souris est sur l'interface.")]
    private FabriquerBatiment fabriquerBatiment;

    [SerializeField, Tooltip("Gestionnaire du mode démolition, qui bloque la sélection lorsqu'il est actif.")]
    private ModeDemolition demolition;

    [SerializeField, Tooltip("Gestionnaire des routes, qui bloque la sélection lorsqu'un placement de route est en cours")]
    private FabriquerRoute fabriquerRoute;

    #endregion

    #region Cycle de vie Unity

    private void Start()
    {
        gestionnaireJeu = GestionnaireJeu.Instance;
        gestionnaireJeu.Controles.actions["ClicGauche"].canceled += DetecterBatiment;
    }

    private void OnDestroy()
    {
        if (gestionnaireJeu != null && gestionnaireJeu.Controles != null)
            gestionnaireJeu.Controles.actions["ClicGauche"].canceled -= DetecterBatiment;
    }

    #endregion

    #region Sélection

    /// <summary>
    /// Détecte si un bâtiment placé se trouve sous la souris et déclenche l'événement de sélection.
    /// </summary>
    /// <param name="contexte">Contexte de l'action de clic gauche.</param>
    private void DetecterBatiment(InputAction.CallbackContext contexte)
    {
        if (fabriquerBatiment.EstEnPlacement)
            return;

        if (demolition != null && demolition.ModeActif)
            return;

        if (fabriquerRoute != null && fabriquerRoute.ModeRouteActif)
            return;

        if (fabriquerBatiment.SourisSurUI())
            return;

        Ray rayon = gestionnaireJeu.CameraPrincipale.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(rayon, out RaycastHit infos, Mathf.Infinity, LayerMask.GetMask("Batiment")))
        {
            Batiment batiment = infos.collider.GetComponentInParent<Batiment>();

            if (batiment != null && batiment.EstPlace)
                BatimentSelectionne?.Invoke(batiment);
        }
    }

    #endregion
}