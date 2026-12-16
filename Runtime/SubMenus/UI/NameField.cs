using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// Name entry's text field, in a panel shown while a name is typed by a keyboard, an IME or an on-screen keyboard. Enter,
    /// a pad's Submit and whatever takes the cursor out of the field, as closing an on-screen keyboard does, end it with
    /// what was typed; Escape and a pad's Cancel end it with nothing.
    /// </summary>
    internal sealed class NameField
    {
        private const int NEVER = -2;

        /// <summary>Raised with what was typed, the field closed.</summary>
        internal event Action<string> Typed;

        /// <summary>Raised as the player leaves what they typed, the field closed.</summary>
        internal event Action PutBack;

        /// <summary>Whether there is a keyboard to type with, of the player's or on the screen.</summary>
        internal static bool CanType => Keyboard.current != null || TouchScreenKeyboard.isSupported;

        private readonly VisualElement m_Panel;
        private readonly TextField     m_Field;

        private bool m_Open;

        // The element the field was opened from, which the cursor goes back to.
        private VisualElement m_From;

        // The keyboard whose IME is heard while the field is open, whether it is composing, and the frame it last did.
        private Keyboard m_Keyboard;
        private bool     m_Composing;
        private int      m_ComposedFrame;

        internal NameField(VisualElement panel, TextField field)
        {
            m_Panel         = panel;
            m_Field         = field;
            m_Open          = false;
            m_From          = null;
            m_Keyboard      = null;
            m_Composing     = false;
            m_ComposedFrame = NEVER;

            m_Panel.style.display = DisplayStyle.None;

            m_Field.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            m_Field.RegisterCallback<FocusOutEvent>(OnFocusOut);
            m_Field.RegisterCallback<DetachFromPanelEvent>(OnDetached);

            // The text a key is typed in keeps that key's navigation to itself, so only a pad's reaches the field.
            m_Field.RegisterCallback<NavigationSubmitEvent>(OnPadSubmit);
            m_Field.RegisterCallback<NavigationCancelEvent>(OnPadCancel);
        }

        /// <summary>Shows the field holding <paramref name="name" />, the cursor in it.</summary>
        internal void Open(string name)
        {
            m_From          = m_Panel.focusController.focusedElement as VisualElement;
            m_Open          = true;
            m_Composing     = false;
            m_ComposedFrame = NEVER;
            m_Keyboard      = Keyboard.current;

            if (m_Keyboard != null)
            {
                m_Keyboard.onIMECompositionChange += OnComposition;
            }

            m_Field.SetValueWithoutNotify(name);
            m_Panel.style.display = DisplayStyle.Flex;
            m_Field.Focus();
        }

        // A press has an event for its key and one for its character, and either would have the text give the cursor up.
        private void OnKeyDown(KeyDownEvent evt)
        {
            bool enter  = evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter;
            bool escape = evt.keyCode == KeyCode.Escape;

            if (!enter && !escape && evt.character != '\n' && evt.character != '\r')
            {
                return;
            }

            evt.StopPropagation();

            if (IsTheIMEs())
            {
                return;
            }

            if (enter)
            {
                EndWithWhatWasTyped();
            }
            else if (escape)
            {
                EndWithNothing();
            }
        }

        // The press ending a composition can come just after the IME says it ended.
        private bool IsTheIMEs()
        {
            return m_Composing || Time.frameCount - m_ComposedFrame <= 1;
        }

        private void OnComposition(IMECompositionString composition)
        {
            m_Composing     = composition.Count > 0;
            m_ComposedFrame = Time.frameCount;
        }

        private void OnPadSubmit(NavigationSubmitEvent evt)
        {
            evt.StopPropagation();
            EndWithWhatWasTyped();
        }

        private void OnPadCancel(NavigationCancelEvent evt)
        {
            evt.StopPropagation();
            EndWithNothing();
        }

        private void OnFocusOut(FocusOutEvent evt)
        {
            VisualElement next = evt.relatedTarget as VisualElement;

            if (next != null && (next == m_Field || m_Field.Contains(next)))
            {
                return;
            }

            // What took the cursor keeps it.
            if (next != null)
            {
                m_From = null;
            }

            EndWithWhatWasTyped();
        }

        private void OnDetached(DetachFromPanelEvent evt)
        {
            m_Open = false;
            StopHearingTheIME();
        }

        private void EndWithWhatWasTyped()
        {
            if (!m_Open)
            {
                return;
            }

            Close();
            Typed?.Invoke(m_Field.value);
        }

        private void EndWithNothing()
        {
            if (!m_Open)
            {
                return;
            }

            Close();
            PutBack?.Invoke();
        }

        private void Close()
        {
            m_Open = false;
            StopHearingTheIME();

            m_From?.Focus();
            m_Panel.style.display = DisplayStyle.None;
        }

        private void StopHearingTheIME()
        {
            if (m_Keyboard != null)
            {
                m_Keyboard.onIMECompositionChange -= OnComposition;
                m_Keyboard = null;
            }
        }
    }
}
