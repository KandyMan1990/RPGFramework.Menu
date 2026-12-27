using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.DI;
using RPGFramework.Menu.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>
    /// A menu scene that names its installer, an asset, which holds a provider with no layouts. Both are saved while the test
    /// runs, as Unity follows only saved assets.
    /// </summary>
    internal sealed class WhenTheProviderIsOnTheScenesInstaller
    {
        private const string FOLDER_NAME = "MenuSceneToCheck";
        private const string FOLDER      = "Assets/" + FOLDER_NAME;

        private Scene        m_Scene;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Scene    = EditorSceneManager.NewPreviewScene();
            m_Problems = new List<string>();

            MenuUIProvider        provider  = ScriptableObject.CreateInstance<MenuUIProvider>();
            InstallerWithProvider installer = ScriptableObject.CreateInstance<InstallerWithProvider>();
            GameObject            holder    = new GameObject("Installer");

            AssetDatabase.CreateFolder("Assets", FOLDER_NAME);
            AssetDatabase.CreateAsset(provider, FOLDER + "/Provider.asset");
            SetReference(installer, "m_Provider", provider);
            AssetDatabase.CreateAsset(installer, FOLDER + "/Installer.asset");

            SceneManager.MoveGameObjectToScene(holder, m_Scene);
            SetReference(holder.AddComponent<SceneInstallerMonoBehaviour>(), "m_SceneInstaller", installer);

            MenuLayoutsCheck.CheckScene(m_Scene, m_Problems);
        }

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.ClosePreviewScene(m_Scene);
            AssetDatabase.DeleteAsset(FOLDER);
        }

        [Test]
        public void ThenItsLayoutsAreChecked()
        {
            Assert.IsNotEmpty(m_Problems);
        }

        private static void SetReference(Object holder, string field, Object value)
        {
            SerializedObject serialized = new SerializedObject(holder);

            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
