#if UNITY_EDITOR
using System;
using System.Reflection;
using RPGFramework.Menu.SharedTypes;
using UnityEditor;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Authoring only. A menu the editor knows of, by the <see cref="MenuNameAttribute" /> on its type, and what it is
    /// opened on.
    /// </summary>
    internal readonly struct DeclaredMenu
    {
        internal readonly string           Name;
        internal readonly Type             Menu;
        internal readonly MenuArgumentType Argument;

        internal DeclaredMenu(string name, Type menu, MenuArgumentType argument = MenuArgumentType.None)
        {
            Name     = name;
            Menu     = menu;
            Argument = argument;
        }
    }

    /// <summary>Authoring only. Every menu declared with a <see cref="MenuNameAttribute" />, ordered by name.</summary>
    internal static class DeclaredMenus
    {
        internal static DeclaredMenu[] FindAll()
        {
            TypeCache.TypeCollection types = TypeCache.GetTypesWithAttribute<MenuNameAttribute>();
            DeclaredMenu[]           menus = new DeclaredMenu[types.Count];

            for (int i = 0; i < types.Count; i++)
            {
                MenuNameAttribute declared = types[i].GetCustomAttribute<MenuNameAttribute>(false);

                menus[i] = new DeclaredMenu(declared.Name ?? string.Empty, types[i], declared.Argument);
            }

            Array.Sort(menus, (a, b) => string.CompareOrdinal(a.Name, b.Name));

            return menus;
        }
    }
}
#endif
