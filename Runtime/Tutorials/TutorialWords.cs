using System;
using System.Threading;
using System.Threading.Tasks;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.Flows;
using RPGFramework.Core.Input;
using RPGFramework.Core.Store;
using RPGFramework.DI;
using RPGFramework.Localisation;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>Core's message window, at the player's own message speed.</summary>
    internal sealed class TutorialWords : ITutorialWords
    {
        // The frame a position is measured in, the size the layouts are drawn for, as Core's Root is for the field.
        private const float FRAME_WIDTH  = 1920f;
        private const float FRAME_HEIGHT = 1080f;

        private readonly IDIResolver          m_Resolver;
        private readonly ILocalisationService m_Localisation;
        private readonly ISettingsStore       m_Settings;
        private readonly DialogueInputContext m_Presses;
        private readonly IInputContext        m_PressesContext;
        private readonly IDialogueFlow        m_Flow;

#if UNITY_EDITOR
        private event Action<Vector2Int> m_Dropped;
#endif

        public TutorialWords(IDIResolver resolver, ILocalisationService localisation, ISettingsStore settings)
        {
            m_Resolver       = resolver;
            m_Localisation   = localisation;
            m_Settings       = settings;
            m_Presses        = new DialogueInputContext();
            m_PressesContext = m_Presses;
            m_Flow           = new TextDialogueFlow();
        }

#if UNITY_EDITOR
        event Action<Vector2Int> ITutorialWords.Dropped
        {
            add => m_Dropped += value;
            remove => m_Dropped -= value;
        }
#endif

        void ITutorialWords.Press()
        {
            m_PressesContext.Handle(CoreActions.Confirm);
        }

        // The sheets are held only while the words show, as the next press may open a menu that loads one of them.
        async Task ITutorialWords.ShowAsync(TutorialStep words, string[] sheetNames, VisualElement container, CancellationToken close)
        {
            string[] sheets = FindNotLoaded(sheetNames);

            await m_Localisation.LoadNewLocalisationDataAsync(sheets);

            if (!close.IsCancellationRequested)
            {
                await RunWindowAsync(words, container, close);
            }

            m_Localisation.UnloadLocalisationData(sheets);
        }

        private async Task RunWindowAsync(TutorialStep words, VisualElement container, CancellationToken close)
        {
            string          text   = m_Localisation.Get(words.Name);
            IDialogueWindow window = m_Resolver.Resolve<IDialogueWindow>();
            VisualElement   frame  = AddFrame(container);

            // A window resized while they show moves the menu's own frame.
            EventCallback<GeometryChangedEvent> onResized = _ => PutInMiddle(frame, container);

            container.RegisterCallback(onResized);

            window.Init(frame);

#if UNITY_EDITOR
            // The window is what was just put last in it.
            TutorialWordsDrag drag = new TutorialWordsDrag(frame[frame.childCount - 1], position => m_Dropped?.Invoke(position));

            if (m_Dropped != null)
            {
                frame.AddManipulator(drag);
            }
#endif

            window.SetStyle(words.Style);
            window.SetMessageSpeed(m_Settings.FieldMessageSpeed);
            window.FitToText(words.Position, text, ReadOnlySpan<string>.Empty);

            m_Presses.Open(window, m_Flow.Kind);

            await window.AnimateWindowOpenAsync();
            await m_Flow.RunAsync(window, new[] { text }, m_Presses, close);

            m_Presses.Close(window);

            await window.AnimateWindowClosedAsync();

#if UNITY_EDITOR
            frame.RemoveManipulator(drag);
#endif

            window.Destroy();

            container.UnregisterCallback(onResized);
            frame.RemoveFromHierarchy();
        }

        private static VisualElement AddFrame(VisualElement container)
        {
            VisualElement frame = new VisualElement { name = "TutorialWords", pickingMode = PickingMode.Ignore };

            frame.style.position = Position.Absolute;
            frame.style.width    = FRAME_WIDTH;
            frame.style.height   = FRAME_HEIGHT;

            PutInMiddle(frame, container);
            container.Add(frame);

            return frame;
        }

        // Of what the container's padding leaves, where the menus are; an absolute element is not moved by it.
        private static void PutInMiddle(VisualElement frame, VisualElement container)
        {
            Rect inside = container.contentRect;

            frame.style.left = inside.center.x - FRAME_WIDTH  / 2f;
            frame.style.top  = inside.center.y - FRAME_HEIGHT / 2f;
        }

        private string[] FindNotLoaded(string[] sheetNames)
        {
            int count = 0;

            for (int i = 0; i < sheetNames.Length; i++)
            {
                if (!m_Localisation.IsLoaded(sheetNames[i]))
                {
                    count++;
                }
            }

            string[] sheets = new string[count];
            int      next   = 0;

            for (int i = 0; i < sheetNames.Length; i++)
            {
                if (!m_Localisation.IsLoaded(sheetNames[i]))
                {
                    sheets[next++] = sheetNames[i];
                }
            }

            return sheets;
        }
    }
}
