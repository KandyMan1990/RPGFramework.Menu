using System.Threading.Tasks;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// Reads the game's tutorials from their file in StreamingAssets, for whatever plays one to hold while it does. It holds
    /// nothing itself, so nothing of them stays in memory between two played.
    /// </summary>
    internal interface ITutorialDatabaseLoader
    {
        /// <summary>The tutorials as their file holds them now; none for a game with no file of them.</summary>
        Task<ITutorialDatabase> LoadAsync();
    }
}
