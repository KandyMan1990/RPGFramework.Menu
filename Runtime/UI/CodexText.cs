using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The entry's text: each of its paragraphs shown now, in order, its picture above its text, scrolled back to the top as
    /// it is shown; nothing for one not yet known. Outside the Codex menu's list it is the page, which takes the cursor to be
    /// read, its help line the text <see cref="Help" /> names, or <see cref="AloneHelp" /> while the entry is shown on its
    /// own, one of the links in view chosen while it does. An entry a tutorial belongs to ends with the line
    /// <see cref="ShowMeHow" /> names, a link that plays it.
    /// </summary>
    [UxmlElement]
    public sealed partial class CodexText : ScrollView, ICodexSlotElement
    {
        // How much wider m_LaidOut grows at a time, many pixels on the smallest window as a layout is rounded to whole ones,
        // and how wide before it starts again.
        private const float WIDER  = 64f;
        private const float WIDEST = 1024f;

        // How near the end counts as there, in the UI's units, as a layout is rounded.
        private const float END_TOLERANCE = 1f;

        // A view per paragraph shown so far, the first m_Shown in use, the last of them the tutorial's line where there is one.
        private readonly List<CodexParagraphView> m_Paragraphs;

        // Unity tells an element it was laid out only where its layout changed, which another page need not do. This one,
        // never seen, is made another width each time a page is opened, so it is told whatever the page holds.
        private readonly VisualElement m_LaidOut;

        private int m_Shown;

        // The page's links, by their places among its paragraphs, the one chosen, and whether the page is being read.
        private int[] m_Links;
        private int   m_Chosen;
        private bool  m_Reading;

        // Where the page is to be opened, once it is laid out.
        private CodexPlace m_OpenAt;
        private bool       m_Opening;

        /// <summary>The player chose another link by the pointer.</summary>
        internal event Action LinkPointedAt;

        /// <summary>The player clicked a link, now the one chosen.</summary>
        internal event Action LinkClicked;

        public CodexText() : base(ScrollViewMode.Vertical)
        {
            m_Paragraphs = new List<CodexParagraphView>();
            m_LaidOut    = new VisualElement { pickingMode = PickingMode.Ignore };
            m_Shown      = 0;
            m_Links      = Array.Empty<int>();
            m_Chosen     = CodexLinks.NONE;
            m_Reading    = false;
            m_OpenAt     = default;
            m_Opening    = false;

            verticalScrollerVisibility   = ScrollerVisibility.Hidden;
            horizontalScrollerVisibility = ScrollerVisibility.Hidden;

            m_LaidOut.style.position = Position.Absolute;
            m_LaidOut.style.width    = 0f;

            hierarchy.Add(m_LaidOut);

            m_LaidOut.RegisterCallback<GeometryChangedEvent>(_ => OnLaidOut());
            verticalScroller.valueChanged += _ => OnScrolled();
        }

        /// <summary>The key, <c>Sheet/Key</c>, of the help line's text while the page is read.</summary>
        [UxmlAttribute, LocalisationKey]
        public string Help { get; set; }

        /// <summary>
        /// The key, <c>Sheet/Key</c>, of the help line's text while the page is read on its own, opened by its name; without
        /// one it is <see cref="Help" />'s.
        /// </summary>
        [UxmlAttribute, LocalisationKey]
        public string AloneHelp { get; set; }

        /// <summary>
        /// The key, <c>Sheet/Key</c>, of the line that plays the tutorial an entry has; without one no page offers it.
        /// </summary>
        [UxmlAttribute, LocalisationKey]
        public string ShowMeHow { get; set; }

        /// <summary>The name hash of the tutorial the chosen link plays; 0 with none chosen, or one that leads to an entry.</summary>
        internal ulong Tutorial => m_Chosen == CodexLinks.NONE ? 0 : m_Paragraphs[m_Links[m_Chosen]].Tutorial;

        /// <summary>The name hash of the entry the chosen link leads to; 0 with none chosen, or one that plays a tutorial.</summary>
        internal ulong LeadsTo => m_Chosen == CodexLinks.NONE ? 0 : m_Paragraphs[m_Links[m_Chosen]].LeadsTo;

        /// <summary>Where the page is being read.</summary>
        internal CodexPlace Place => new CodexPlace(scrollOffset.y, m_Chosen);

        /// <summary>The key of the help line's text while the page is read, on its own or beside its category's list.</summary>
        internal string HelpFor(bool alone) => alone && !string.IsNullOrEmpty(AloneHelp) ? AloneHelp : Help;

        private float End => math.max(0f, contentContainer.layout.height - contentViewport.layout.height);

        private CodexLinkSpan View => new CodexLinkSpan(scrollOffset.y, scrollOffset.y + contentViewport.layout.height);

        void ICodexSlotElement.Show(CodexRow row, ICodexDatabase codex, ILocalisationService localisation)
        {
            m_Shown = row.Paragraphs.Count;

            for (int i = 0; i < m_Shown; i++)
            {
                Paragraph(i).Show(row.Paragraphs[i], codex, localisation);
            }

            if (row.Tutorial != 0 && !string.IsNullOrEmpty(ShowMeHow))
            {
                Paragraph(m_Shown).ShowTutorial(row.Tutorial, localisation.Get(ShowMeHow));

                m_Shown++;
            }

            FindLinks();
            ShowFromTheTop();
        }

        void ICodexSlotElement.ShowLocked(int number, ILocalisationService localisation)
        {
            m_Shown = 0;
            m_Links = Array.Empty<int>();

            ShowFromTheTop();
        }

        private void FindLinks()
        {
            int links = 0;

            for (int i = 0; i < m_Shown; i++)
            {
                if (IsLink(m_Paragraphs[i]))
                {
                    links++;
                }
            }

            m_Links = links == 0 ? Array.Empty<int>() : new int[links];
            links   = 0;

            for (int i = 0; i < m_Shown; i++)
            {
                if (IsLink(m_Paragraphs[i]))
                {
                    m_Links[links++] = i;
                }
            }
        }

        private static bool IsLink(CodexParagraphView paragraph) => paragraph.LeadsTo != 0 || paragraph.Tutorial != 0;

        /// <summary>Begins reading the page shown at a place in it, its link chosen where that is in view.</summary>
        internal void Open(CodexPlace place)
        {
            m_Reading = true;
            m_Opening = true;
            m_OpenAt  = place;

            m_LaidOut.style.width = m_LaidOut.style.width.value.value % WIDEST + WIDER;
        }

        /// <summary>Ends reading: no link is chosen until the page is opened again.</summary>
        internal void Close()
        {
            m_Reading = false;
            m_Opening = false;

            Choose(CodexLinks.NONE);
        }

        /// <summary>
        /// Moves to the next link in view, down the page for a <paramref name="by" /> above 0 and up it for one below, or
        /// scrolls a line where there is none; whether it moved to a link.
        /// </summary>
        internal bool Move(int by)
        {
            int next = CodexLinks.Next(Spans(), m_Chosen, by, View);

            if (next == CodexLinks.NONE)
            {
                ScrollLines(by);

                return false;
            }

            Choose(next);

            return true;
        }

        /// <summary>
        /// Scrolls on by what the page shows, but for a line to read on from; false at its end, with nothing more to show.
        /// </summary>
        internal bool ScrollOn()
        {
            if (m_Shown == 0 || scrollOffset.y >= End - END_TOLERANCE)
            {
                return false;
            }

            float line = m_Paragraphs[0].LineHeight;

            ScrollTo(scrollOffset.y + math.max(line, contentViewport.layout.height - line));

            return true;
        }

        // No further than its top or its end, which the scroller's own range does not hold to.
        private void ScrollLines(int lines)
        {
            if (m_Shown > 0)
            {
                ScrollTo(scrollOffset.y + lines * m_Paragraphs[0].LineHeight);
            }
        }

        private void ScrollTo(float y)
        {
            scrollOffset = new Vector2(scrollOffset.x, math.clamp(y, 0f, End));
        }

        private void OnLaidOut()
        {
            if (!m_Opening)
            {
                return;
            }

            m_Opening = false;

            ScrollTo(m_OpenAt.Scroll);
            Choose(CodexLinks.Keep(Spans(), m_OpenAt.Link, View));
        }

        // By a direction or the wheel.
        private void OnScrolled()
        {
            if (m_Reading && !m_Opening)
            {
                Choose(CodexLinks.Keep(Spans(), m_Chosen, View));
            }
        }

        private void OnPointedAt(int paragraph)
        {
            int link = Array.IndexOf(m_Links, paragraph);

            if (!m_Reading || link < 0 || link == m_Chosen)
            {
                return;
            }

            Choose(link);

            LinkPointedAt?.Invoke();
        }

        private void OnClicked(int paragraph)
        {
            int link = Array.IndexOf(m_Links, paragraph);

            if (!m_Reading || link < 0)
            {
                return;
            }

            Choose(link);

            LinkClicked?.Invoke();
        }

        private void Choose(int link)
        {
            if (m_Chosen != CodexLinks.NONE)
            {
                m_Paragraphs[m_Links[m_Chosen]].SetChosen(false);
            }

            m_Chosen = link;

            if (m_Chosen != CodexLinks.NONE)
            {
                m_Paragraphs[m_Links[m_Chosen]].SetChosen(true);
            }
        }

        private CodexLinkSpan[] Spans()
        {
            CodexLinkSpan[] spans = new CodexLinkSpan[m_Links.Length];

            for (int i = 0; i < spans.Length; i++)
            {
                spans[i] = m_Paragraphs[m_Links[i]].Span;
            }

            return spans;
        }

        private CodexParagraphView Paragraph(int index)
        {
            if (index == m_Paragraphs.Count)
            {
                CodexParagraphView paragraph = new CodexParagraphView();

                paragraph.RegisterCallback<PointerEnterEvent>(_ => OnPointedAt(index));
                paragraph.RegisterCallback<ClickEvent>(_ => OnClicked(index));

                Add(paragraph);
                m_Paragraphs.Add(paragraph);
            }

            return m_Paragraphs[index];
        }

        // The links are another page's from here on, each shown unchosen.
        private void ShowFromTheTop()
        {
            m_Chosen = CodexLinks.NONE;

            for (int i = m_Shown; i < m_Paragraphs.Count; i++)
            {
                m_Paragraphs[i].Hide();
            }

            scrollOffset = Vector2.zero;
        }
    }
}
