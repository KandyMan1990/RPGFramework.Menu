using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>Two links followed, from the Basics' second, a little way down, and then from Moving's first.</summary>
    internal sealed class WhenCancelIsPressedAfterALink
    {
        private const ulong BASICS = 1;
        private const ulong MOVING = 2;

        private CodexTrail m_Trail;

        [SetUp]
        public void SetUp()
        {
            m_Trail = new CodexTrail();

            m_Trail.Follow(new CodexStep(BASICS, new CodexPlace(120f, 1), true));
            m_Trail.Follow(new CodexStep(MOVING, default, false));
        }

        [Test]
        public void ThenThePageLeftLastShows()
        {
            m_Trail.TryGoBack(out CodexStep step);

            Assert.That(step.Entry, Is.EqualTo(MOVING));
        }

        [Test]
        public void ThenAgainThePageBeforeItShows()
        {
            m_Trail.TryGoBack(out _);
            m_Trail.TryGoBack(out CodexStep step);

            Assert.That(step.Entry, Is.EqualTo(BASICS));
        }

        [Test]
        public void ThenItIsScrolledAsItWas()
        {
            m_Trail.TryGoBack(out _);
            m_Trail.TryGoBack(out CodexStep step);

            Assert.That(step.Place.Scroll, Is.EqualTo(120f));
        }

        [Test]
        public void ThenTheLinkFollowedIsChosen()
        {
            m_Trail.TryGoBack(out _);
            m_Trail.TryGoBack(out CodexStep step);

            Assert.That(step.Place.Link, Is.EqualTo(1));
        }

        [Test]
        public void ThenTheFirstPageHasNoneBeforeIt()
        {
            m_Trail.TryGoBack(out _);
            m_Trail.TryGoBack(out _);

            Assert.IsFalse(m_Trail.TryGoBack(out _));
        }

        [Test]
        public void ThenReadingFromTheListForgetsThem()
        {
            m_Trail.Clear();

            Assert.IsFalse(m_Trail.TryGoBack(out _));
        }
    }
}
