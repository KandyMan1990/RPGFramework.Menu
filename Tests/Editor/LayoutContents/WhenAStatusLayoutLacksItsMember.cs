using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A Status layout whose member a game named otherwise.</summary>
    internal sealed class WhenAStatusLayoutLacksItsMember
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new ChosenMember { name = "Hero" });

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckElements("Status", typeof(StatusMenuUI), layout, m_Problems);
        }

        [Test]
        public void ThenTheMemberIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Status: there is no ChosenMember named Member, which StatusMenuUI finds by name", m_Problems[0]);
        }
    }
}
