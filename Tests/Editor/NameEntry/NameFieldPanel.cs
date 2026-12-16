using System.Collections;
using RPGFramework.Menu.SubMenus.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>
    /// Name entry's text field open on Ann from an entry, in an editor window's panel, its end doing to the name what the
    /// menu does: focus and UI Toolkit's events need a panel.
    /// </summary>
    internal sealed class NameFieldPanel
    {
        private const int MOST_FRAMES = 300;

        internal TypedName     Name  { get; }
        internal VisualElement Entry { get; }
        internal VisualElement Other { get; }

        private readonly EditorWindow  m_Window;
        private readonly VisualElement m_Panel;
        private readonly TextField     m_Text;
        private readonly NameField     m_Field;

        internal NameFieldPanel()
        {
            Name     = TypedNames.From("Ann");
            Entry    = new Label("Type") { focusable = true };
            Other    = new Label("Space") { focusable = true };
            m_Window = EditorWindow.GetWindow<PanelWindow>();
            m_Panel  = new VisualElement();
            m_Text   = new TextField();
            m_Field  = new NameField(m_Panel, m_Text);

            m_Panel.Add(m_Text);

            m_Window.rootVisualElement.Add(Entry);
            m_Window.rootVisualElement.Add(Other);
            m_Window.rootVisualElement.Add(m_Panel);

            m_Field.Typed += Name.Replace;
        }

        internal VisualElement Focused => m_Window.rootVisualElement.focusController.focusedElement as VisualElement;

        internal bool IsOpen => m_Panel.style.display.value == DisplayStyle.Flex;

        /// <summary>
        /// Opens the field and puts <paramref name="typed" /> in it, once the entry is laid out, as an element takes focus
        /// only once its style is known.
        /// </summary>
        internal IEnumerator Type(string typed)
        {
            for (int i = 0; i < MOST_FRAMES && Entry.layout.height <= 0f; i++)
            {
                m_Window.Repaint();

                yield return null;
            }

            Entry.Focus();
            m_Field.Open(Name.Text);
            m_Text.value = typed;
        }

        internal void Press(KeyCode key)
        {
            using (KeyDownEvent evt = KeyDownEvent.GetPooled('\0', key, EventModifiers.None))
            {
                m_Text.Q<TextElement>().SendEvent(evt);
            }
        }

        internal void Close()
        {
            m_Window.Close();
        }

        internal sealed class PanelWindow : EditorWindow
        {
        }
    }
}
