using UnityEngine;

public class GrilleConstruction : MonoBehaviour
{
    [SerializeField, Tooltip("Taille d'une case en unités Unity.")]
    private float tailleCase = 2f;

    [SerializeField, Tooltip("Collider du terrain recouvert par la grille.")]
    private MeshCollider terrain;

    private void Start()
    {
        float largeur = terrain.bounds.size.x;
        float profondeur = terrain.bounds.size.z;
    }

    public Vector3 ObtenirPositionAlignee(Vector3 position, int largeurCases, int profondeurCases)
    {
        float decalageX = (largeurCases - 1) * tailleCase / 2f;
        float decalageZ = (profondeurCases - 1) * tailleCase / 2f;

        float x = Mathf.Round((position.x - decalageX) / tailleCase) * tailleCase + decalageX;
        float z = Mathf.Round((position.z - decalageZ) / tailleCase) * tailleCase + decalageZ;

        return new Vector3(x, position.y, z);
    }

    public float ObtenirTailleCase()
    {
        return tailleCase;
    }
}
