using UnityEngine;

namespace EtatsBatiment
{
    /// <summary>
    /// État pendant les travaux : le bâtiment ne produit plus de revenu. À la fin du délai,
    /// le nouveau niveau est appliqué et le bâtiment redevient actif.
    /// </summary>
    public class EtatAmelioration : EtatBatiment
    {
        public override void OnEntrer(Batiment batiment)
        {
            batiment.TempsAmelioration = 0f;
            batiment.SuspendreRevenu();
        }

        public override EtatBatiment OnExecuter(Batiment batiment)
        {
            batiment.TempsAmelioration += Time.deltaTime;

            if (batiment.TempsAmelioration < batiment.NiveauVise.DureeAmelioration)
            {
                return this;
            }

            return new EtatActif();
        }

        public override void OnSortir(Batiment batiment)
        {
            batiment.AppliquerNiveauVise();
        }
    }
}