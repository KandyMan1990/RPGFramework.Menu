#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// Authoring only. Lets the author drag a window of words to where the tutorial is to show it. Added to what the window is
    /// in, as the window's own cursor scope stops every press on it while it has no answers to choose from.
    /// </summary>
    internal sealed class TutorialWordsDrag : PointerManipulator
    {
        private readonly VisualElement      m_Window;
        private readonly Action<Vector2Int> m_Dropped;

        // From the window's place, as it was given, to where it was taken hold of: what it is drawn at can be a little off it.
        private Vector2 m_Hold;

        internal TutorialWordsDrag(VisualElement window, Action<Vector2Int> dropped)
        {
            m_Window  = window;
            m_Dropped = dropped;
            m_Hold    = Vector2.zero;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnDown, TrickleDown.TrickleDown);
            m_Window.RegisterCallback<PointerMoveEvent>(OnMove);
            m_Window.RegisterCallback<PointerUpEvent>(OnUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnDown, TrickleDown.TrickleDown);
            m_Window.UnregisterCallback<PointerMoveEvent>(OnMove);
            m_Window.UnregisterCallback<PointerUpEvent>(OnUp);
        }

        // UI Toolkit would take the cursor from the menu beneath, as it does when anything is pressed that cannot have it.
        private void OnDown(PointerDownEvent evt)
        {
            VisualElement pressed = evt.target as VisualElement;

            if (pressed != m_Window && !m_Window.Contains(pressed))
            {
                return;
            }

            Vector2 place = new Vector2(m_Window.style.left.value.value, m_Window.style.top.value.value);

            m_Hold = target.WorldToLocal(evt.position) - place;

            m_Window.CapturePointer(evt.pointerId);
            target.focusController.IgnoreEvent(evt);
            evt.StopImmediatePropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (!m_Window.HasPointerCapture(evt.pointerId))
            {
                return;
            }

            Vector2Int corner = CornerAt(evt.position);

            m_Window.style.left = corner.x;
            m_Window.style.top  = corner.y;
        }

        private void OnUp(PointerUpEvent evt)
        {
            if (!m_Window.HasPointerCapture(evt.pointerId))
            {
                return;
            }

            m_Window.ReleasePointer(evt.pointerId);
            m_Dropped(CornerAt(evt.position));
        }

        private Vector2Int CornerAt(Vector2 pointer)
        {
            Vector2 place = target.WorldToLocal(pointer) - m_Hold;

            return Vector2Int.RoundToInt(place);
        }
    }
}
#endif
