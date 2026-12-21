using System;
using System.Diagnostics;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Authoring only. The name a menu is opened by, on the interface it is bound to —
    /// <c>[MenuName(MenuIds.PARTY)]</c> — and what it is opened on, nothing when left out —
    /// <c>[MenuName(MenuIds.SHOP, MenuArgumentType.Shop)]</c> — so the editor knows every menu, the framework's and a
    /// game's: the Menu UI Provider's inspector offers each a layout, one with none is reported before the game runs, and
    /// another module's editor offers each by name with the argument it reads.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Interface | AttributeTargets.Class, Inherited = false)]
    public sealed class MenuNameAttribute : Attribute
    {
#if UNITY_EDITOR
        internal string Name { get; }

        internal MenuArgumentType Argument { get; }
#endif

        public MenuNameAttribute(string name, MenuArgumentType argument = MenuArgumentType.None)
        {
#if UNITY_EDITOR
            Name     = name;
            Argument = argument;
#endif
        }
    }
}
