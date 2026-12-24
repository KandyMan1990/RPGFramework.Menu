using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A link with a picture, 900 high from the top of its page, the view 300 high.</summary>
    internal sealed class WhenALinkIsTallerThanThePage
    {
        private CodexLinkSpan[] m_Links;

        [SetUp]
        public void SetUp()
        {
            m_Links = new[] { new CodexLinkSpan(0f, 900f) };
        }

        [Test]
        public void ThenItIsChosenWhereItFillsTheView()
        {
            Assert.That(CodexLinks.Keep(m_Links, 0, new CodexLinkSpan(300f, 600f)), Is.EqualTo(0));
        }

        [Test]
        public void ThenItIsChosenUntilHalfTheViewIsPastIt()
        {
            Assert.That(CodexLinks.Keep(m_Links, 0, new CodexLinkSpan(751f, 1051f)), Is.EqualTo(CodexLinks.NONE));
        }
    }
}
