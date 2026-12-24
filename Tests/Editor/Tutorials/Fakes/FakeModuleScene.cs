using System.Threading.Tasks;
using RPGFramework.Core;
using RPGFramework.Core.Input;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>A menu scene of an input adapter and a UI.</summary>
    internal sealed class FakeModuleScene : IModuleScene
    {
        private readonly InputAdapter  m_InputAdapter;
        private readonly VisualElement m_Root;

        internal FakeModuleScene(InputAdapter inputAdapter, VisualElement root)
        {
            m_InputAdapter = inputAdapter;
            m_Root         = root;
        }

        T IModuleScene.Find<T>() => m_InputAdapter as T;

        Task<VisualElement> IModuleScene.FindUIRootAsync() => Task.FromResult(m_Root);
    }
}
