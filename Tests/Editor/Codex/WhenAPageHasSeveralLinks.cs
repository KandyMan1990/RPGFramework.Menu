using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A page 300 high in view from its top, its four links at 100, 160, 220 and, below the view, 400.</summary>
    internal sealed class WhenAPageHasSeveralLinks
    {
        private CodexLinkSpan[] m_Links;
        private CodexLinkSpan   m_View;

        [SetUp]
        public void SetUp()
        {
            m_View  = new CodexLinkSpan(0f, 300f);
            m_Links = new[]
                      {
                          new CodexLinkSpan(100f, 150f),
                          new CodexLinkSpan(160f, 210f),
                          new CodexLinkSpan(220f, 270f),
                          new CodexLinkSpan(400f, 450f)
                      };
        }

        [Test]
        public void ThenItOpensOnTheFirst()
        {
            Assert.That(CodexLinks.Keep(m_Links, 0, m_View), Is.EqualTo(0));
        }

        [Test]
        public void ThenDownGoesToTheNext()
        {
            Assert.That(CodexLinks.Next(m_Links, 0, 1, m_View), Is.EqualTo(1));
        }

        [Test]
        public void ThenUpGoesToTheOneBefore()
        {
            Assert.That(CodexLinks.Next(m_Links, 2, -1, m_View), Is.EqualTo(1));
        }

        [Test]
        public void ThenUpFromTheFirstGoesToNone()
        {
            Assert.That(CodexLinks.Next(m_Links, 0, -1, m_View), Is.EqualTo(CodexLinks.NONE));
        }

        [Test]
        public void ThenDownFromTheLastInViewGoesToNone()
        {
            Assert.That(CodexLinks.Next(m_Links, 2, 1, m_View), Is.EqualTo(CodexLinks.NONE));
        }

        [Test]
        public void ThenWithNoneChosenDownGoesToTheFirstInView()
        {
            CodexLinkSpan lower = new CodexLinkSpan(155f, 455f);

            Assert.That(CodexLinks.Next(m_Links, CodexLinks.NONE, 1, lower), Is.EqualTo(1));
        }

        [Test]
        public void ThenWithNoneChosenUpGoesToTheLastInView()
        {
            Assert.That(CodexLinks.Next(m_Links, CodexLinks.NONE, -1, m_View), Is.EqualTo(2));
        }
    }
}
