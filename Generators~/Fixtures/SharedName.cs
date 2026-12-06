// Expects RPGMENU004: two commands under one name.
namespace RPGFramework.Menu.Generators.Fixtures
{
    internal interface IFirstCommands
    {
        [MenuCommand]
        void Sort();
    }

    internal interface ISecondCommands
    {
        [MenuCommand]
        void Sort();
    }

    internal abstract partial class SharedNameMenu : FixtureMenu, IFirstCommands, ISecondCommands
    {
        void IFirstCommands.Sort()
        {
        }

        void ISecondCommands.Sort()
        {
        }
    }
}
