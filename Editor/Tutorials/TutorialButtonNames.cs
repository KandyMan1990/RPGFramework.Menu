using System.Collections.Generic;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Input;
using RPGFramework.Menu.SubMenus;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// The buttons a tutorial can press: Confirm, Cancel, the directions, and every other button the menus read, a game's own
    /// among them.
    /// </summary>
    internal static class TutorialButtonNames
    {
        internal static List<string> FindInProject()
        {
            IButtonActionNames actions = new ButtonActionNames(typeof(MenuModuleMonoBehaviour));
            List<string>       names   = new List<string>
            {
                CoreActions.CONFIRM,
                CoreActions.CANCEL,
                TutorialButtons.UP,
                TutorialButtons.DOWN,
                TutorialButtons.LEFT,
                TutorialButtons.RIGHT
            };

            for (int i = 0; i < actions.Names.Count; i++)
            {
                string name = actions.Names[i];

                // UI Toolkit's name for Confirm.
                if (name != MenuActions.SUBMIT && !names.Contains(name))
                {
                    names.Add(name);
                }
            }

            return names;
        }
    }
}
