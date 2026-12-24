using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The entry's picture, as the codex gives it; none for one not yet known, or one with none.</summary>
    [UxmlElement]
    public sealed partial class CodexPicture : Image, ICodexSlotElement
    {
        void ICodexSlotElement.Show(CodexRow row, ICodexDatabase codex, ILocalisationService localisation)
        {
            sprite = codex.GetPicture(row.Entry.Entry);
        }

        void ICodexSlotElement.ShowLocked(int number, ILocalisationService localisation)
        {
            sprite = null;
        }
    }
}
