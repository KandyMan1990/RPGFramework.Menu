using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A page's one link, 50 high and 400 down it, the view 300 high.</summary>
    internal sealed class WhenALinkIsOutOfView
    {
        private CodexLinkSpan[] m_Links;

        [SetUp]
        public void SetUp()
        {
            m_Links = new[] { new CodexLinkSpan(400f, 450f) };
        }

        [Test]
        public void ThenThePageOpensWithNoneChosen()
        {
            Assert.That(CodexLinks.Keep(m_Links, 0, From(0f)), Is.EqualTo(CodexLinks.NONE));
        }

        [Test]
        public void ThenDownScrollsInPlaceOfMoving()
        {
            Assert.That(CodexLinks.Next(m_Links, CodexLinks.NONE, 1, From(0f)), Is.EqualTo(CodexLinks.NONE));
        }

        [Test]
        public void ThenLessThanHalfOfItShowingIsStillOut()
        {
            Assert.That(CodexLinks.Next(m_Links, CodexLinks.NONE, 1, From(120f)), Is.EqualTo(CodexLinks.NONE));
        }

        [Test]
        public void ThenHalfOfItShowingBringsItIn()
        {
            Assert.That(CodexLinks.Next(m_Links, CodexLinks.NONE, 1, From(125f)), Is.EqualTo(0));
        }

        [Test]
        public void ThenScrolledPastItIsNoLongerChosen()
        {
            Assert.That(CodexLinks.Keep(m_Links, 0, From(430f)), Is.EqualTo(CodexLinks.NONE));
        }

        [Test]
        public void ThenAPageWithNoLinksHasNoneToChoose()
        {
            Assert.That(CodexLinks.Keep(new CodexLinkSpan[0], 0, From(0f)), Is.EqualTo(CodexLinks.NONE));
        }

        private static CodexLinkSpan From(float top) => new CodexLinkSpan(top, top + 300f);
    }
}
