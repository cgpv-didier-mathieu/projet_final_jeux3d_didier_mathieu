using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionBatiment : MonoBehaviour
{
    public event Action<Batiment> BatimentSelectionne;

    [SerializeField, Tooltip("Sert à savoir si un placement est en cours et si la souris est sur l'interface.")]
    private FabriquerBatiment fabriquerBatiment;

    [SerializeField, Tooltip("Mode démolition : la sélection est ignorée quand il est actif.")]
    private ModeDemolition demolition;

    [SerializeField, Tooltip("Mode route : la sélection est ignorée quand il est actif.")]
    private FabriquerRoute fabriquerRoute;

    private GestionnaireJeu gestionnaireJeu;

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
}