using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Writes a tutorial database as the file a player reads (<see cref="TutorialFile" />), each tutorial's scenario as the
    /// save file it makes, and says what stops one being written: a name, a key or a menu that would be found missing only as
    /// the tutorial played.
    /// </summary>
    internal static class TutorialExport
    {
        /// <summary>What stops the database being exported in this project.</summary>
        internal static string[] ProjectProblems(TutorialDatabaseAsset database)
        {
            return Problems(database, TutorialNamesHeld.FindInProject());
        }

        /// <summary>What stops the database being exported, what it names checked against <paramref name="held" />; empty when nothing does.</summary>
        internal static string[] Problems(TutorialDatabaseAsset database, TutorialNamesHeld held)
        {
            List<string>                 problems  = new List<string>();
            IReadOnlyList<TutorialEntry> tutorials = database.Tutorials;

            for (int i = 0; i < tutorials.Count; i++)
            {
                TutorialEntry tutorial = tutorials[i];

                if (AddNameProblem(problems, tutorials, i))
                {
                    continue;
                }

                AddMenuProblems(problems, tutorial, held);
                AddCodexProblem(problems, tutorials, i, held);
                AddSaveProblem(problems, tutorial, held);
                AddSheetProblems(problems, tutorial, held);
                AddStepProblems(problems, tutorial, held);
            }

            return problems.ToArray();
        }

        /// <summary>What stops the one tutorial being played as it is, before it is finished: no steps is nothing wrong yet.</summary>
        internal static string[] ProblemsPlaying(IReadOnlyList<TutorialEntry> tutorials, int index, TutorialNamesHeld held)
        {
            List<string>  problems = new List<string>();
            TutorialEntry tutorial = tutorials[index];

            AddNameProblem(problems, tutorials, index);
            AddMenuProblems(problems, tutorial, held);
            AddSaveProblem(problems, tutorial, held);
            AddSheetProblems(problems, tutorial, held);

            if (tutorial.Steps.Count > 0)
            {
                AddStepProblems(problems, tutorial, held);
            }

            return problems.ToArray();
        }

        /// <summary>The file the project's scenarios make of the database.</summary>
        internal static byte[] ProjectFile(TutorialDatabaseAsset database)
        {
            return Write(database, new DeclaredMenuNames(), new ScenarioLibrary());
        }

        /// <summary>The database as a player reads it, the same bytes each time while nothing in it changes.</summary>
        internal static byte[] Write(TutorialDatabaseAsset database, IMenuNames menus, IScenarioLibrary scenarios)
        {
            byte[] description = Describe(database, menus, scenarios);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write(TutorialFile.VERSION);
            writer.Write(description.Length);
            writer.Write(description);
            writer.Flush();

            return stream.ToArray();
        }

        private static bool AddNameProblem(List<string> problems, IReadOnlyList<TutorialEntry> tutorials, int index)
        {
            string name = tutorials[index].Name;

            if (string.IsNullOrEmpty(name))
            {
                problems.Add($"Tutorial {index} has no name");

                return true;
            }

            if (IndexOf(tutorials, name) == index)
            {
                return false;
            }

            problems.Add($"{name} is the name of more than one tutorial");

            return true;
        }

        private static void AddMenuProblems(List<string> problems, TutorialEntry tutorial, TutorialNamesHeld held)
        {
            if (string.IsNullOrEmpty(tutorial.Menu))
            {
                problems.Add($"{tutorial.Name} has no menu to open");
                return;
            }

            if (!held.Menus.TryGetArgument(tutorial.Menu, out MenuArgumentType opensOn))
            {
                problems.Add($"{tutorial.Name} opens the menu {tutorial.Menu}, which no menu declares");
                return;
            }

            if (TutorialMenus.IsRefused(tutorial.Menu))
            {
                problems.Add($"{tutorial.Name} opens {tutorial.Menu}, which writes the game's files or leaves the menus, so no tutorial can");
                return;
            }

            AddArgumentProblem(problems, tutorial, opensOn, held);
        }

        private static void AddArgumentProblem(List<string> problems, TutorialEntry tutorial, MenuArgumentType opensOn, TutorialNamesHeld held)
        {
            // One left from another menu is hidden, and written as nothing.
            if (opensOn == MenuArgumentType.None)
            {
                return;
            }

            bool given = !string.IsNullOrEmpty(tutorial.OpenedOn);

            if (opensOn == MenuArgumentType.PartyCount)
            {
                if (given && !TryReadNumber(tutorial.OpenedOn, out _))
                {
                    problems.Add($"{tutorial.Name} opens {tutorial.Menu}, which is opened on how many parties it shows, not {tutorial.OpenedOn}");
                }
            }
            else if (opensOn == MenuArgumentType.Number)
            {
                if (!TryReadNumber(tutorial.OpenedOn, out _))
                {
                    problems.Add($"{tutorial.Name} opens {tutorial.Menu}, which is opened on a number, and gives it none");
                }
            }
            else if (given && !held.CanBeOpenedOn(opensOn, tutorial.OpenedOn))
            {
                problems.Add($"{tutorial.Name} opens {tutorial.Menu} on {tutorial.OpenedOn}, which the project does not have");
            }
            else if (!given && opensOn != MenuArgumentType.CodexEntry)
            {
                problems.Add($"{tutorial.Name} opens {tutorial.Menu} on nothing, where it needs a {opensOn.ToString().ToLowerInvariant()}");
            }
        }

        private static void AddCodexProblem(List<string> problems, IReadOnlyList<TutorialEntry> tutorials, int index, TutorialNamesHeld held)
        {
            TutorialEntry tutorial = tutorials[index];

            if (string.IsNullOrEmpty(tutorial.CodexEntry))
            {
                return;
            }

            if (!TutorialNamesHeld.Holds(held.CodexEntries, tutorial.CodexEntry))
            {
                problems.Add($"{tutorial.Name} belongs to the codex entry {tutorial.CodexEntry}, which the codex does not have");
                return;
            }

            for (int i = 0; i < index; i++)
            {
                if (tutorials[i].CodexEntry == tutorial.CodexEntry)
                {
                    problems.Add($"{tutorial.Name} belongs to the codex entry {tutorial.CodexEntry}, as {tutorials[i].Name} does, and a page offers one tutorial");
                    return;
                }
            }
        }

        private static void AddSaveProblem(List<string> problems, TutorialEntry tutorial, TutorialNamesHeld held)
        {
            if (string.IsNullOrEmpty(tutorial.Save))
            {
                problems.Add($"{tutorial.Name} has no save to play on: make a scenario, with the party and whatever else it shows, and pick it");
            }
            else if (!TutorialNamesHeld.Holds(held.Scenarios, tutorial.Save))
            {
                problems.Add($"{tutorial.Name} plays on the scenario {tutorial.Save}, which the project does not have, or which has no variable map");
            }
        }

        private static void AddSheetProblems(List<string> problems, TutorialEntry tutorial, TutorialNamesHeld held)
        {
            for (int i = 0; i < tutorial.Sheets.Count; i++)
            {
                if (!held.HasSheet(tutorial.Sheets[i]))
                {
                    problems.Add($"{tutorial.Name} lists the sheet '{tutorial.Sheets[i]}', which the project does not have");
                }
            }
        }

        private static void AddStepProblems(List<string> problems, TutorialEntry tutorial, TutorialNamesHeld held)
        {
            if (tutorial.Steps.Count == 0)
            {
                problems.Add($"{tutorial.Name} has no steps");
            }

            for (int i = 0; i < tutorial.Steps.Count; i++)
            {
                TutorialStepEntry step  = tutorial.Steps[i];
                string            where = $"{tutorial.Name}'s step {i + 1}";

                switch (step.Kind)
                {
                    case TutorialStepKind.Words:
                        AddWordsProblems(problems, where, step.Text, tutorial.Sheets, held);
                        break;

                    case TutorialStepKind.GoTo:
                        AddGoToProblem(problems, where, step.GoTo, held.Cursor);
                        break;

                    case TutorialStepKind.Press:
                        AddPressProblems(problems, where, step, held.Buttons);
                        break;

                    case TutorialStepKind.Wait:
                        if (step.Seconds <= 0f)
                        {
                            problems.Add($"{where} waits for no time");
                        }

                        break;
                }
            }
        }

        private static void AddWordsProblems(List<string> problems, string where, string key, IReadOnlyList<string> sheets, TutorialNamesHeld held)
        {
            if (string.IsNullOrEmpty(key))
            {
                problems.Add($"{where} has no words to show");
                return;
            }

            if (!held.Texts.Holds(key))
            {
                problems.Add($"{where} shows [{key}], which no sheet has");
                return;
            }

            string[] found = held.Texts.MessageProblems(key);
            string[] shown = held.Texts.KeysShown(key);

            for (int i = 0; i < found.Length; i++)
            {
                problems.Add($"{where} shows [{key}], whose text in {found[i]}");
            }

            AddSheetNeeded(problems, $"{where} shows [{key}]", key, sheets);

            for (int i = 0; i < shown.Length; i++)
            {
                AddSheetNeeded(problems, $"{where} shows [{key}], whose text names [{shown[i]}]", shown[i], sheets);
            }
        }

        private static void AddSheetNeeded(List<string> problems, string what, string key, IReadOnlyList<string> sheets)
        {
            int    slash = key.IndexOf('/');
            string sheet = slash < 0 ? key : key.Substring(0, slash);

            if (!TutorialNamesHeld.Holds(sheets, sheet))
            {
                problems.Add($"{what}: add the sheet {sheet} to the tutorial's, so it is loaded");
            }
        }

        private static void AddGoToProblem(List<string> problems, string where, string name, CursorNames cursor)
        {
            if (string.IsNullOrEmpty(name))
            {
                problems.Add($"{where} goes to nothing");
            }
            else if (!cursor.Holds(name))
            {
                problems.Add($"{where} goes to {name}, which is no menu's entry, nor a member, an item, a letter or anything else the menus list");
            }
            else if (cursor.IsRefused(name))
            {
                problems.Add($"{where} goes to {name}, an entry opening a menu that writes the game's files or leaves the menus, which no tutorial can");
            }
            else if (cursor.IsShared(name))
            {
                problems.Add($"{where} goes to {name}, which two entries of one layout go by: give one a name of its own in the UI Builder");
            }
        }

        private static void AddPressProblems(List<string> problems, string where, TutorialStepEntry step, IReadOnlyList<string> buttons)
        {
            if (!TutorialNamesHeld.Holds(buttons, step.Button))
            {
                problems.Add(string.IsNullOrEmpty(step.Button) ? $"{where} presses no button" : $"{where} presses {step.Button}, which no menu reads");
            }

            if (step.Times < 1 || step.Times > ushort.MaxValue)
            {
                problems.Add($"{where} presses its button {step.Times} times");
            }
        }

        // Everything the file holds: two files with the same description were written from the same database.
        private static byte[] Describe(TutorialDatabaseAsset database, IMenuNames menus, IScenarioLibrary scenarios)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write(database.TimeBetweenPresses);
            writer.Write((ushort)database.Tutorials.Count);

            for (int i = 0; i < database.Tutorials.Count; i++)
            {
                WriteTutorial(writer, database.Tutorials[i], menus, scenarios);
            }

            writer.Flush();

            return stream.ToArray();
        }

        private static void WriteTutorial(BinaryWriter writer, TutorialEntry tutorial, IMenuNames menus, IScenarioLibrary scenarios)
        {
            bool   saved = scenarios.TryWriteSave(tutorial.Save, out byte[] save);
            byte[] bytes = saved ? save : Array.Empty<byte>();

            writer.Write(HashOf(tutorial.Name));
            writer.Write(HashOf(tutorial.Menu));
            writer.Write(ArgumentOf(tutorial, menus));
            writer.Write(HashOf(tutorial.CodexEntry));
            writer.Write(bytes.Length);
            writer.Write(bytes);

            writer.Write((ushort)tutorial.Sheets.Count);

            for (int i = 0; i < tutorial.Sheets.Count; i++)
            {
                writer.Write(HashOf(tutorial.Sheets[i]));
            }

            writer.Write((ushort)tutorial.Steps.Count);

            for (int i = 0; i < tutorial.Steps.Count; i++)
            {
                WriteStep(writer, tutorial.Steps[i]);
            }
        }

        private static void WriteStep(BinaryWriter writer, TutorialStepEntry step)
        {
            writer.Write((byte)step.Kind);

            switch (step.Kind)
            {
                case TutorialStepKind.Words:
                    writer.Write(HashOf(step.Text));
                    writer.Write(step.Position.x);
                    writer.Write(step.Position.y);
                    writer.Write((byte)step.Style);
                    break;

                case TutorialStepKind.GoTo:
                    writer.Write(HashOf(step.GoTo));
                    break;

                case TutorialStepKind.Press:
                    writer.Write(HashOf(step.Button));
                    writer.Write((ushort)step.Times);
                    break;

                case TutorialStepKind.Wait:
                    writer.Write(step.Seconds);
                    break;
            }
        }

        private static ulong ArgumentOf(TutorialEntry tutorial, IMenuNames menus)
        {
            menus.TryGetArgument(tutorial.Menu, out MenuArgumentType opensOn);

            switch (opensOn)
            {
                case MenuArgumentType.None:
                    return 0;

                case MenuArgumentType.Number:
                case MenuArgumentType.PartyCount:
                    TryReadNumber(tutorial.OpenedOn, out ulong number);
                    return number;

                default:
                    return HashOf(tutorial.OpenedOn);
            }
        }

        private static bool TryReadNumber(string text, out ulong number)
        {
            return ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number);
        }

        private static ulong HashOf(string name) => string.IsNullOrEmpty(name) ? 0UL : Fnv1a64.Hash(name);

        private static int IndexOf(IReadOnlyList<TutorialEntry> tutorials, string name)
        {
            for (int i = 0; i < tutorials.Count; i++)
            {
                if (tutorials[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
