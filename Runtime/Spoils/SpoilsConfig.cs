using RPGFramework.Core.Audio;
using UnityEngine;

namespace RPGFramework.Menu.Spoils
{
    /// <summary>
    /// How the victory screens count, and the sounds they make as they do. Menu's own, which makes none, is used unless a game
    /// makes another and gives it to the menu module.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Menu/Spoils Config", fileName = "Spoils Config")]
    internal sealed class SpoilsConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("The seconds each point, or each of the money, takes to count, so that a few are soon counted; 0 for all at once")]
        private float m_SecondsAPoint = 0.05f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("The longest any number takes to count, however large it is; 0 for all at once")]
        private float m_LongestCountSeconds = 2f;

        [SerializeField]
        [SoundName]
        [Tooltip("While a page counts: one that loops, stopped as the count ends")]
        private ulong m_CountSound;

        [SerializeField]
        [SoundName]
        [Tooltip("A level gained")]
        private ulong m_GrewSound;

        [SerializeField]
        [SoundName]
        [Tooltip("A page listing goods shown, or the next of them")]
        private ulong m_GoodsSound;

        internal float SecondsAPoint       => m_SecondsAPoint;
        internal float LongestCountSeconds => m_LongestCountSeconds;
        internal ulong CountSound          => m_CountSound;
        internal ulong GrewSound           => m_GrewSound;
        internal ulong GoodsSound          => m_GoodsSound;

#if UNITY_EDITOR
        private const string DEFAULT_PATH = "Packages/com.rpgframework.menu/Runtime/Spoils/Spoils Config.asset";

        /// <summary>Menu's own, which a menu module is given as it is made.</summary>
        internal static SpoilsConfig LoadDefault()
        {
            return UnityEditor.AssetDatabase.LoadAssetAtPath<SpoilsConfig>(DEFAULT_PATH);
        }
#endif
    }
}
