using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The entry's title in the player's language; empty for one not yet known.</summary>
    [UxmlElement]
    public sealed partial class CodexTitle : Label, ICodexSlotElement
    {
        void ICodexSlotElement.Show(CodexEntryDefinition entry, byte state, int number, ICodexDatabase codex, ILocalisationService localisation)
        {
            text = localisation.Get(entry.TitleKey);
        }

        void ICodexSlotElement.ShowLocked(int number, ILocalisationService localisation)
        {
            text = string.Empty;
        }
    }
}
