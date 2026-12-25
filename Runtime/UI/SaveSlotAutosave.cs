using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// Holds what a save slot shows only for an autosave, one the game wrote rather than the player, such as the text saying
    /// so. The Save menu lists none.
    /// </summary>
    [UxmlElement]
    public sealed partial class SaveSlotAutosave : VisualElement, ISaveSlotElement
    {
        void ISaveSlotElement.Show(SavePreview preview, ILocalisationService localisation)
        {
            style.display = preview.IsAutosave ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
