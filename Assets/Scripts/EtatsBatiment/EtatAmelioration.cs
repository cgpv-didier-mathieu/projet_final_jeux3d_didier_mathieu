using UnityEngine;

namespace EtatsBatiment
{
    /// <summary>
    /// Représente l'état d'un bâtiment pendant son amélioration.
    /// </summary>
    public class EtatAmelioration : EtatBatiment
    {
        private bool visuelApplique;
        private bool ameliorationTerminee;
        private float tempsAnimationSortie;

        public override void OnEntrer(Batiment batiment)
        {
            batiment.TempsAmelioration = 0f;

            visuelApplique = false;
            ameliorationTerminee = false;
            tempsAnimationSortie = 0f;

            batiment.SuspendreRevenu();
            batiment.AfficherEchafaudage();
        }

        public override EtatBatiment OnExecuter(Batiment batiment)
        {
            batiment.TempsAmelioration += Time.deltaTime;

            float tempsRestant = batiment.NiveauVise.DureeAmelioration - batiment.TempsAmelioration;

            if (tempsRestant <= 0f && !visuelApplique)
            {
                batiment.AppliquerVisuelNiveauVise();
                batiment.MasquerEchafaudage();

                visuelApplique = true;
                ameliorationTerminee = true;
            }

            if (ameliorationTerminee)
            {
                tempsAnimationSortie += Time.deltaTime;

                if (tempsAnimationSortie >= 1f)
                {
                    return new EtatActif();
                }
            }

            return this;
        }

        public override void OnSortir(Batiment batiment)
        {
            batiment.AppliquerNiveauVise();
        }
    }
}
