// Expects no error, and OnCommand written as each file in Expected holds it.
namespace RPGFramework.Menu.Generators.Fixtures
{
    internal interface IBestiaryMenu : IMenu
    {
        [MenuCommand]
        void Sort();

        [MenuCommand]
        void Show(int entry);

        void Refresh();
    }

    internal interface IExtraCommands
    {
        [MenuCommand]
        void Extra();
    }

    internal abstract partial class BestiaryMenu : FixtureMenu, IBestiaryMenu, IExtraCommands
    {
        void IBestiaryMenu.Sort()
        {
        }

        void IBestiaryMenu.Show(int entry)
        {
        }

        void IBestiaryMenu.Refresh()
        {
        }

        void IExtraCommands.Extra()
        {
        }
    }

    internal partial class Outer
    {
        internal abstract partial class NestedMenu<T> : FixtureMenu, IExtraCommands
        {
            void IExtraCommands.Extra()
            {
            }
        }
    }

    internal abstract class NoCommandsMenu : FixtureMenu
    {
    }

    internal sealed class NotAMenu : IExtraCommands
    {
        void IExtraCommands.Extra()
        {
        }
    }
}
