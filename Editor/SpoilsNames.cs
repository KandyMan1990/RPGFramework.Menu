using System;
using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEditor;

namespace RPGFramework.Menu.Editor
{
    /// <summary>What the project's battles can give, as each battle module's editor lists it.</summary>
    internal static class SpoilsNames
    {
        /// <summary>The name of every kind of points a battle can give, each once, sorted.</summary>
        internal static List<string> FindPoints()
        {
            List<string>             points = new List<string>();
            List<IBattleSpoilsNames> found  = FindAll();

            for (int i = 0; i < found.Count; i++)
            {
                for (int j = 0; j < found[i].Points.Count; j++)
                {
                    if (!points.Contains(found[i].Points[j]))
                    {
                        points.Add(found[i].Points[j]);
                    }
                }
            }

            points.Sort(StringComparer.Ordinal);

            return points;
        }

        /// <summary>Whether any battle gives anything, so that the victory screens can open.</summary>
        internal static bool IsAnythingGiven()
        {
            List<IBattleSpoilsNames> found = FindAll();

            for (int i = 0; i < found.Count; i++)
            {
                if (found[i].AnyGiven)
                {
                    return true;
                }
            }

            return false;
        }

        private static List<IBattleSpoilsNames> FindAll()
        {
            List<IBattleSpoilsNames> found = new List<IBattleSpoilsNames>();
            TypeCache.TypeCollection types = TypeCache.GetTypesDerivedFrom<IBattleSpoilsNames>();

            for (int i = 0; i < types.Count; i++)
            {
                if (!types[i].IsAbstract)
                {
                    found.Add((IBattleSpoilsNames)Activator.CreateInstance(types[i]));
                }
            }

            return found;
        }
    }

    /// <summary>The victory screens, which the module router opens, where a battle of the project's gives something to show.</summary>
    internal sealed class SpoilsMenuNames : IOpenedMenuNames
    {
        private readonly string[] m_Names;

        public SpoilsMenuNames()
        {
            m_Names = SpoilsNames.IsAnythingGiven() ? new[] { MenuIds.SPOILS } : Array.Empty<string>();
        }

        IReadOnlyList<string> IOpenedMenuNames.Names => m_Names;

        int IOpenedMenuNames.MostParties => 0;
    }
}
