using System;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Display
{
    /// <summary>
    /// A computer's display of 2560 by 1440 at 60 Hz, listing three sizes, on which windows up to 1330 lines high fit, with
    /// two quality levels. What is asked of it is there at once.
    /// </summary>
    internal sealed class FakeDisplay : IDisplayService
    {
        internal const string LOW  = "Low";
        internal const string HIGH = "High";

        internal FakeDisplay()
        {
            HasWindow       = true;
            IsFullScreen    = true;
            Size            = new Vector2Int(2560, 1440);
            Room            = new Vector2Int(2560, 1330);
            DisplayRate     = 60;
            FullScreenSizes = new[] { new Vector2Int(1024, 768), new Vector2Int(1920, 1080), new Vector2Int(2560, 1440) };
            Levels          = new[] { LOW, HIGH };
        }

        internal bool         HasWindow       { get; set; }
        internal bool         IsFullScreen    { get; set; }
        internal Vector2Int   Size            { get; set; }
        internal Vector2Int   Room            { get; set; }
        internal ushort       DisplayRate     { get; set; }
        internal Vector2Int[] FullScreenSizes { get; set; }
        internal string[]     Levels          { get; set; }

        void IDisplayService.Start(ushort frameRate) => throw new NotSupportedException();

        bool IDisplayService.HasWindow => HasWindow;

        bool IDisplayService.IsFullScreen => IsFullScreen;

        Vector2Int IDisplayService.Size => Size;

        Vector2Int[] IDisplayService.GetFullScreenSizes() => FullScreenSizes;

        void IDisplayService.SetFullScreen() => throw new NotSupportedException();

        void IDisplayService.SetFullScreen(Vector2Int size) => throw new NotSupportedException();

        void IDisplayService.SetWindow(Vector2Int size) => throw new NotSupportedException();

        bool IDisplayService.Fits(Vector2Int size) => size.x <= Room.x && size.y <= Room.y;

        ushort IDisplayService.DisplayRate => DisplayRate;

        void IDisplayService.SetFrameRate(ushort rate) => throw new NotSupportedException();

        string[] IDisplayService.GetLevels() => Levels;

        string IDisplayService.Level => throw new NotSupportedException();

        void IDisplayService.SetLevel(string level) => throw new NotSupportedException();
    }
}
