using UnityEngine;

public class GestionnaireEchafaudage : MonoBehaviour
{
    private Renderer[] renderers;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);

        Afficher(false);
    }

    public void Afficher(bool visible)
    {
        foreach (Renderer rendu in renderers)
        {
            rendu.enabled = visible;
        }
    }

    public void AfficherEchafaudage()
    {
        Afficher(true);
    }

    public void CacherEchafaudage()
    {
        Afficher(false);
    }
}
