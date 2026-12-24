using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Tests.Tutorials
{
    internal sealed class WhenAnExportedTutorialsMenuIsOpenedOnSomething
    {
        private const string OPENED_ON = "m_OpenedOn";

        private TutorialToCheck m_Written;

        [SetUp]
        public void SetUp()
        {
            m_Written = new TutorialToCheck();
        }

        [TearDown]
        public void TearDown()
        {
            m_Written.Destroy();
        }

        [Test]
        public void ThenAShopIsGivenByItsName()
        {
            m_Written.Set(TutorialEntry.MENU, MenuIds.SHOP);
            m_Written.Set(OPENED_ON, TutorialToCheck.SHOP);

            Assert.AreEqual(Fnv1a64.Hash(TutorialToCheck.SHOP), Read().Argument);
        }

        [Test]
        public void ThenANumberIsGivenAsItIsWritten()
        {
            m_Written.Set(TutorialEntry.MENU, TutorialToCheck.COUNTER);
            m_Written.Set(OPENED_ON, "12");

            Assert.AreEqual(12, Read().Argument);
        }

        [Test]
        public void ThenOneLeftFromAnotherMenuIsNotGiven()
        {
            m_Written.Set(OPENED_ON, TutorialToCheck.SHOP);

            Assert.AreEqual(0, Read().Argument);
        }

        private TutorialDefinition Read()
        {
            ITutorialDatabase tutorials = TutorialFile.Read(m_Written.Write());

            tutorials.TryGetDefinition(Fnv1a64.Hash(TutorialToCheck.NAME), out TutorialDefinition tutorial);

            return tutorial;
        }
    }
}
