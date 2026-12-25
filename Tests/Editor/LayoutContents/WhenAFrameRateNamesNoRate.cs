using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A rate written with its unit, and a zero.</summary>
    internal sealed class WhenAFrameRateNamesNoRate
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.CONFIG, new FrameRateEntry { name = "FrameRate", Rates = new[] { "vsync", "60fps", "0" }, VSync = NamesToCheck.HELP, Unlimited = NamesToCheck.HELP });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenEachIsReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
            StringAssert.Contains("the entry 'FrameRate' has '60fps' in its rates, which is not a number of frames a second, vsync, display or unlimited", m_Problems[0]);
            StringAssert.Contains("has '0' in its rates", m_Problems[1]);
        }
    }
}
