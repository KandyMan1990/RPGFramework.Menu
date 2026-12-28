using RPGFramework.Core.Store;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>Money with no maximum, none to begin with.</summary>
    internal sealed class FakeMoney : IMoneyStore
    {
        private uint m_Money;

        uint IMoneyStore.Money => m_Money;

        void IMoneyStore.AddMoney(long amount) => m_Money = (uint)(m_Money + amount);
    }
}
