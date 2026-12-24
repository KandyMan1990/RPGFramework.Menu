using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>Below a tutorial's steps: Play and Record in the running game, with what stops them or what they wait for.</summary>
    internal sealed class TutorialPlayPanel : VisualElement
    {
        private const long REFRESH_MILLISECONDS = 250;

        private const string PLAY    = "Play it in the running game as it is here, exported or not, starting the game where it is not running. While its words show they can be dragged to where they belong";
        private const string RECORD  = "Take its steps so far without their pauses, then hand you the menus: what you press, by keys or a pad, is added to its steps until you back out of the last menu";
        private const string WAITING = "Waiting for a menu in the running game: go to the title, or open the party menu.";

        private readonly TutorialDatabaseAsset m_Database;
        private readonly string                m_Tutorial;
        private readonly HelpBox               m_Note;

        private string m_Problems;

        internal TutorialPlayPanel(TutorialDatabaseAsset database, string tutorial)
        {
            VisualElement buttons = new VisualElement();

            m_Database = database;
            m_Tutorial = tutorial;
            m_Note     = new HelpBox();
            m_Problems = string.Empty;

            buttons.style.flexDirection = FlexDirection.Row;
            buttons.style.marginTop     = 6;

            buttons.Add(new Button(Play) { text   = "Play", tooltip   = PLAY });
            buttons.Add(new Button(Record) { text = "Record", tooltip = RECORD });

            Add(buttons);
            Add(m_Note);

            Refresh();

            schedule.Execute(Refresh).Every(REFRESH_MILLISECONDS);
        }

        private void Play()
        {
            Ask(TutorialPlayback.WHOLE);
        }

        private void Record()
        {
            Ask(m_Database.Tutorials[Index()].Steps.Count);
        }

        private void Ask(int stopAt)
        {
            m_Problems = string.Join("\n", TutorialPlayback.Ask(m_Database, Index(), stopAt));

            Refresh();
        }

        private void Refresh()
        {
            bool waits = TutorialPlayback.IsWaiting && EditorApplication.isPlaying;

            m_Note.text          = waits ? WAITING : m_Problems;
            m_Note.messageType   = waits ? HelpBoxMessageType.Info : HelpBoxMessageType.Error;
            m_Note.style.display = string.IsNullOrEmpty(m_Note.text) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private int Index()
        {
            int index = 0;

            while (m_Database.Tutorials[index].Name != m_Tutorial)
            {
                index++;
            }

            return index;
        }
    }
}
