using System.Collections;
using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.Tests.Members;
using RPGFramework.Menu.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>
    /// The Shop menu's UI open in an editor window's panel, from the layout beside this file, <c>ShopLayout.uxml</c>: Buy and
    /// Sell over a list two rows high.
    /// </summary>
    internal sealed class ShopPanel
    {
        private const string LAYOUT      = "Packages/com.rpgframework.menu/Tests/Editor/Shops/ShopLayout.uxml";
        private const string ROW_LAYOUT  = "Packages/com.rpgframework.menu/Tests/Editor/Shops/ShopRowLayout.uxml";
        private const int    MOST_FRAMES = 300;
        private const string TWO_PAGES   = "2";

        private readonly EditorWindow m_Window;
        private readonly IShopMenuUI  m_UI;

        internal ShopPanel(params ulong[] wares)
        {
            GameMenuUIProvider layouts = new GameMenuUIProvider();
            FakeParty          nobody  = new FakeParty(new int[0], new bool[0]);

            layouts.Add(MenuIds.Shop, AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUT));
            layouts.ShopSlot = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ROW_LAYOUT);

            m_Window = EditorWindow.GetWindow<PanelWindow>();
            m_UI     = new ShopMenuUI(layouts, new FakeLocalisation(), new FakeMarkup(), null, null, nobody);

            m_UI.SetShop(0, new string[0], wares.Length);

            // It goes on to its fade a frame at a time, with nothing left to do.
            Task entering = m_UI.OnEnterAsync(m_Window.rootVisualElement, MenuIds.Shop);

            Assert.IsNull(entering.Exception);

            Show(wares);
            m_UI.SetInputEnabled(true);
        }

        internal IMenuUI UI => m_UI;

        internal MenuNotice Notice => m_Window.rootVisualElement.Q<MenuNotice>();

        /// <summary>The element with the cursor.</summary>
        internal VisualElement Focused => m_Window.rootVisualElement.focusController.focusedElement as VisualElement;

        internal void Show(params ulong[] wares)
        {
            ShopRow[] rows = new ShopRow[wares.Length];

            for (int i = 0; i < wares.Length; i++)
            {
                rows[i] = new ShopRow(null, new FakeGoods(0, wares[i], 0, 0), 0, 0, true);
            }

            m_UI.ShowRows(rows);
        }

        /// <summary>Repaints until the list knows how many rows make a page, for a list of two pages.</summary>
        internal IEnumerator LayOut()
        {
            Label pages = m_Window.rootVisualElement.Q<Label>("Pages");

            for (int i = 0; i < MOST_FRAMES && pages.text != TWO_PAGES; i++)
            {
                m_Window.Repaint();

                yield return null;
            }
        }

        internal void FocusRow(int row)
        {
            m_UI.FocusRow(row);
        }

        internal void FocusEntry(int entry)
        {
            m_UI.FocusEntry(entry);
        }

        internal void Close()
        {
            m_Window.Close();
        }

        internal sealed class PanelWindow : EditorWindow
        {
        }
    }
}
