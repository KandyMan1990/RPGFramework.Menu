using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tutorials;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>
    /// A menu of one button, the cursor always on it, writing what happens to it to the game's log. The way to anything is what
    /// a test gives it, a press used up as it arrives.
    /// </summary>
    internal sealed class FakeMenu : IMenu, ICursorMenu, IInputContext, FakeMenuDatabase.IFakePartyMenu, FakeMenuDatabase.IFakeItemMenu, FakeMenuDatabase.IFakeEquipMenu
    {
        private readonly string                               m_Name;
        private readonly IInputRouter                         m_InputRouter;
        private readonly List<string>                         m_Log;
        private readonly Queue<NavigationMoveEvent.Direction> m_Way;
        private readonly Button                               m_Button;

        private bool m_HasInput;

        internal FakeMenu(string name, IInputRouter inputRouter, List<string> log)
        {
            m_Name        = name;
            m_InputRouter = inputRouter;
            m_Log         = log;
            m_Way         = new Queue<NavigationMoveEvent.Direction>();
            m_Button      = new Button();
            m_HasInput    = false;

            m_Button.RegisterCallback<NavigationMoveEvent>(OnMoved);
            m_Button.RegisterCallback<NavigationSubmitEvent>(_ => OnConfirmed());
        }

        /// <summary>What it does as Confirm is pressed on its button; null for nothing.</summary>
        internal Action Confirmed { get; set; }

        /// <summary>What it does as Cancel is pressed; null for nothing.</summary>
        internal Action Cancelled { get; set; }

        /// <summary>Whether there is a way to anything asked for.</summary>
        internal bool IsReachable { get; set; }

        internal bool HasInput => m_HasInput;

        /// <summary>The presses that lead to whatever is asked for next.</summary>
        internal void SetWay(params NavigationMoveEvent.Direction[] way)
        {
            IsReachable = true;

            for (int i = 0; i < way.Length; i++)
            {
                m_Way.Enqueue(way[i]);
            }
        }

        bool IMenu.HidePreviousUIOnSuspend => true;

        Task IMenu.OnEnterAsync(VisualElement parent, ulong menuId, Dictionary<string, object> args)
        {
            m_Log.Add($"{m_Name} opens");

            parent.Add(m_Button);
            m_Button.Focus();
            m_InputRouter.Push(this);

            return Task.CompletedTask;
        }

        Task IMenu.OnSuspendAsync(bool hideUI) => Task.CompletedTask;

        Task IMenu.OnResumeAsync()
        {
            m_Log.Add($"{m_Name} is back");
            m_Button.Focus();

            return Task.CompletedTask;
        }

        Task IMenu.OnExitAsync()
        {
            m_Log.Add($"{m_Name} closes");

            m_InputRouter.Pop(this);
            m_Button.RemoveFromHierarchy();

            return Task.CompletedTask;
        }

        void IMenu.SetInputEnabled(bool enabled) => m_HasInput = enabled;

        bool ICursorMenu.TryFindStep(ulong name, out NavigationMoveEvent.Direction direction)
        {
            direction = m_Way.Count > 0 ? m_Way.Peek() : NavigationMoveEvent.Direction.None;

            return IsReachable;
        }

        bool IInputContext.TakesMovement => true;

        bool IInputContext.Handle(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                Write("Cancel");
                Cancelled?.Invoke();
            }
            else if (action == MenuActions.NextMember)
            {
                Write(MenuActions.NEXT_MEMBER);
            }

            return true;
        }

        private void OnMoved(NavigationMoveEvent moved)
        {
            Write(moved.direction.ToString());

            if (m_Way.Count > 0)
            {
                m_Way.Dequeue();
            }
        }

        private void OnConfirmed()
        {
            Write("Confirm");
            Confirmed?.Invoke();
        }

        private void Write(string press)
        {
            m_Log.Add(m_HasInput ? $"{m_Name} {press}" : $"{m_Name} {press} without input");
        }
    }
}
