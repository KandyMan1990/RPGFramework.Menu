using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>Its Confirm, a plain press export cannot check, opens the Save menu, which would write over the player's file.</summary>
    internal sealed class WhenATutorialOpensAMenuThatWritesFiles
    {
        private TutorialGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new TutorialGame(TutorialStep.Press(CoreActions.Confirm, 1), TutorialStep.Words(5, Vector2Int.zero, default));

            m_Game.Item.Confirmed = () => m_Game.Menus.PushMenu(MenuIds.Save).FireAndForget();
        }

        [TearDown]
        public void TearDown()
        {
            m_Game.Destroy();
        }

        [Test]
        public void ThenItIsNotOpenedAndTheTutorialGoesOn()
        {
            LogAssert.Expect(LogType.Error, new Regex("opens Save, which writes the game's files"));

            m_Game.Play();

            CollectionAssert.AreEqual(new[] { "Item Confirm", "0.5 seconds", "words 5" }, m_Game.Log.GetRange(3, m_Game.Log.Count - 3));
        }
    }
}
