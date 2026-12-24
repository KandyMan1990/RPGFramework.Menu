using System;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>The Party, Item and Equip menus as fakes, and the menu that plays a tutorial.</summary>
    internal sealed class FakeMenuDatabase : IMenuDatabase
    {
        internal interface IFakePartyMenu : IMenu
        {
        }

        internal interface IFakeItemMenu : IMenu
        {
        }

        internal interface IFakeEquipMenu : IMenu
        {
        }

        Type IMenuDatabase.GetMenuType(ulong menuId)
        {
            if (menuId == MenuIds.Tutorial)
            {
                return typeof(ITutorialMenu);
            }

            if (menuId == MenuIds.Party)
            {
                return typeof(IFakePartyMenu);
            }

            return menuId == MenuIds.Item ? typeof(IFakeItemMenu) : typeof(IFakeEquipMenu);
        }
    }
}
