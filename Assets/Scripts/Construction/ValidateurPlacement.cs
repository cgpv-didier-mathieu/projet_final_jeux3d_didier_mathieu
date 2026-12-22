using UnityEngine;

/// <summary>
/// Vérifie si le placement d'un bâtiment est valide en détectant les collisions et le dépassement des limites du terrain.
/// Affiche un matériau différent lorsque le placement est invalide.
/// </summary>
public class ValidateurPlacement : MonoBehaviour
{
    private int nbContacts = 0;

    [SerializeField, Tooltip("Le matériel de placement invalide.")] 
    private Material materiauInvalide;

    private Renderer[] renderers;
    private Material[][] materiauxOriginaux;

    private bool horsLimites = false;

    /// <summary>
    /// Récupère les Renderer du bâtiment et conserve leurs matériaux originaux.
    /// </summary>
    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        materiauxOriginaux = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            materiauxOriginaux[i] = renderers[i].sharedMaterials;
        }
    }

    /// <summary>
    /// Détecte l'entrée en collision avec un bâtiment ou une route et actualise les matériaux.
    /// </summary>
    /// <param name="other">Le collider de l'objet qui entre en contact avec le bâtiment.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (!enabled)
            return;

        if (other.CompareTag("Batiment") || other.CompareTag("Route"))
        { 
            nbContacts++;
            ActualiserMateriaux();
        }
    }

    /// <summary>
    /// Détecte la fin du contact avec un bâtiment ou une route et actualise les matériaux.
    /// </summary>
    /// <param name="other">Le collider de l'objet qui quitte le contact avec le bâtiment.</param>
    private void OnTriggerExit(Collider other)
    {
        if (!enabled)
            return;

        if (other.CompareTag("Batiment") || other.CompareTag("Route"))
        { 
            nbContacts--;
            ActualiserMateriaux();
        }
    }

    /// <summary>
    /// Vérifie si le bâtiment peut être placé sans collision et à l'intérieur des limites du terrain.
    /// </summary>
    /// <returns>True si le placement est valide, sinon false.</returns>
    public bool PeutEtrePlace()
    {
        return nbContacts == 0 && !horsLimites;
    }

    /// <summary>
    /// Affiche le matériau invalide en cas de collision ou de dépassement des limites du terrain.
    /// Sinon, restaure les matériaux originaux.
    /// </summary>
    /// <remarks>
    /// Documentation : <see href="https://docs.unity3d.com/ScriptReference/Renderer-sharedMaterials.html">Unity - Renderer.sharedMaterials</see>.
    /// </remarks>
    private void ActualiserMateriaux()
    {
        bool placementInvalide = nbContacts > 0 || horsLimites;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (placementInvalide)
            {
                Material[] nouveauxMateriaux = new Material[materiauxOriginaux[i].Length];
                for (int j = 0; j < nouveauxMateriaux.Length; j++)
                {
                    nouveauxMateriaux[j] = materiauInvalide;
                }

                renderers[i].sharedMaterials = nouveauxMateriaux;
            }
            else
            {
                renderers[i].sharedMaterials = materiauxOriginaux[i];
            }
        }
    }

    /// <summary>
    /// Définit si le bâtiment dépasse les limites du terrain et actualise ses matériaux.
    /// </summary>
    /// <param name="horsLimites">True si le bâtiment dépasse les limites du terrain, sinon false.</param>
    public void DefinirHorsLimites(bool horsLimites)
    {
        this.horsLimites = horsLimites;
        ActualiserMateriaux();
    }
}
