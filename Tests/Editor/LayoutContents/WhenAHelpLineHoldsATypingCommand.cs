using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>An entry and the Codex menu's page, each with a help text that holds a command only a message can use.</summary>
    internal sealed class WhenAHelpLineHoldsATypingCommand
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheEntrysIsReported()
        {
            m_Names.Texts.GiveAProblem(NamesToCheck.HELP);

            List<string> problems = m_Names.CheckTexts(new MenuEntry { Help = NamesToCheck.HELP });

            CollectionAssert.AreEqual(new[] { "Layout: the help 'PartyMenu/SaveHelp', in " + FakeMenuTexts.PROBLEM }, problems);
        }

        [Test]
        public void ThenThePagesIsReported()
        {
            m_Names.Texts.GiveAProblem(NamesToCheck.HELP);

            List<string> problems = m_Names.CheckTexts(new CodexText { Help = NamesToCheck.HELP });

            Assert.AreEqual(1, problems.Count);
        }

        [Test]
        public void ThenHelpWithACommandForAMenuIsNot()
        {
            m_Names.Texts.GiveACommand(NamesToCheck.HELP);

            CollectionAssert.IsEmpty(m_Names.CheckTexts(new MenuEntry { Help = NamesToCheck.HELP }));
        }
    }
}
