using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A command in the text of a value, which is shown as written.</summary>
    internal sealed class WhenAnEntrysValueHoldsACommand
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();

            m_Names.Texts.GiveACommand(NamesToCheck.HELP);

            m_Problems = m_Names.CheckTexts(new FullScreenEntry { On = NamesToCheck.HELP, Off = "PartyMenu/Off" });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains($"Layout: the value '{NamesToCheck.HELP}', in {FakeMenuTexts.COMMAND}", m_Problems[0]);
        }
    }
}
