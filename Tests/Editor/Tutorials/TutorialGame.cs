using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Core;
using RPGFramework.Core.Input;
using RPGFramework.Core.SharedTypes;
using RPGFramework.DI;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tests.Shops;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using RPGFramework.Menu.Tutorials;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>
    /// The menu module in an editor window's panel, over menus that write what happens to them to one log, and one tutorial: it
    /// opens the Item menu on <see cref="ARGUMENT" />, with <see cref="PACE" /> before each press. Every wait and every change is
    /// over at once, so a tutorial plays until its words wait for the player. Confirm in the Item menu opens the Equip menu,
    /// and Cancel in either closes it.
    /// </summary>
    internal sealed class TutorialGame
    {
        internal const ulong  ARGUMENT = 42;
        internal const float  PACE     = 0.5f;
        internal const string SHEET    = "Lessons";

        private const ulong TUTORIAL    = 77;
        private const int   MOST_FRAMES = 300;

        private readonly List<string>       m_Log;
        private readonly EditorWindow       m_Window;
        private readonly GameObject         m_InputObject;
        private readonly InputActionAsset   m_Actions;
        private readonly IInputRouter       m_InputRouter;
        private readonly IMenuArgsStore     m_Args;
        private readonly IChosenMemberStore m_ChosenMember;
        private readonly FakeCoreModule     m_Core;
        private readonly FakeTransitions    m_Transitions;
        private readonly FakeTutorialWords  m_Words;
        private readonly FakeMenu           m_Party;
        private readonly FakeMenu           m_Item;
        private readonly FakeMenu           m_Equip;
        private readonly MenuModule         m_MenuModule;
        private readonly IMenuModule        m_Menus;
        private readonly IModule            m_Module;

        internal TutorialGame(params TutorialStep[] steps) : this(0, null, steps)
        {
        }

        /// <summary>As the first, its tutorial belonging to a codex entry.</summary>
        internal TutorialGame(ulong codexEntry, TutorialStep[] steps) : this(codexEntry, null, steps)
        {
        }

        /// <summary>As the first, played for its author.</summary>
        internal TutorialGame(ITutorialRehearsal rehearsal, params TutorialStep[] steps) : this(0, rehearsal, steps)
        {
        }

        private TutorialGame(ulong codexEntry, ITutorialRehearsal rehearsal, TutorialStep[] steps)
        {
            m_Log          = new List<string>();
            m_Window       = EditorWindow.GetWindow<ShopPanel.PanelWindow>();
            m_InputObject  = EditorUtility.CreateGameObjectWithHideFlags("Input", HideFlags.HideAndDontSave, typeof(InputAdapter));
            m_Actions      = ScriptableObject.CreateInstance<InputActionAsset>();
            m_InputRouter  = new FakeInputRouter();
            m_Args         = new MenuArgsStore();
            m_ChosenMember = new ChosenMemberStore();
            m_Core         = new FakeCoreModule();
            m_Transitions  = new FakeTransitions();
            m_Words        = new FakeTutorialWords(m_Log);
            m_Party        = new FakeMenu("Party", m_InputRouter, m_Log);
            m_Item         = new FakeMenu("Item", m_InputRouter, m_Log);
            m_Equip        = new FakeMenu("Equip", m_InputRouter, m_Log);

            DIContainer       container = new DIContainer();
            IDIContainer      bindings  = container;
            FakeModuleScene   scene     = new FakeModuleScene(GiveInput(), m_Window.rootVisualElement);

            m_MenuModule = new MenuModule(m_Core, container, m_Transitions, m_Transitions, m_Args, new FakeMenuDatabase(), scene, new FakePortraits());
            m_Menus      = m_MenuModule;
            m_Module     = m_MenuModule;

            bindings.BindSingletonFromInstance(m_InputRouter);
            bindings.BindSingletonFromInstance<IMenuUIProvider>(new GameMenuUIProvider());
            bindings.BindSingletonFromInstance<FakeMenuDatabase.IFakePartyMenu>(m_Party);
            bindings.BindSingletonFromInstance<FakeMenuDatabase.IFakeItemMenu>(m_Item);
            bindings.BindSingletonFromInstance<FakeMenuDatabase.IFakeEquipMenu>(m_Equip);
            bindings.BindSingletonFromInstance(MakeTutorialMenu(codexEntry, rehearsal, steps));

            m_Item.Confirmed  = () => m_Menus.PushMenu(MenuIds.Equip).FireAndForget();
            m_Item.Cancelled  = () => m_Menus.PopMenu().FireAndForget();
            m_Equip.Cancelled = () => m_Menus.PopMenu().FireAndForget();
        }

        /// <summary>What happened, in order: what a menu did, each press it got, each wait, the words, the playthrough.</summary>
        internal List<string> Log => m_Log;

        internal FakeMenu Party => m_Party;

        internal FakeMenu Item => m_Item;

        internal FakeMenu Equip => m_Equip;

        internal FakeTransitions Transitions => m_Transitions;

        internal IMenuModule Menus => m_Menus;

        /// <summary>What the menus are open on now.</summary>
        internal MenuArgs Args => m_Args.Args;

        internal IChosenMemberStore ChosenMember => m_ChosenMember;

        /// <summary>The sheets the words last shown needed.</summary>
        internal ulong[] Sheets => m_Words.Sheets;

        /// <summary>The author lets go of the words showing with their window there.</summary>
        internal void DropWords(Vector2Int position)
        {
            m_Words.Drop(position);
        }

        /// <summary>What the menus reported as they left; 0 while they are open.</summary>
        internal byte Outcome => m_Core.Outcome;

        /// <summary>Opens the menus on the tutorial, as a field's script does.</summary>
        internal void Play()
        {
            Enter(new MenuArgs(MenuIds.Tutorial, TUTORIAL));
        }

        /// <summary>Opens the party menu, no tutorial playing.</summary>
        internal void OpenThePartyMenu()
        {
            Enter(new MenuArgs(MenuIds.Party));
        }

        /// <summary>Opens the party menu, which starts the tutorial with a member chosen; the log starts from there.</summary>
        internal void PlayFromThePartyMenu(int member)
        {
            OpenThePartyMenu();

            m_Log.Clear();
            m_ChosenMember.Set(member);
            m_Args.Set(new MenuArgs(MenuIds.Tutorial, TUTORIAL));

            Finish(m_Menus.PushMenu(MenuIds.Tutorial));
        }

        /// <summary>The module exits, as when something else clears it away.</summary>
        internal Task LeaveTheMenus() => m_Module.OnExitAsync();

        /// <summary>
        /// Waits for something ending a tutorial early brings about: what its words' end sets off comes on a later frame.
        /// </summary>
        internal static IEnumerator WaitUntil(Func<bool> done)
        {
            for (int i = 0; i < MOST_FRAMES && !done(); i++)
            {
                yield return null;
            }

            Assert.IsTrue(done(), "What the test waits for never came");
        }

        /// <summary>The player's own press, as the adapter routes it.</summary>
        internal void Press(ulong action)
        {
            m_InputRouter.Route(action);
        }

        /// <summary>The player's Confirm, by the name UI Toolkit reads it by.</summary>
        internal void PressConfirm()
        {
            Press(MenuActions.Submit);
        }

        internal void PressCancel()
        {
            Press(CoreActions.Cancel);
        }

        internal void Destroy()
        {
            m_Window.Close();

            Object.DestroyImmediate(m_InputObject);
            Object.DestroyImmediate(m_Actions);
        }

        private void Enter(MenuArgs args)
        {
            m_Args.Set(args);

            Finish(m_Module.OnEnterAsync(0));

            m_Module.OnRevealed();
        }

        private static void Finish(Task task)
        {
            Assert.IsTrue(task.IsCompleted, "Something the menus waited for is not over");
            Assert.IsNull(task.Exception);
        }

        // The menus' map, with no action in it, as every press here is routed by a test.
        private InputAdapter GiveInput()
        {
            const string UI = "UI";

            InputAdapter     adapter    = m_InputObject.GetComponent<InputAdapter>();
            SerializedObject serialized = new SerializedObject(adapter);

            m_Actions.AddActionMap(UI);

            serialized.FindProperty("m_Actions").objectReferenceValue = m_Actions;
            serialized.FindProperty("m_Map").stringValue              = UI;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return adapter;
        }

        private ITutorialMenu MakeTutorialMenu(ulong codexEntry, ITutorialRehearsal rehearsal, TutorialStep[] steps)
        {
            TutorialDefinition tutorial = new TutorialDefinition(TUTORIAL, MenuIds.Item, ARGUMENT, codexEntry, new byte[3], new[] { Fnv1a64.Hash(SHEET) }, steps);

            tutorial.Rehearsal = rehearsal;

            return new TutorialMenu(m_Menus,
                                    m_InputRouter,
                                    m_Args,
                                    m_ChosenMember,
                                    new FakePlaythrough(m_Log),
                                    new FakeTutorials(tutorial, PACE),
                                    new FakeCodex(m_Log),
                                    null,
                                    new FakeTutorialClock(m_Log),
                                    m_Words,
                                    null,
                                    new FakeSystemSounds());
        }
    }
}
