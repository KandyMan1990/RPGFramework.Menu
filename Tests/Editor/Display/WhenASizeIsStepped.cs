using NUnit.Framework;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Display
{
    internal sealed class WhenASizeIsStepped
    {
        private Vector2Int[] m_Sizes;

        [SetUp]
        public void SetUp()
        {
            m_Sizes = new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080), new Vector2Int(1920, 1200) };
        }

        [Test]
        public void ThenRightIsTheNextLarger()
        {
            Assert.AreEqual(new Vector2Int(1920, 1080), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1280, 720), 1));
        }

        [Test]
        public void ThenOneAsWideButTallerIsLarger()
        {
            Assert.AreEqual(new Vector2Int(1920, 1200), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1920, 1080), 1));
        }

        [Test]
        public void ThenLeftIsTheNextSmaller()
        {
            Assert.AreEqual(new Vector2Int(1920, 1080), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1920, 1200), -1));
        }

        [Test]
        public void ThenItStopsAtTheEnds()
        {
            Assert.AreEqual(new Vector2Int(1280, 720), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1280, 720), -1));
            Assert.AreEqual(new Vector2Int(1920, 1200), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1920, 1200), 1));
        }

        [Test]
        public void ThenASizeOfItsOwnStepsToTheNearestThatWay()
        {
            Assert.AreEqual(new Vector2Int(1920, 1080), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1500, 800), 1));
            Assert.AreEqual(new Vector2Int(1280, 720), DisplayChoices.StepSize(m_Sizes, new Vector2Int(1500, 800), -1));
        }

        [Test]
        public void ThenWithNoneToStepToItStays()
        {
            Assert.AreEqual(new Vector2Int(1024, 768), DisplayChoices.StepSize(new Vector2Int[0], new Vector2Int(1024, 768), 1));
        }
    }
}
