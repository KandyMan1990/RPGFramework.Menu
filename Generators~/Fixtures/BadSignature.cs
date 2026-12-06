// Expects RPGMENU002: a command returning a value.
namespace RPGFramework.Menu.Generators.Fixtures
{
    internal interface IBadSignatureMenu : IMenu
    {
        [MenuCommand]
        int Count(string name);
    }
}
