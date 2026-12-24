using System.Collections.Generic;
using RPGFramework.Hashing;
using RPGFramework.Menu.Tutorials;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Has the running game play a tutorial as its database has it, exported or not, over the first menu on screen with the
    /// player's input, starting the game where it is not running. What was asked for is kept in the session's state, as entering
    /// play mode may reload every assembly.
    /// </summary>
    internal static class TutorialPlayback
    {
        /// <summary>What <see cref="Ask" /> stops at to play it all, as the game would.</summary>
        internal const int WHOLE = -1;

        private const string DATABASE = "RPGFramework.Menu.TutorialPlayback.Database";
        private const string TUTORIAL = "RPGFramework.Menu.TutorialPlayback.Tutorial";
        private const string STOP_AT  = "RPGFramework.Menu.TutorialPlayback.StopAt";
        private const string STARTED  = "RPGFramework.Menu.TutorialPlayback.Started";

        /// <summary>Whether one asked for waits for a menu to play over.</summary>
        internal static bool IsWaiting => SessionState.GetInt(TUTORIAL, -1) >= 0;

        /// <summary>
        /// Plays a tutorial, or says what stops it. Its place in the database, and the step to stop at: the number of its steps
        /// hands the menus over once they are all taken, to record what is pressed.
        /// </summary>
        internal static string[] Ask(TutorialDatabaseAsset database, int tutorial, int stopAt)
        {
            string[] problems = TutorialExport.ProblemsPlaying(database.Tutorials, tutorial, TutorialNamesHeld.FindInProject());

            if (problems.Length > 0)
            {
                return problems;
            }

            SessionState.SetString(DATABASE, AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(database)));
            SessionState.SetInt(TUTORIAL, tutorial);
            SessionState.SetInt(STOP_AT, stopAt);

            Wait();

            if (!EditorApplication.isPlaying)
            {
                StartTheGame();
            }

            return problems;
        }

        [InitializeOnLoadMethod]
        private static void Wait()
        {
            EditorApplication.update               -= PlayOnceAMenuIsOpen;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;

            if (IsWaiting)
            {
                EditorApplication.update               += PlayOnceAMenuIsOpen;
                EditorApplication.playModeStateChanged += OnPlayModeChanged;
            }
        }

        // From the scene a player starts in, whichever is open, as the menus need everything the ones before it make.
        private static void StartTheGame()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;

            for (int i = 0; i < scenes.Length && EditorSceneManager.playModeStartScene == null; i++)
            {
                if (scenes[i].enabled)
                {
                    EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes[i].path);

                    SessionState.SetBool(STARTED, true);
                }
            }

            EditorApplication.EnterPlaymode();
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            // The next press of Play is the author's own, from the scene they have open.
            if (change == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(STARTED, false))
            {
                EditorSceneManager.playModeStartScene = null;

                SessionState.EraseBool(STARTED);
            }

            if (change == PlayModeStateChange.EnteredEditMode)
            {
                Forget();
            }
        }

        private static void PlayOnceAMenuIsOpen()
        {
            MenuModuleMonoBehaviour menus = EditorApplication.isPlaying ? Object.FindAnyObjectByType<MenuModuleMonoBehaviour>() : null;

            if (menus == null || !menus.CanRehearse)
            {
                return;
            }

            TutorialDatabaseAsset database = AssetDatabase.LoadAssetAtPath<TutorialDatabaseAsset>(AssetDatabase.GUIDToAssetPath(SessionState.GetString(DATABASE, string.Empty)));
            int                   tutorial = SessionState.GetInt(TUTORIAL, -1);
            int                   stopAt   = SessionState.GetInt(STOP_AT, WHOLE);

            Forget();
            Play(menus, database, tutorial, stopAt);
        }

        private static void Play(MenuModuleMonoBehaviour menus, TutorialDatabaseAsset database, int tutorial, int stopAt)
        {
            ITutorialDatabase tutorials = TutorialFile.Read(TutorialExport.ProjectFile(database));
            ulong             name      = Fnv1a64.Hash(database.Tutorials[tutorial].Name);
            List<string>      buttons   = TutorialButtonNames.FindInProject();
            TutorialRecorder  recorder  = new TutorialRecorder(CursorNames.FindInProject().Names, buttons);

            tutorials.TryGetDefinition(name, out TutorialDefinition definition);

            definition.Rehearsal = new TutorialRehearsal(database, tutorial, stopAt, recorder);

            menus.Rehearse(tutorials, name);
        }

        private static void Forget()
        {
            SessionState.EraseString(DATABASE);
            SessionState.EraseInt(TUTORIAL);
            SessionState.EraseInt(STOP_AT);

            Wait();
        }
    }
}
