using System;
using System.Collections.Generic;
using RPGFramework.Menu.SharedTypes;
using UnityEditor;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// The project's tutorials, for another module's editor to name, and the menu each opens, which needs a layout as one a
    /// field's script opens does.
    /// </summary>
    internal sealed class TutorialNames : ITutorialNames
    {
        private readonly List<string> m_Names;

        public TutorialNames()
        {
            m_Names = Gather(tutorial => tutorial.Name);
        }

        IReadOnlyList<string> ITutorialNames.Names => m_Names;

        /// <summary>What <paramref name="read" /> gives for each of the project's tutorials, each once, sorted.</summary>
        internal static List<string> Gather(Func<TutorialEntry, string> read)
        {
            List<string> names = new List<string>();
            string[]     guids = AssetDatabase.FindAssets("t:" + nameof(TutorialDatabaseAsset));

            for (int i = 0; i < guids.Length; i++)
            {
                TutorialDatabaseAsset database = AssetDatabase.LoadAssetAtPath<TutorialDatabaseAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));

                for (int j = 0; j < database.Tutorials.Count; j++)
                {
                    string name = read(database.Tutorials[j]);

                    if (!string.IsNullOrEmpty(name) && !names.Contains(name))
                    {
                        names.Add(name);
                    }
                }
            }

            names.Sort(StringComparer.Ordinal);

            return names;
        }
    }

    /// <summary>The menus the project's tutorials open.</summary>
    internal sealed class TutorialMenuNames : IOpenedMenuNames
    {
        private readonly List<string> m_Names;

        public TutorialMenuNames()
        {
            m_Names = TutorialNames.Gather(tutorial => tutorial.Menu);
        }

        IReadOnlyList<string> IOpenedMenuNames.Names => m_Names;
    }
}
