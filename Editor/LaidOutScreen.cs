using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// A screen of its own that lays a layout out as a game would, at any size, with nothing playing: Core's Panel Settings
    /// drawn to a texture. Outside play mode Unity lays such a screen out only through its internal
    /// <c>UIElementsRuntimeUtility.UpdatePanels</c>, so this calls it by name, and is not <see cref="IsReady">ready</see>
    /// should a Unity version change it.
    /// </summary>
    internal sealed class LaidOutScreen : IDisposable
    {
        private const string PANEL_SETTINGS = "Packages/com.rpgframework.core/Runtime/UI Toolkit/PanelSettings.asset";

        private const BindingFlags MEMBERS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

        // A layout settles over a few passes: a size taken from the screen, then what is laid out by it.
        private const int PASSES = 3;

        private readonly MethodInfo    m_UpdatePanels;
        private readonly GameObject    m_Holder;
        private readonly PanelSettings m_Settings;

        private RenderTexture m_Texture;
        private VisualElement m_Root;

        internal LaidOutScreen()
        {
            Type utility = typeof(PanelRenderer).Assembly.GetType("UnityEngine.UIElements.UIElementsRuntimeUtility");

            m_UpdatePanels = utility?.GetMethod("UpdatePanels", MEMBERS, null, Type.EmptyTypes, null);
            m_Holder       = new GameObject("Laid Out Screen") { hideFlags = HideFlags.HideAndDontSave };
            m_Settings     = Object.Instantiate(AssetDatabase.LoadAssetAtPath<PanelSettings>(PANEL_SETTINGS));
            m_Texture      = null;
            m_Root         = null;

            m_Settings.hideFlags = HideFlags.HideAndDontSave;

            SetSize(new Vector2Int(1920, 1080));

            PanelRenderer screen = m_Holder.AddComponent<PanelRenderer>();

            screen.panelSettings = m_Settings;
            screen.RegisterUIReloadCallback((_, root, _) => m_Root = root);

            Update();
        }

        internal bool IsReady => m_Root != null;

        /// <summary>The whole screen, in the UI's units.</summary>
        internal Rect Area => m_Root.panel.visualTree.layout;

        /// <summary>Lays <paramref name="layout" /> out on a screen of <paramref name="size" /> pixels, in place of the last.</summary>
        internal void Show(VisualElement layout, Vector2Int size)
        {
            SetSize(size);

            m_Root.Clear();
            m_Root.Add(layout);

            for (int i = 0; i < PASSES; i++)
            {
                Update();
            }
        }

        void IDisposable.Dispose()
        {
            Object.DestroyImmediate(m_Holder);
            Object.DestroyImmediate(m_Settings);
            Object.DestroyImmediate(m_Texture);
        }

        private void SetSize(Vector2Int size)
        {
            RenderTexture last = m_Texture;

            m_Texture = new RenderTexture(size.x, size.y, 0) { hideFlags = HideFlags.HideAndDontSave };

            m_Texture.Create();
            m_Settings.targetTexture = m_Texture;

            if (last != null)
            {
                Object.DestroyImmediate(last);
            }
        }

        private void Update()
        {
            m_UpdatePanels?.Invoke(null, null);
        }
    }
}
