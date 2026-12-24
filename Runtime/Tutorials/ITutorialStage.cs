using System.Threading.Tasks;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>What a tutorial plays on, as the menu module hands it over.</summary>
    internal interface ITutorialStage
    {
        /// <summary>The menu on top, which its presses go to.</summary>
        IMenu Top { get; }

        /// <summary>Closes every menu the tutorial opened, and the tutorial, in one change.</summary>
        Task CloseTutorialAsync();
    }
}
