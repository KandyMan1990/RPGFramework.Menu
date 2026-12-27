using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Checks the menu scene's Menu UI Provider as Unity processes the scene: a player build fails on a declared menu with
    /// no layout, a layout no menu declares, or a name a layout gives that the project does not hold, and a scene loaded
    /// in play mode logs it, so it is seen the first time the menus run rather than as one menu opens.
    /// </summary>
    internal sealed class MenuLayoutsSceneCheck : IProcessSceneWithReport
    {
        int IOrderedCallback.callbackOrder => 0;

        void IProcessSceneWithReport.OnProcessScene(Scene scene, BuildReport report)
        {
            if (!MenuLayoutsCheck.HoldsMenuModule(scene))
            {
                return;
            }

            // Not as the scene loads in play mode, where the game's own screens are being laid out.
            if (report != null)
            {
                WarnOfShapes(scene);
            }

            List<string> problems = new List<string>();

            MenuLayoutsCheck.CheckScene(scene, problems);

            if (problems.Count == 0)
            {
                return;
            }

            string message = $"{scene.name}'s menu layouts have {problems.Count} problem(s):\n  {string.Join("\n  ", problems)}";

            if (report == null)
            {
                Debug.LogError(message);
                return;
            }

            throw new BuildFailedException(message);
        }

        private static void WarnOfShapes(Scene scene)
        {
            List<string> warnings = new List<string>();

            MenuLayoutsCheck.CheckSceneShapes(scene, warnings);

            if (warnings.Count > 0)
            {
                Debug.LogWarning($"{scene.name}'s menu layouts do not fit every screen:\n  {string.Join("\n  ", warnings)}");
            }
        }
    }
}
