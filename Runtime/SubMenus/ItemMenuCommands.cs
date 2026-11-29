using RPGFramework.Hashing;
using Unity.Scripting.LifecycleManagement;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The Item menu's commands, each the hash of its name, as an entry in its layout names one with <c>command</c>.
    /// </summary>
    [NoAutoStaticsCleanup]
    internal sealed class ItemMenuCommands
    {
        /// <summary>The name of the command choosing an item to use.</summary>
        internal const string USE = "Use";

        /// <summary>The name of the command swapping two slots.</summary>
        internal const string REARRANGE = "Rearrange";

        /// <summary>The name of the command sorting the inventory.</summary>
        internal const string SORT = "Sort";

        internal static readonly ulong Use = Fnv1a64.Hash(USE);

        internal static readonly ulong Rearrange = Fnv1a64.Hash(REARRANGE);

        internal static readonly ulong Sort = Fnv1a64.Hash(SORT);
    }
}
