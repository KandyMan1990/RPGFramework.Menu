using System.Threading.Tasks;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>A game's file of one tutorial.</summary>
    internal sealed class FakeTutorials : ITutorialDatabaseLoader
    {
        private readonly ITutorialDatabase m_Database;

        internal FakeTutorials(TutorialDefinition tutorial, float secondsBetweenPresses)
        {
            m_Database = new TutorialDatabase(secondsBetweenPresses, new[] { tutorial });
        }

        Task<ITutorialDatabase> ITutorialDatabaseLoader.LoadAsync() => Task.FromResult(m_Database);
    }
}
