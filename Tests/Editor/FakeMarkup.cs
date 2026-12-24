using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests
{
    /// <summary>Reads no marked-up text.</summary>
    internal sealed class FakeMarkup : IMarkupService
    {
        void IMarkupService.Attach(VisualElement root)
        {
        }
    }
}
