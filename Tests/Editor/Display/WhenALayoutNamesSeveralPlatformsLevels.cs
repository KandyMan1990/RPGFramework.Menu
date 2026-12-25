using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Display
{
    /// <summary>A computer's levels and a console's, on a computer that has the first three.</summary>
    internal sealed class WhenALayoutNamesSeveralPlatformsLevels
    {
        private FakeDisplay m_Display;
        private string[]    m_Layout;

        [SetUp]
        public void SetUp()
        {
            m_Display = new FakeDisplay();
            m_Layout  = new[] { "Low", "Medium", "High", "Performance", "Quality" };

            m_Display.Levels = new[] { "High", "Medium", "Low" };
        }

        [Test]
        public void ThenOnlyThePlatformsAreOfferedInTheLayoutsOrder()
        {
            CollectionAssert.AreEqual(new[] { "Low", "Medium", "High" }, DisplayChoices.LevelsOn(m_Display, m_Layout));
        }

        [Test]
        public void ThenNoneIsOfferedWhereThePlatformHasNone()
        {
            m_Display.Levels = new[] { "Mobile" };

            CollectionAssert.IsEmpty(DisplayChoices.LevelsOn(m_Display, m_Layout));
        }
    }
}
