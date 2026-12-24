using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// What the entry's category calls its state, such as a quest's <c>Done</c>, in the player's language; empty for a
    /// state the category gives no name, or an entry not yet known.
    /// </summary>
    [UxmlElement]
    public sealed partial class CodexState : Label, ICodexSlotElement
    {
        void ICodexSlotElement.Show(CodexRow row, ICodexDatabase codex, ILocalisationService localisation)
        {
            ulong key = codex.GetCategory(row.Entry.Category).GetStateKey(row.State);

            text = key == 0 ? string.Empty : localisation.Get(key);
        }

        void ICodexSlotElement.ShowLocked(int number, ILocalisationService localisation)
        {
            text = string.Empty;
        }
    }
}
