using System.IO;
using RPGFramework.Core.Dialogue;
using UnityEngine;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// How the Tutorial Database's export writes every one of the game's tutorials to StreamingAssets, and how a player reads
    /// them back. Little endian throughout: a version, then the description's length and the description — the time between
    /// presses, and each tutorial with its save, its sheets and its steps — from which the build check tells a stale file.
    /// </summary>
    internal static class TutorialFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Tutorials.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        internal static ITutorialDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The tutorial file was written in format {version}, where this framework reads {VERSION}. Export the tutorials again from the Tutorial Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            float                secondsBetweenPresses = reader.ReadSingle();
            TutorialDefinition[] tutorials             = new TutorialDefinition[reader.ReadUInt16()];

            for (int i = 0; i < tutorials.Length; i++)
            {
                tutorials[i] = ReadTutorial(reader);
            }

            return new TutorialDatabase(secondsBetweenPresses, tutorials);
        }

        private static TutorialDefinition ReadTutorial(BinaryReader reader)
        {
            ulong    tutorial   = reader.ReadUInt64();
            ulong    menu       = reader.ReadUInt64();
            ulong    argument   = reader.ReadUInt64();
            ulong    codexEntry = reader.ReadUInt64();
            int      saveLength = reader.ReadInt32();
            byte[]   save       = reader.ReadBytes(saveLength);
            string[] sheetNames = new string[reader.ReadUInt16()];

            for (int i = 0; i < sheetNames.Length; i++)
            {
                sheetNames[i] = reader.ReadString();
            }

            TutorialStep[] steps = new TutorialStep[reader.ReadUInt16()];

            for (int i = 0; i < steps.Length; i++)
            {
                steps[i] = ReadStep(reader);
            }

            return new TutorialDefinition(tutorial, menu, argument, codexEntry, save, sheetNames, steps);
        }

        private static TutorialStep ReadStep(BinaryReader reader)
        {
            TutorialStepKind kind = (TutorialStepKind)reader.ReadByte();

            switch (kind)
            {
                case TutorialStepKind.Words:
                    return ReadWords(reader);
                case TutorialStepKind.GoTo:
                    return TutorialStep.GoTo(reader.ReadUInt64());
                case TutorialStepKind.Press:
                    return ReadPress(reader);
                default:
                    return TutorialStep.Wait(reader.ReadSingle());
            }
        }

        private static TutorialStep ReadWords(BinaryReader reader)
        {
            ulong key = reader.ReadUInt64();
            int   x   = reader.ReadInt32();
            int   y   = reader.ReadInt32();

            return TutorialStep.Words(key, new Vector2Int(x, y), (DialogueWindowStyle)reader.ReadByte());
        }

        private static TutorialStep ReadPress(BinaryReader reader)
        {
            ulong button = reader.ReadUInt64();

            return TutorialStep.Press(button, reader.ReadUInt16());
        }
    }
}
