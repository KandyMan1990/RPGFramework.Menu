using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Display
{
    internal sealed class WhenALevelIsStepped
    {
        private string[] m_Levels;

        [SetUp]
        public void SetUp()
        {
            m_Levels = new[] { "Performance", "Balanced", "Quality" };
        }

        [Test]
        public void ThenRightIsTheNext()
        {
            Assert.AreEqual("Balanced", DisplayChoices.StepLevel(m_Levels, "Performance", 1));
        }

        [Test]
        public void ThenLeftIsTheOneBefore()
        {
            Assert.AreEqual("Balanced", DisplayChoices.StepLevel(m_Levels, "Quality", -1));
        }

        [Test]
        public void ThenItStopsAtTheEnds()
        {
            Assert.AreEqual("Performance", DisplayChoices.StepLevel(m_Levels, "Performance", -1));
            Assert.AreEqual("Quality", DisplayChoices.StepLevel(m_Levels, "Quality", 1));
        }

        [Test]
        public void ThenOneNotAmongThemStepsToTheFirst()
        {
            Assert.AreEqual("Performance", DisplayChoices.StepLevel(m_Levels, "Mobile", 1));
            Assert.AreEqual("Performance", DisplayChoices.StepLevel(m_Levels, "Mobile", -1));
        }
    }
}
