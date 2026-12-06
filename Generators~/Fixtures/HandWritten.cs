// Expects RPGMENU003: a menu writing OnCommand itself.
namespace RPGFramework.Menu.Generators.Fixtures
{
    internal abstract class HandWrittenMenu : FixtureMenu
    {
        protected override void OnCommand(ulong command, int entry)
        {
        }
    }
}
