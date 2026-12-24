using System.Collections.Generic;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>An author's playing of a tutorial, keeping what it is told.</summary>
    internal sealed class FakeRehearsal : ITutorialRehearsal
    {
        private readonly int         m_StopAt;
        private readonly List<ulong> m_Pressed;

        internal FakeRehearsal(int stopAt)
        {
            m_StopAt  = stopAt;
            m_Pressed = new List<ulong>();
            MovedStep = -1;
        }

        /// <summary>The buttons the author pressed, in order.</summary>
        internal List<ulong> Pressed => m_Pressed;

        /// <summary>The step whose words were moved; below 0 for none.</summary>
        internal int MovedStep { get; private set; }

        /// <summary>Where they were moved to.</summary>
        internal Vector2Int MovedTo { get; private set; }

        int ITutorialRehearsal.StopAt => m_StopAt;

        void ITutorialRehearsal.OnWordsMoved(int step, Vector2Int position)
        {
            MovedStep = step;
            MovedTo   = position;
        }

        void ITutorialRehearsal.OnMoving(ICursorMenu menu)
        {
        }

        void ITutorialRehearsal.OnMoved(NavigationMoveEvent.Direction direction, ICursorMenu menu)
        {
        }

        void ITutorialRehearsal.OnPressed(ulong button, ICursorMenu menu)
        {
            m_Pressed.Add(button);
        }
    }
}
