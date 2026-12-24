using RPGFramework.Core.Editor;
using RPGFramework.Menu.Tutorials;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    internal sealed class TutorialDatabaseSection : IGameDataSection
    {
        internal const string TITLE = "Tutorial Database";

        string IGameDataSection.Tab => GameDataTabs.TUTORIALS;

        int IGameDataSection.Order => GameDataTabs.TUTORIALS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(TutorialDatabaseAsset), TITLE);
        }
    }

    internal sealed class TutorialFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        public TutorialFileExport()
        {
            IDatabaseFileExportFactory files = new DatabaseFileExportFactory();

            m_File = files.Create<TutorialDatabaseAsset>(TutorialDatabaseSection.TITLE, TutorialFile.FILE_NAME, TutorialExport.ProjectProblems, TutorialExport.ProjectFile);
        }

        string IGameDataExport.Tab => GameDataTabs.TUTORIALS;

        int IGameDataExport.Order => GameDataExportOrder.TUTORIALS;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }
}
