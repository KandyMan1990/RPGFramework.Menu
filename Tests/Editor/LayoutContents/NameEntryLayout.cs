using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>What name entry's layout needs, as the Menu Sample's has it, the letters under a key the sheet holds.</summary>
    internal static class NameEntryLayout
    {
        internal static LetterPage Page() => new LetterPage { Command = nameof(INameEntryMenu.ShowPage), Letters = NamesToCheck.HELP };

        internal static MenuEntry Type() => new MenuEntry { Command = nameof(INameEntryMenu.Type) };

        internal static MenuEntry Confirm() => new MenuEntry { Command = nameof(INameEntryMenu.Confirm) };

        internal static NamePlaces Places(int longest) => new NamePlaces { Longest = longest };
    }
}
