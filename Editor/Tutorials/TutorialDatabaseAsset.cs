using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// The game's tutorials, each playing the menus by itself, as an author writes them. Never part of a build: its
    /// inspector's Export writes them all to one file in StreamingAssets, which a player reads as a tutorial is opened. A
    /// project has one, or none where nothing is taught so.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Menu/Tutorial Database", fileName = "Tutorial Database")]
    internal sealed class TutorialDatabaseAsset : ScriptableObject
    {
        internal const string TUTORIALS = nameof(m_Tutorials);

        [SerializeField, Min(0f), Tooltip("The seconds before each of a tutorial's presses, and before each of its windows opens")]
        private float m_TimeBetweenPresses = 0.5f;

        [SerializeField, Tooltip("The game's tutorials")]
        private TutorialEntry[] m_Tutorials = Array.Empty<TutorialEntry>();

        internal float TimeBetweenPresses => m_TimeBetweenPresses;

        internal IReadOnlyList<TutorialEntry> Tutorials => m_Tutorials;
    }
}
