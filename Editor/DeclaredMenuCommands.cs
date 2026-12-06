using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;

namespace RPGFramework.Menu.Editor
{
    /// <summary>A command a menu declares with <see cref="MenuCommandAttribute" />, and the name of the menu it is.</summary>
    internal readonly struct DeclaredMenuCommand
    {
        internal readonly string Name;
        internal readonly string Menu;

        internal DeclaredMenuCommand(string name, string menu)
        {
            Name = name;
            Menu = menu;
        }
    }

    /// <summary>
    /// Every command declared with a <see cref="MenuCommandAttribute" /> on a menu's interface, ordered by menu, then by
    /// name. A command on an interface with no <see cref="MenuNameAttribute" /> is not offered: the debug room's, added in
    /// code.
    /// </summary>
    internal static class DeclaredMenuCommands
    {
        // Counting them first would take the same walk over each method's interface, so they are listed as found.
        internal static DeclaredMenuCommand[] FindAll()
        {
            TypeCache.MethodCollection methods  = TypeCache.GetMethodsWithAttribute<MenuCommandAttribute>();
            List<DeclaredMenuCommand>  commands = new List<DeclaredMenuCommand>();

            for (int i = 0; i < methods.Count; i++)
            {
                MenuNameAttribute menu = methods[i].DeclaringType?.GetCustomAttribute<MenuNameAttribute>(false);

                if (menu != null && methods[i].DeclaringType.IsInterface)
                {
                    commands.Add(new DeclaredMenuCommand(methods[i].Name, menu.Name));
                }
            }

            commands.Sort((a, b) =>
            {
                int byMenu = string.CompareOrdinal(a.Menu, b.Menu);

                return byMenu != 0 ? byMenu : string.CompareOrdinal(a.Name, b.Name);
            });

            return commands.ToArray();
        }
    }
}
