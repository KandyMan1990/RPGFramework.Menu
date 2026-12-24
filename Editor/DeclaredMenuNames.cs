using System.Collections.Generic;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu.Editor
{
    /// <summary>Every declared menu, for another module's editor: Field's offers each to a script that opens one.</summary>
    internal sealed class DeclaredMenuNames : IMenuNames
    {
        private readonly DeclaredMenu[] m_Menus;
        private readonly List<string>   m_Names;

        public DeclaredMenuNames() : this(DeclaredMenus.FindAll())
        {
        }

        internal DeclaredMenuNames(DeclaredMenu[] menus)
        {
            m_Menus = menus;
            m_Names = new List<string>(m_Menus.Length);

            for (int i = 0; i < m_Menus.Length; i++)
            {
                string name = m_Menus[i].Name;

                if (name.Length > 0 && !m_Names.Contains(name))
                {
                    m_Names.Add(name);
                }
            }
        }

        IReadOnlyList<string> IMenuNames.Names => m_Names;

        bool IMenuNames.TryGetArgument(string menu, out MenuArgumentType argument)
        {
            for (int i = 0; i < m_Menus.Length; i++)
            {
                if (m_Menus[i].Name == menu)
                {
                    argument = m_Menus[i].Argument;
                    return true;
                }
            }

            argument = MenuArgumentType.None;
            return false;
        }
    }
}
