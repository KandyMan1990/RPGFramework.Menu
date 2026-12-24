using System.Collections.Generic;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using RPGFramework.Menu.Tutorials;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Turns what an author presses in the menus into a tutorial's steps: the moves of the cursor into going to what it comes
    /// to rest on, by name, and everything else into presses, the same button again counted on the step it has.
    /// </summary>
    internal sealed class TutorialRecorder
    {
        private readonly ulong[]                   m_Names;
        private readonly Dictionary<ulong, string> m_NamesByHash;
        private readonly Dictionary<ulong, string> m_Buttons;
        private readonly HashSet<ulong>            m_Reachable;
        private readonly List<RecordedStep>        m_Steps;

        // What the cursor was on before the move being made; 0 for nothing with a name.
        private ulong m_Before;

        // What the steps so far leave the cursor on.
        private ulong m_At;

        /// <param name="names">Everything a step can go to.</param>
        /// <param name="buttons">Every button a step can press.</param>
        internal TutorialRecorder(IReadOnlyList<string> names, IReadOnlyList<string> buttons)
        {
            m_NamesByHash = ByHash(names);
            m_Buttons     = ByHash(buttons);
            m_Names       = new ulong[m_NamesByHash.Count];
            m_Reachable   = new HashSet<ulong>();
            m_Steps       = new List<RecordedStep>();
            m_Before      = 0;
            m_At          = 0;

            m_NamesByHash.Keys.CopyTo(m_Names, 0);
        }

        internal IReadOnlyList<RecordedStep> Steps => m_Steps;

        /// <summary>The cursor of <paramref name="menu" /> is about to move, or the row it is on to take the direction.</summary>
        internal void OnMoving(ICursorMenu menu)
        {
            m_Reachable.Clear();

            m_Before = 0;

            if (menu == null)
            {
                return;
            }

            for (int i = 0; i < m_Names.Length; i++)
            {
                if (!menu.TryFindStep(m_Names[i], out NavigationMoveEvent.Direction direction))
                {
                    continue;
                }

                m_Reachable.Add(m_Names[i]);

                if (direction == NavigationMoveEvent.Direction.None)
                {
                    m_Before = m_Names[i];
                }
            }
        }

        // A page turned leaves the cursor on a row of another name, but one no press led to before, so it is a press.
        internal void OnMoved(NavigationMoveEvent.Direction direction, ICursorMenu menu)
        {
            ulong after = FindUnderCursor(menu);

            if (after != 0 && after != m_Before && m_Reachable.Contains(after))
            {
                GoTo(after);
            }
            else
            {
                Press(Fnv1a64.Hash(TutorialButtons.NameOf(direction)));
            }
        }

        /// <summary>A button was pressed, by its name's hash: Confirm chooses what the cursor is on.</summary>
        internal void OnPressed(ulong button, ICursorMenu menu)
        {
            if (button == CoreActions.Confirm)
            {
                ulong chosen = FindUnderCursor(menu);

                if (chosen != 0 && chosen != m_At)
                {
                    GoTo(chosen);
                }
            }

            Press(button);
        }

        private ulong FindUnderCursor(ICursorMenu menu)
        {
            for (int i = 0; menu != null && i < m_Names.Length; i++)
            {
                if (menu.TryFindStep(m_Names[i], out NavigationMoveEvent.Direction direction) && direction == NavigationMoveEvent.Direction.None)
                {
                    return m_Names[i];
                }
            }

            return 0;
        }

        // Only where the cursor stops is worth a step, not what it passed.
        private void GoTo(ulong name)
        {
            if (m_Steps.Count > 0 && m_Steps[m_Steps.Count - 1].Kind == TutorialStepKind.GoTo)
            {
                m_Steps.RemoveAt(m_Steps.Count - 1);
            }

            m_At = name;

            m_Steps.Add(new RecordedStep(TutorialStepKind.GoTo, m_NamesByHash[name], 0));
        }

        private void Press(ulong button)
        {
            // Pressed in the menus but not one the tab offers, such as a game's debug button.
            if (!m_Buttons.TryGetValue(button, out string name))
            {
                return;
            }

            int          times = 1;
            RecordedStep last  = m_Steps.Count > 0 ? m_Steps[m_Steps.Count - 1] : null;

            if (last != null && last.Kind == TutorialStepKind.Press && last.Name == name)
            {
                times += last.Times;

                m_Steps.RemoveAt(m_Steps.Count - 1);
            }

            m_Steps.Add(new RecordedStep(TutorialStepKind.Press, name, times));
        }

        private static Dictionary<ulong, string> ByHash(IReadOnlyList<string> names)
        {
            Dictionary<ulong, string> byHash = new Dictionary<ulong, string>();

            for (int i = 0; i < names.Count; i++)
            {
                byHash[Fnv1a64.Hash(names[i])] = names[i];
            }

            return byHash;
        }
    }
}
