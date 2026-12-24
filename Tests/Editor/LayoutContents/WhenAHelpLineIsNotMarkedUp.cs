using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A layout whose help line, found by its class, is a plain label, and one whose is a marked-up one.</summary>
    internal sealed class WhenAHelpLineIsNotMarkedUp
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

        [Test]
        public void ThenThePlainOneIsReported()
        {
            List<string> problems = m_Names.CheckTexts(HelpLine(new Label()));

            Assert.AreEqual(1, problems.Count);
            StringAssert.Contains("its help line, of the class rpg-help-line, is a Label, so shows nothing: make it a MarkupLabel", problems[0]);
        }

        [Test]
        public void ThenTheMarkedUpOneIsNot()
        {
            CollectionAssert.IsEmpty(m_Names.CheckTexts(HelpLine(new MarkupLabel())));
        }

        private static VisualElement HelpLine(Label label)
        {
            label.AddToClassList("rpg-help-line");

            return label;
        }
    }
}
