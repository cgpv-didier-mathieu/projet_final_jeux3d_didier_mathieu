namespace EtatsBatiment
{
    /// <summary>
    /// État normal d'un bâtiment posé : il produit son revenu et attend une demande d'amélioration.
    /// </summary>
    public class EtatActif : EtatBatiment
    {
        public override EtatBatiment OnExecuter(Batiment batiment)
        {
            if (batiment.AmeliorationDemandee)
            {
                return new EtatAmelioration();
            }

            return this;
        }
    }
}