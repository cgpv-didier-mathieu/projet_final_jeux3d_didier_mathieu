using UnityEngine;

public class ValidateurPlacement : MonoBehaviour
{
    private int nbContacts = 0;

    [SerializeField, Tooltip("Le matériel de placement invalide.")] 
    private Material materiauInvalide;

    private Renderer[] renderers;
    private Material[][] materiauxOriginaux;
    
    /// <summary>
    /// 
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
    /// 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Batiment") || other.CompareTag("Route"))
        { 
            nbContacts++;
            ActualiserMateriaux();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Batiment") || other.CompareTag("Route"))
        { 
            nbContacts--;
            ActualiserMateriaux();
        }
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public bool PeutEtrePlace()
    {
        return nbContacts == 0;
    }

    /// <summary>
    /// 
    /// </summary>
    private void ActualiserMateriaux()
    {
        bool placementInvalide = nbContacts > 0;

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
}
