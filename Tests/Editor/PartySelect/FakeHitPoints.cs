using System;
using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>Each record's HP as a test sets it, 0 knocked out.</summary>
    internal sealed class FakeHitPoints : IHitPointStore
    {
        private readonly int[] m_HitPoints;

        internal FakeHitPoints(int[] hitPoints)
        {
            m_HitPoints = hitPoints;
        }

        int IHitPointStore.GetHitPoints(int record) => m_HitPoints[record];

        int IHitPointStore.GetMaxHitPoints(int record) => throw new NotSupportedException();

        void IHitPointStore.SetHitPoints(int record, int hitPoints) => throw new NotSupportedException();
    }
}
