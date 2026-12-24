using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A text holding a command, which a label shows as it is written and a marked-up label reads.</summary>
    internal sealed class WhenAPlainLabelHoldsACommand
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        private const string TITLE = "PartyMenu/Title";

        [Test]
        public void ThenItIsReported()
        {
            m_Names.Texts.GiveACommand(TITLE);

            List<string> problems = m_Names.CheckTexts(Bound(new Label(), "text"));

            CollectionAssert.AreEqual(new[] { "Layout: the text 'PartyMenu/Title', in " + FakeMenuTexts.COMMAND }, problems);
        }

        [Test]
        public void ThenAMarkedUpLabelsIsNot()
        {
            m_Names.Texts.GiveACommand(TITLE);

            CollectionAssert.IsEmpty(m_Names.CheckTexts(Bound(new MarkupLabel(), nameof(MarkupLabel.markup))));
        }

        [Test]
        public void ThenAMarkedUpLabelsOwnProblemIs()
        {
            m_Names.Texts.GiveAProblem(TITLE);

            Assert.AreEqual(1, m_Names.CheckTexts(Bound(new MarkupLabel(), nameof(MarkupLabel.markup))).Count);
        }

        [Test]
        public void ThenAMarkedUpLabelsPlainTextIsReported()
        {
            m_Names.Texts.GiveACommand(TITLE);

            Assert.AreEqual(1, m_Names.CheckTexts(Bound(new MarkupLabel(), "text")).Count);
        }

        private static VisualElement Bound(Label label, string property)
        {
            label.SetBinding(property, new StaticLocalisedText { Key = TITLE });

            return label;
        }
    }
}
