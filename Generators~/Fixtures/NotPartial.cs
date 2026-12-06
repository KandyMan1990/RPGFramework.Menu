// Expects RPGMENU001: a menu with commands that is not partial.
namespace RPGFramework.Menu.Generators.Fixtures
{
    internal interface INotPartialMenu : IMenu
    {
        [MenuCommand]
        void Sort();
    }

    internal abstract class NotPartialMenu : FixtureMenu, INotPartialMenu
    {
        void INotPartialMenu.Sort()
        {
        }
    }
}
