using System;
using System.Collections.Generic;
using RPGFramework.Core.Input;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>Offers each press to its contexts from the last pushed down, as Core's does with nothing locked.</summary>
    internal sealed class FakeInputRouter : IInputRouter
    {
        private readonly List<IInputContext> m_Contexts;

        internal FakeInputRouter()
        {
            m_Contexts = new List<IInputContext>();
        }

        void IInputRouter.Push(IInputContext context) => m_Contexts.Add(context);

        IInputContext IInputRouter.Pop(IInputContext context)
        {
            m_Contexts.Remove(context);

            return m_Contexts.Count == 0 ? null : m_Contexts[^1];
        }

        void IInputRouter.Clear() => m_Contexts.Clear();

        void IInputRouter.Route(ulong action)
        {
            for (int i = m_Contexts.Count - 1; i >= 0; i--)
            {
                if (m_Contexts[i].Handle(action))
                {
                    return;
                }
            }
        }

        bool IInputRouter.MovementReaches(IInputContext context) => throw new NotSupportedException();
    }
}
