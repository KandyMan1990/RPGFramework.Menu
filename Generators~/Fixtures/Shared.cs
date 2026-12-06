using RPGFramework.Menu.SubMenus;

// Compiled with each fixture, alone, against Menu: a menu's UI, and a menu the fixtures' menus derive, never built.
namespace RPGFramework.Menu.Generators.Fixtures
{
    internal interface IFixtureMenuUI : IMenuUI
    {
    }

    internal abstract class FixtureMenu : Menu<IFixtureMenuUI>
    {
        protected FixtureMenu() : base(null, null, null, null, null, null, null, null)
        {
        }
    }
}
