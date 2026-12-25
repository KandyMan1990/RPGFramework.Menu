using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Display
{
    /// <summary>The four entries of a layout beside this file, <c>DisplayEntries.uxml</c>, as Unity reads them.</summary>
    internal sealed class WhenDisplayEntriesAreReadFromTheirLayout
    {
        private const string LAYOUT = "Packages/com.rpgframework.menu/Tests/Editor/Display/DisplayEntries.uxml";
        
        private VisualElement m_Layout;

        [SetUp]
        public void SetUp()
        {
            m_Layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUT).Instantiate();
        }

        [Test]
        public void ThenTheWindowsAreTheLayouts()
        {
            CollectionAssert.AreEqual(new[] { new Vector2Int(960, 540), new Vector2Int(1280, 720) }, m_Layout.Q<ResolutionEntry>().ToWindowSizes());
        }

        [Test]
        public void ThenTheRatesAreTheLayouts()
        {
            CollectionAssert.AreEqual(new[] { FrameRateEntry.VSYNC, "30", FrameRateEntry.UNLIMITED }, m_Layout.Q<FrameRateEntry>().Rates);
        }

        [Test]
        public void ThenEachValueInWordsHasItsKey()
        {
            CollectionAssert.AreEqual(new[] { "Generic/On", "Generic/Off" }, m_Layout.Q<FullScreenEntry>().ValueKeys);
            CollectionAssert.AreEqual(new[] { "ConfigMenu/VSync", "ConfigMenu/Unlimited" }, m_Layout.Q<FrameRateEntry>().ValueKeys);
        }

        [Test]
        public void ThenALevelsNameIsItsKey()
        {
            CollectionAssert.AreEqual(new[] { "ConfigMenu/Performance", "ConfigMenu/Quality" }, m_Layout.Q<GraphicsEntry>().ValueKeys);
        }
    }
}
