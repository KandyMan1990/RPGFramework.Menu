using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Started from the party menu, its last press closing the menu it opened.</summary>
    internal sealed class WhenATutorialBelongsToACodexEntry
    {
        private const ulong ENTRY = 1234;

        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(ENTRY, new[] { TutorialStep.Press(CoreActions.Cancel, 1) });

            m_Game.PlayFromThePartyMenu(0);
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        // In the player's own playthrough, as the save it played on is gone.
        [Test]
        public void ThenTheCodexIsReadOnceThePlaythroughIsBack()
        {
            string[] expected = { "aside for a save of 3", "Item opens", "0.5 seconds", "Item Cancel", "Item closes", "put back", "codex read", "codex let go", "Party is back" };

            CollectionAssert.AreEqual(expected, m_Game.Log);
        }
    }
}
