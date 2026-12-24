using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Inspector for <see cref="TutorialDatabaseAsset" />: the pace, the tutorials master–detail, and its export through the
    /// Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(TutorialDatabaseAsset))]
    internal sealed class TutorialDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewTutorial";

        private const string EXPORTED = "The file holds these tutorials as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported. A build writes it afresh.";
        private const string TOOLTIP  = "Write every tutorial, its save and its steps to Assets/StreamingAssets/Tutorials.bin, which play mode and a build read";

        public override VisualElement CreateInspectorGUI()
        {
            IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();
            IExportPanelFactory       panels     = new ExportPanelFactory();
            VisualElement             root       = inspectors.Create(serializedObject, TutorialDatabaseAsset.TUTORIALS, TutorialEntry.NAME, NEW_NAME, null, MakePlayPanel);

            root.Add(panels.Create(serializedObject, new TutorialFileExport(), EXPORTED, STALE, TOOLTIP));

            return root;
        }

        private VisualElement MakePlayPanel(string tutorial) => new TutorialPlayPanel(target as TutorialDatabaseAsset, tutorial);
    }
}
