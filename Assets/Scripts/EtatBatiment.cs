namespace EtatsBatiment
{
    /// <summary>
    /// Classe de base d'un état de la machine à états d'un bâtiment.
    /// </summary>
    public abstract class EtatBatiment
    {
        /// <summary>Appelé une fois, quand le bâtiment entre dans cet état.</summary>
        public virtual void OnEntrer(Batiment batiment) { }

        /// <summary>
        /// Appelé à chaque frame dans cet état.
        /// </summary>
        /// <returns>L'état à utiliser à la prochaine frame (this pour rester dans l'état).</returns>
        public abstract EtatBatiment OnExecuter(Batiment batiment);

        /// <summary>Appelé une fois, quand le bâtiment quitte cet état.</summary>
        public virtual void OnSortir(Batiment batiment) { }
    }
}