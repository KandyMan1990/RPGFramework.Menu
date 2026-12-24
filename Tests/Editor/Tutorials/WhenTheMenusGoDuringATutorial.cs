using System.Collections;
using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>The menu module exits while a tutorial's words wait for the player.</summary>
    internal sealed class WhenTheMenusGoDuringATutorial
    {
        private TutorialGame m_Game;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Words(5, Vector2Int.zero, default));

            m_Game.Play();
            m_Game.Log.Clear();

            Task leaving = m_Game.LeaveTheMenus();

            yield return TutorialGame.WaitUntil(() => leaving.IsCompleted);
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenThePlaythroughIsPutBackLast()
        {
            CollectionAssert.AreEqual(new[] { "Item closes", "words close", "put back" }, m_Game.Log);
        }
    }
}
