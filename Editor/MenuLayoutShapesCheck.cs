using System.Collections.Generic;
using RPGFramework.Menu.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// What of a Menu UI Provider's layouts falls off a screen of another shape than the one they were drawn on. Warnings,
    /// never a reason to refuse a build: a game may keep a panel off the screen to slide it in. It sees each layout as its
    /// file has it, not what a menu fills in, so the party members' slots, which a menu hides where there is no member, and
    /// what is inside a scrolling list are left out.
    /// </summary>
    internal static class MenuLayoutShapesCheck
    {
        private const string SCROLLED = "unity-scroll-view__content-container";

        // Units an element may reach past the screen by, as sizes are rounded to whole pixels.
        private const float NEAR = 1f;

        internal static void Check(MenuUIProvider provider, List<string> warnings)
        {
            SerializedObject   serialized = new SerializedObject(provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");

            using (LaidOutScreen screen = new LaidOutScreen())
            {
                if (!screen.IsReady)
                {
                    warnings.Add($"'{provider.name}': its layouts could not be laid out at other screen shapes, as this version of Unity has changed what the check uses");
                    return;
                }

                for (int i = 0; i < layouts.arraySize; i++)
                {
                    VisualTreeAsset layout = MenuLayoutsCheck.Layout(layouts, i) as VisualTreeAsset;

                    if (layout == null)
                    {
                        continue;
                    }

                    TemplateContainer instance = layout.Instantiate();

                    // As the menu's own screen holds it.
                    instance.style.flexGrow = 1f;

                    CheckLayout($"{layout.name} ({MenuLayoutsCheck.Name(layouts, i)})", instance, screen, warnings);
                }
            }
        }

        /// <summary>The warnings of one layout, one for each shape of screen anything falls off.</summary>
        internal static void CheckLayout(string where, VisualElement layout, LaidOutScreen screen, List<string> warnings)
        {
            ScreenShape[] shapes = ScreenShape.CreateAll();

            layout.Query<PartyMember>().ForEach(member => member.style.display = DisplayStyle.None);

            for (int i = 0; i < shapes.Length; i++)
            {
                screen.Show(layout, shapes[i].Size);

                CheckShape(where, layout, shapes[i], screen.Area, warnings);
            }
        }

        private static void CheckShape(string where, VisualElement layout, ScreenShape shape, Rect screen, List<string> warnings)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();
            VisualElement       first    = null;
            int                 count    = 0;

            for (int i = 0; i < elements.Count; i++)
            {
                if (!IsShown(elements[i]) || Problem(elements[i].worldBound, screen) == null)
                {
                    continue;
                }

                count++;

                // What holds an element that falls off often does too, and says less.
                if (first == null || first.Contains(elements[i]))
                {
                    first = elements[i];
                }
            }

            if (first == null)
            {
                return;
            }

            string others = count > 1 ? $", and {count - 1} more fall off it" : string.Empty;

            warnings.Add($"{where}: on a {shape.Name} screen {Describe(first)} {Problem(first.worldBound, screen)}{others}");
        }

        // Null for one wholly on the screen.
        private static string Problem(Rect element, Rect screen)
        {
            if (element.yMax > screen.yMax + NEAR)
            {
                return $"ends at {element.yMax:0}, below its foot at {screen.yMax:0}";
            }

            if (element.xMax > screen.xMax + NEAR)
            {
                return $"ends at {element.xMax:0}, past its right edge at {screen.xMax:0}";
            }

            if (element.yMin < screen.yMin - NEAR)
            {
                return $"starts {screen.yMin - element.yMin:0} above its top";
            }

            if (element.xMin < screen.xMin - NEAR)
            {
                return $"starts {screen.xMin - element.xMin:0} before its left edge";
            }

            return null;
        }

        private static bool IsShown(VisualElement element)
        {
            Rect bounds = element.worldBound;

            if (!(bounds.width > 0f) || !(bounds.height > 0f) || element.resolvedStyle.visibility == Visibility.Hidden)
            {
                return false;
            }

            for (VisualElement held = element; held != null; held = held.hierarchy.parent)
            {
                if (held.resolvedStyle.display == DisplayStyle.None || held.ClassListContains(SCROLLED))
                {
                    return false;
                }
            }

            return true;
        }

        private static string Describe(VisualElement element)
        {
            return string.IsNullOrEmpty(element.name) ? $"a {element.GetType().Name} with no name" : $"'{element.name}'";
        }
    }
}
