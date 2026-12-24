using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.SubMenus;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;
#endif

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// Plays the tutorial the menus' argument names: puts the player's playthrough aside for the save the tutorial plays on,
    /// opens its menu and takes its steps there, each press sent as the player's would be, then puts everything back and makes
    /// its codex entry known. The player's own presses only read on or, with Cancel, end it.
    /// </summary>
    internal sealed class TutorialMenu : ITutorialMenu, IInputContext
    {
        private readonly IMenuModule              m_MenuModule;
        private readonly IInputRouter             m_InputRouter;
        private readonly IMenuArgsStore           m_MenuArgs;
        private readonly IChosenMemberStore       m_ChosenMember;
        private readonly IPlaythroughAsideService m_Playthrough;
        private readonly ITutorialDatabaseLoader  m_Loader;
        private readonly ICodexDatabaseLoader     m_CodexLoader;
        private readonly ICodexStateStore         m_CodexStates;
        private readonly ITutorialClock           m_Clock;
        private readonly ITutorialWords           m_Words;
        private readonly ISfxPlayer               m_SfxPlayer;
        private readonly ISystemSoundConfig       m_SystemSounds;
        private readonly CancellationTokenSource  m_Close;

        private ITutorialStage     m_Stage;
        private VisualElement      m_Container;
        private TutorialDefinition m_Tutorial;
        private float              m_SecondsBetweenPresses;

        // What whatever opened it left for the menus, put back as it closes.
        private MenuArgs m_ArgsBefore;
        private int      m_MemberBefore;

        // Done while the menus are on screen and still, a new one as each change begins.
        private TaskCompletionSource<bool> m_Settled;

        // Done once no step is left to take; null until the first menu has opened.
        private TaskCompletionSource<bool> m_Played;

        // Whether a press now on its way through the router is its own.
        private bool m_Pressing;

#if UNITY_EDITOR
        private int  m_Step;
        private bool m_PressesLeft;

        // The author's to go on from the step it was asked to stop at; null but while it is stopped there.
        private TaskCompletionSource<bool> m_Held;

        // Whether the author has the menus, what they press recorded.
        private bool m_HandedOver;
#endif

        public TutorialMenu(IMenuModule              menuModule,
                            IInputRouter             inputRouter,
                            IMenuArgsStore           menuArgs,
                            IChosenMemberStore       chosenMember,
                            IPlaythroughAsideService playthrough,
                            ITutorialDatabaseLoader  loader,
                            ICodexDatabaseLoader     codexLoader,
                            ICodexStateStore         codexStates,
                            ITutorialClock           clock,
                            ITutorialWords           words,
                            ISfxPlayer               sfxPlayer,
                            ISystemSoundConfig       systemSounds)
        {
            m_MenuModule            = menuModule;
            m_InputRouter           = inputRouter;
            m_MenuArgs              = menuArgs;
            m_ChosenMember          = chosenMember;
            m_Playthrough           = playthrough;
            m_Loader                = loader;
            m_CodexLoader           = codexLoader;
            m_CodexStates           = codexStates;
            m_Clock                 = clock;
            m_Words                 = words;
            m_SfxPlayer             = sfxPlayer;
            m_SystemSounds          = systemSounds;
            m_Close                 = new CancellationTokenSource();
            m_Stage                 = null;
            m_Container             = null;
            m_Tutorial              = null;
            m_SecondsBetweenPresses = 0f;
            m_ArgsBefore            = default;
            m_MemberBefore          = -1;
            m_Settled               = new TaskCompletionSource<bool>();
            m_Played                = null;
            m_Pressing              = false;
#if UNITY_EDITOR
            m_Step        = 0;
            m_PressesLeft = true;
            m_Held        = null;
            m_HandedOver  = false;
#endif
        }

        bool IMenu.HidePreviousUIOnSuspend => true;

        async Task IMenu.OnEnterAsync(VisualElement parent, ulong menuId, Dictionary<string, object> args)
        {
            ITutorialDatabase tutorials = await m_Loader.LoadAsync();
            ulong             tutorial  = m_MenuArgs.Args.Argument;

            bool              found     = tutorials.TryGetDefinition(tutorial, out m_Tutorial);

#if UNITY_EDITOR
            if (!found)
            {
                throw new KeyNotFoundException($"{nameof(TutorialMenu)}::{nameof(IMenu.OnEnterAsync)} No tutorial file at {TutorialFile.Location} holds a tutorial {NameOf(tutorial)}. Whatever opened it gives its name's hash as the menus' argument; export the tutorials, from the Game Data window's Tutorials tab, if it is new");
            }
#endif

            m_Container             = parent;
            m_ArgsBefore            = m_MenuArgs.Args;
            m_MemberBefore          = m_ChosenMember.Record;
            m_SecondsBetweenPresses = tutorials.SecondsBetweenPresses;

#if UNITY_EDITOR
            if (m_Tutorial.Rehearsal != null)
            {
                m_Words.Dropped += OnWordsDropped;
            }
#endif

            m_Playthrough.PutAside(m_Tutorial.Save);
            m_MenuArgs.Set(new MenuArgs(m_Tutorial.Menu, m_Tutorial.Argument));
            m_ChosenMember.Set(-1);

            await m_MenuModule.PushMenu(m_Tutorial.Menu);
        }

        // The menus it opened have closed by now, whatever they wrote as they did going with the save they wrote it to.
        async Task IMenu.OnExitAsync()
        {
            Stop();

            if (m_Played != null)
            {
                await m_Played.Task;
            }

            m_InputRouter.Pop(this);

#if UNITY_EDITOR
            m_Words.Dropped -= OnWordsDropped;

            TakeBack();
#endif

            m_Playthrough.PutBack();
            m_MenuArgs.Set(m_ArgsBefore);
            m_ChosenMember.Set(m_MemberBefore);

            await MakeCodexEntryKnownAsync();
        }

        // In the player's own playthrough, so only once that is back.
        private async Task MakeCodexEntryKnownAsync()
        {
            if (m_Tutorial.CodexEntry == 0)
            {
                return;
            }

            using ICodexDatabase codex = await m_CodexLoader.LoadAsync();

            for (int i = 0; i < codex.Entries.Count; i++)
            {
                CodexEntryDefinition entry = codex.Entries[i];

                if (entry.Entry == m_Tutorial.CodexEntry)
                {
                    m_CodexStates.Raise(entry, entry.ListedFrom);
                }
            }
        }

        Task IMenu.OnSuspendAsync(bool hideUI) => Task.CompletedTask;

        Task IMenu.OnResumeAsync() => Task.CompletedTask;

        void IMenu.SetInputEnabled(bool enabled)
        {
        }

        void ITutorialMenu.OnChanging()
        {
            if (m_Settled.Task.IsCompleted)
            {
                m_Settled = new TaskCompletionSource<bool>();
            }
        }

        void ITutorialMenu.OnSettled(ITutorialStage stage)
        {
            // Back over whatever menu has opened, so the player's presses reach it first.
            m_InputRouter.Pop(this);
            m_InputRouter.Push(this);

            m_Stage = stage;

            m_Settled.TrySetResult(true);

#if UNITY_EDITOR
            if (m_HandedOver)
            {
                stage.Top.SetInputEnabled(true);
            }
#endif

            if (m_Played == null)
            {
                m_Played = new TaskCompletionSource<bool>();

                PlayAsync().FireAndForget();
            }
        }

#if UNITY_EDITOR
        void ITutorialMenu.OnMenusGone()
        {
            if (m_Tutorial.Rehearsal != null && m_Tutorial.Rehearsal.StopAt >= m_Tutorial.Steps.Length && !m_HandedOver)
            {
                Debug.LogWarning($"{Describe()} closed every menu before they could be handed over, so nothing was recorded. Delete the Cancels at its end to record from there, and press them again to close it");
                return;
            }

            if (m_PressesLeft)
            {
                Debug.LogError($"{Describe()} ended before its last press: the menu it opened has closed, or one was left for a battle, which a tutorial cannot start. Its last press is the Cancel that closes the menu it opened");
            }
        }
#endif

        // Not once it is over, as nothing it opened may be there by then.
        private bool IsSettled => m_Settled.Task.IsCompletedSuccessfully;

        bool IInputContext.TakesMovement => true;

        bool IInputContext.Handle(ulong action)
        {
            if (m_Pressing)
            {
                return false;
            }

#if UNITY_EDITOR
            if (m_HandedOver)
            {
                m_Tutorial.Rehearsal.OnPressed(action == MenuActions.Submit ? CoreActions.Confirm : action, m_Stage.Top as ICursorMenu);

                return false;
            }
#endif

            if (action == CoreActions.Cancel)
            {
                if (m_SystemSounds.Cancel != 0)
                {
                    m_SfxPlayer.PlayAsync(m_SystemSounds.Cancel).FireAndForget();
                }

                Close();
            }
            else if (action == MenuActions.Submit)
            {
                m_Words.Press();

#if UNITY_EDITOR
                m_Held?.TrySetResult(true);
#endif
            }

            return true;
        }

        private async Task PlayAsync()
        {
            TutorialStep[] steps = m_Tutorial.Steps;

            try
            {
                for (int i = 0; i < steps.Length; i++)
                {
#if UNITY_EDITOR
                    m_Step = i;
#endif
                    await PlayStepAsync(steps[i], i == steps.Length - 1);

#if UNITY_EDITOR
                    await StopIfAskedAsync(steps[i]);
#endif
                }

#if UNITY_EDITOR
                if (m_Tutorial.Rehearsal != null && m_Tutorial.Rehearsal.StopAt >= steps.Length)
                {
                    await WaitUntilSettledAsync();

                    HandOver();

                    return;
                }
#endif

                // As long as any other press is given to do what it does.
                await WaitForPaceAsync();

#if UNITY_EDITOR
                Debug.LogError($"{Describe()} has no steps left and the menu it opened is still open, so it was closed. Its last steps are the Cancels that back out of every menu");
#endif

                Close();
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                m_Played.TrySetResult(true);
            }
        }

        private async Task PlayStepAsync(TutorialStep step, bool isLast)
        {
            switch (step.Kind)
            {
                case TutorialStepKind.Words:
#if UNITY_EDITOR
                    if (IsHurrying)
                    {
                        break;
                    }
#endif
                    await WaitForPaceAsync();
                    await m_Words.ShowAsync(step, m_Tutorial.SheetNames, m_Container, m_Close.Token);
                    break;

                case TutorialStepKind.GoTo:
                    await GoToAsync(step.Name);
                    break;

                case TutorialStepKind.Press:
                    for (int i = 0; i < step.Times; i++)
                    {
                        await WaitForPaceAsync();

#if UNITY_EDITOR
                        m_PressesLeft = !isLast || i < step.Times - 1;
#endif
                        Press(step.Name);
                    }

                    break;

                case TutorialStepKind.Wait:
                    await WaitUntilSettledAsync();
                    await m_Clock.WaitAsync(PauseOf(step.Seconds), m_Close.Token);
                    break;
            }
        }

        // The way is looked for again before each press, as a menu may move the cursor itself.
        private async Task GoToAsync(ulong name)
        {
            while (true)
            {
                await WaitUntilSettledAsync();

                if (!TryFindStep(name, out NavigationMoveEvent.Direction direction))
                {
#if UNITY_EDITOR
                    Debug.LogError($"{Describe()} goes to something no press leads to from where the cursor is, so it went on without it. Something in a list is reached only once the cursor is in the list, by a press of Confirm");
#endif
                    return;
                }

                if (direction == NavigationMoveEvent.Direction.None)
                {
                    return;
                }

                await WaitForPaceAsync();

                Move(direction);
            }
        }

        private bool TryFindStep(ulong name, out NavigationMoveEvent.Direction direction)
        {
            ICursorMenu menu = m_Stage.Top as ICursorMenu;

            direction = NavigationMoveEvent.Direction.None;

            return menu != null && menu.TryFindStep(name, out direction);
        }

        private async Task WaitForPaceAsync()
        {
            do
            {
                await WaitUntilSettledAsync();
                await m_Clock.WaitAsync(PauseOf(m_SecondsBetweenPresses), m_Close.Token);
            }
            while (!IsSettled);
        }

        private float PauseOf(float seconds)
        {
#if UNITY_EDITOR
            if (IsHurrying)
            {
                return 0f;
            }
#endif

            return seconds;
        }

        // Cancelled once the tutorial is ending, though the menus are settled.
        private Task WaitUntilSettledAsync()
        {
            return m_Close.IsCancellationRequested ? Task.FromCanceled(m_Close.Token) : m_Settled.Task;
        }

        // As the player's presses come: an action to the menus through the router, then for Confirm UI Toolkit's own event to
        // what the cursor is on, unless the action already began a change.
        private void Press(ulong button)
        {
            NavigationMoveEvent.Direction direction = TutorialButtons.ToDirection(button);

            if (direction != NavigationMoveEvent.Direction.None)
            {
                Move(direction);
                return;
            }

            bool  confirms = button == CoreActions.Confirm;
            IMenu top      = BeginPress();

            m_InputRouter.Route(confirms ? MenuActions.Submit : button);

            if (confirms && IsSettled)
            {
                using NavigationSubmitEvent evt = NavigationSubmitEvent.GetPooled();

                SendToCursor(evt);
            }

            EndPress(top);
        }

        private void Move(NavigationMoveEvent.Direction direction)
        {
            IMenu top = BeginPress();

            using (NavigationMoveEvent evt = NavigationMoveEvent.GetPooled(direction))
            {
                SendToCursor(evt);
            }

            EndPress(top);
        }

        private IMenu BeginPress()
        {
            IMenu top = m_Stage.Top;

            m_Pressing = true;
            top.SetInputEnabled(true);

            return top;
        }

        // A press that began a change has had its menu's input taken already, and the menu may be gone.
        private void EndPress(IMenu pressed)
        {
            m_Pressing = false;

            if (IsSettled && m_Stage.Top == pressed)
            {
                pressed.SetInputEnabled(false);
            }
        }

        private void SendToCursor(EventBase evt)
        {
            VisualElement cursor = m_Container.focusController?.focusedElement as VisualElement;

            if (cursor != null)
            {
                evt.target = cursor;
                cursor.SendEvent(evt);
            }
        }

        private void Close()
        {
            Stop();

            m_Stage.CloseTutorialAsync().FireAndForget();
        }

        private void Stop()
        {
            m_Close.Cancel();
            m_Settled.TrySetCanceled();
        }

#if UNITY_EDITOR
        private bool IsHurrying => m_Tutorial.Rehearsal != null && m_Step < m_Tutorial.Rehearsal.StopAt;

        // Words wait for the player of themselves, and once they are read there is nothing left to stop at.
        private async Task StopIfAskedAsync(TutorialStep step)
        {
            if (m_Tutorial.Rehearsal == null || m_Step != m_Tutorial.Rehearsal.StopAt || step.Kind == TutorialStepKind.Words)
            {
                return;
            }

            m_Held = new TaskCompletionSource<bool>();

            using (m_Close.Token.Register(() => m_Held.TrySetCanceled()))
            {
                await m_Held.Task;
            }

            m_Held = null;
        }

        // By keys or a pad, as what the pointer does is no button a tutorial can press.
        private void HandOver()
        {
            m_HandedOver  = true;
            m_PressesLeft = false;

            m_Container.RegisterCallback<NavigationMoveEvent>(OnAuthorMoves, TrickleDown.TrickleDown);
            m_Container.RegisterCallback<PointerEnterEvent>(Ignore, TrickleDown.TrickleDown);
            m_Container.RegisterCallback<PointerDownEvent>(Ignore, TrickleDown.TrickleDown);
            m_Container.RegisterCallback<ClickEvent>(Ignore, TrickleDown.TrickleDown);

            m_Stage.Top.SetInputEnabled(true);
        }

        private void TakeBack()
        {
            m_Container.UnregisterCallback<NavigationMoveEvent>(OnAuthorMoves, TrickleDown.TrickleDown);
            m_Container.UnregisterCallback<PointerEnterEvent>(Ignore, TrickleDown.TrickleDown);
            m_Container.UnregisterCallback<PointerDownEvent>(Ignore, TrickleDown.TrickleDown);
            m_Container.UnregisterCallback<ClickEvent>(Ignore, TrickleDown.TrickleDown);
        }

        // Before the menu takes the direction, which it has by the time the panel next runs what is scheduled.
        private void OnAuthorMoves(NavigationMoveEvent evt)
        {
            if (!IsSettled)
            {
                return;
            }

            ICursorMenu                   menu      = m_Stage.Top as ICursorMenu;
            NavigationMoveEvent.Direction direction = evt.direction;

            m_Tutorial.Rehearsal.OnMoving(menu);
            m_Container.schedule.Execute(() => m_Tutorial.Rehearsal.OnMoved(direction, menu));
        }

        private void Ignore(EventBase evt)
        {
            evt.StopImmediatePropagation();
            m_Container.focusController.IgnoreEvent(evt);
        }

        private void OnWordsDropped(Vector2Int position)
        {
            m_Tutorial.Rehearsal.OnWordsMoved(m_Step, position);
        }

        private string Describe() => $"The tutorial {NameOf(m_Tutorial.Tutorial)}, at step {m_Step + 1} of {m_Tutorial.Steps.Length},";

        private static string NameOf(ulong tutorial)
        {
            TypeCache.TypeCollection types = TypeCache.GetTypesDerivedFrom<ITutorialNames>();

            for (int i = 0; i < types.Count; i++)
            {
                IReadOnlyList<string> names = ((ITutorialNames)Activator.CreateInstance(types[i])).Names;

                for (int j = 0; j < names.Count; j++)
                {
                    if (Fnv1a64.Hash(names[j]) == tutorial)
                    {
                        return $"'{names[j]}'";
                    }
                }
            }

            return $"[{tutorial}]";
        }
#endif
    }
}
