namespace EtatsBatiment
{
    /// <summary>
    /// État du bâtiment tant qu'il est déplacé par le joueur et pas encore posé.
    /// </summary>
    public class EtatConstruction : EtatBatiment
    {
        public override EtatBatiment OnExecuter(Batiment batiment)
        {
            if (batiment.EstPlace)
            {
                return new EtatActif();
            }

            return this;
        }
    }
}