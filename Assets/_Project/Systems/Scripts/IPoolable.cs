namespace Archery.Systems
{
    /// <summary>
    /// Interface optionnelle : un script de la flèche (ex. Arrow d'Ahamed) peut l'implémenter
    /// pour se réinitialiser quand ArrowPool la ressort ou la range.
    /// </summary>
    public interface IPoolable
    {
        /// <summary>Appelé juste après que la flèche sort du pool (déjà active et positionnée).</summary>
        void OnTakenFromPool();

        /// <summary>Appelé juste avant que la flèche retourne dans le pool (encore active).</summary>
        void OnReturnedToPool();
    }
}
