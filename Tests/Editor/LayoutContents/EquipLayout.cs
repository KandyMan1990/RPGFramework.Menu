using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Equip menu's layout as the test project's is: the member, the slots and the list, with no commands.</summary>
    internal static class EquipLayout
    {
        internal static VisualElement SlotsAlone()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new ChosenMember { name = "Member" });
            layout.Add(new VisualElement { name = "Slots" });
            layout.Add(new ScrollView { name = "Pieces" });
            layout.Add(new Label { name = "Page" });
            layout.Add(new Label { name = "Pages" });

            return layout;
        }
    }
}
