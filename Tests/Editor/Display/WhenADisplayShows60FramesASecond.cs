using NUnit.Framework;
using RPGFramework.Core.Display;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.Display
{
    /// <summary>The rates an entry offers with none written in its layout.</summary>
    internal sealed class WhenADisplayShows60FramesASecond
    {
        private FakeDisplay m_Display;
        private string[]    m_Rates;

        [SetUp]
        public void SetUp()
        {
            m_Display = new FakeDisplay();
            m_Rates   = new FrameRateEntry().Rates;

            m_Display.DisplayRate = 60;
        }

        [Test]
        public void ThenNoneAboveItIsOfferedNorItsOwnTwice()
        {
            CollectionAssert.AreEqual(new ushort[] { FrameRates.VSYNC, 30, 60, FrameRates.UNLIMITED }, DisplayChoices.RatesOn(m_Display, m_Rates));
        }
    }
}
