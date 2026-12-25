using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A level the project does not have, whose text it has none of either.</summary>
    internal sealed class WhenAGraphicsLevelIsNotTheProjects
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.CONFIG, new GraphicsEntry { name = "Graphics", Levels = new[] { "Ultra" }, Sheet = "PartyMenu" });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
            StringAssert.Contains("the entry 'Graphics' has 'Ultra' in its levels, which is not one of the project's quality levels", m_Problems[0]);
            StringAssert.Contains("has the value key PartyMenu/Ultra, which no sheet holds", m_Problems[1]);
        }
    }
}
