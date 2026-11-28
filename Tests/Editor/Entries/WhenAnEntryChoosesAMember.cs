using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Entries
{
    /// <summary>The party menu's Status entry, choosing a member first.</summary>
    internal sealed class WhenAnEntryChoosesAMember
    {
        private MenuChoice m_Choice;

        [SetUp]
        public void SetUp()
        {
            m_Choice = new MenuEntry { Opens = MenuIds.STATUS, ChoosesMember = true }.ToChoice();
        }

        [Test]
        public void ThenItsChoiceSaysSo()
        {
            Assert.IsTrue(m_Choice.ChoosesMember);
        }
    }
}
