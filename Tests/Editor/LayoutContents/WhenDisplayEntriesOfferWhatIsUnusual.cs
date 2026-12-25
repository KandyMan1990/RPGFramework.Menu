using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A window that is not 16:9, sizes out of order, and a rate no common display has.</summary>
    internal sealed class WhenDisplayEntriesOfferWhatIsUnusual
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.CONFIG, new ResolutionEntry { Sizes = new[] { "1920x1080", "1024x768" } },
                                              new FrameRateEntry { Rates = new[] { "50", "display" }, VSync = NamesToCheck.HELP, Unlimited = NamesToCheck.HELP },
                                              new FullScreenEntry { On = NamesToCheck.HELP, Off = NamesToCheck.HELP });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            CollectionAssert.IsEmpty(m_Problems);
        }
    }
}
