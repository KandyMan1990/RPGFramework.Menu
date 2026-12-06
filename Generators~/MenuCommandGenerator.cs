using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RPGFramework.Menu.Generators
{
    /// <summary>
    /// Writes <c>OnCommand</c> for each class deriving <c>Menu&lt;T&gt;</c> that implements a menu command, a method
    /// marked <c>[MenuCommand]</c> on an interface: a switch on the hash of each command's name, its method's, calling
    /// the method, handed the chosen entry's place when it takes one.
    /// </summary>
    [Generator(LanguageNames.CSharp)]
    public sealed class MenuCommandGenerator : IIncrementalGenerator
    {
        private const string ATTRIBUTE = "RPGFramework.Menu.MenuCommandAttribute";
        private const string MENU      = "RPGFramework.Menu.SubMenus.Menu`1";
        private const string HOOK      = "OnCommand";
        private const string CATEGORY  = "RPGFramework.Menu";

        private static readonly DiagnosticDescriptor m_NotPartial = new DiagnosticDescriptor(
            "RPGMENU001",
            "A menu with commands is partial",
            "'{0}' must be declared partial, as its menu's commands are written into it",
            CATEGORY, DiagnosticSeverity.Error, true);

        private static readonly DiagnosticDescriptor m_BadSignature = new DiagnosticDescriptor(
            "RPGMENU002",
            "A menu command takes nothing or the entry's place",
            "The menu command '{0}' must return void and take nothing, or one int: the chosen entry's place among its menu's entries",
            CATEGORY, DiagnosticSeverity.Error, true);

        private static readonly DiagnosticDescriptor m_HandWritten = new DiagnosticDescriptor(
            "RPGMENU003",
            "A menu's OnCommand is generated",
            "'{0}' writes OnCommand itself: declare each command as a [MenuCommand] method on the menu's interface, and OnCommand is written from them",
            CATEGORY, DiagnosticSeverity.Error, true);

        private static readonly DiagnosticDescriptor m_SharedName = new DiagnosticDescriptor(
            "RPGMENU004",
            "Each menu command has a name of its own",
            "'{0}' implements two menu commands named '{1}': an entry names its command by name, so each needs its own",
            CATEGORY, DiagnosticSeverity.Error, true);

        private static readonly DiagnosticDescriptor m_NotOnInterface = new DiagnosticDescriptor(
            "RPGMENU005",
            "A menu command is declared on its menu's interface",
            "'{0}' is marked [MenuCommand] but is not on an interface: declare it on the menu's interface",
            CATEGORY, DiagnosticSeverity.Error, true);

        void IIncrementalGenerator.Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<MenuOutput> menus = context.SyntaxProvider
                                                                 .CreateSyntaxProvider(IsClassWithBases, ToMenuOutput)
                                                                 .Where(output => output != null);

            context.RegisterSourceOutput(menus.Collect(), Write);

            IncrementalValuesProvider<Diagnostic> declarations = context.SyntaxProvider
                                                                        .ForAttributeWithMetadataName(ATTRIBUTE, IsMethod, ToDeclarationProblem)
                                                                        .Where(problem => problem != null);

            context.RegisterSourceOutput(declarations, Report);
        }

        private static bool IsClassWithBases(SyntaxNode node, CancellationToken cancellation)
        {
            return (node as ClassDeclarationSyntax)?.BaseList != null;
        }

        private static bool IsMethod(SyntaxNode node, CancellationToken cancellation)
        {
            return node as MethodDeclarationSyntax != null;
        }

        private static Diagnostic ToDeclarationProblem(GeneratorAttributeSyntaxContext context, CancellationToken cancellation)
        {
            IMethodSymbol method   = context.TargetSymbol as IMethodSymbol;
            Location      location = context.TargetNode.GetLocation();

            if (method == null)
            {
                return null;
            }

            if (method.ContainingType.TypeKind != TypeKind.Interface)
            {
                return Diagnostic.Create(m_NotOnInterface, location, method.Name);
            }

            return IsCallable(method) ? null : Diagnostic.Create(m_BadSignature, location, method.Name);
        }

        private static MenuOutput ToMenuOutput(GeneratorSyntaxContext context, CancellationToken cancellation)
        {
            INamedTypeSymbol type      = context.SemanticModel.GetDeclaredSymbol(context.Node, cancellation) as INamedTypeSymbol;
            Compilation      compiled  = context.SemanticModel.Compilation;
            INamedTypeSymbol attribute = compiled.GetTypeByMetadataName(ATTRIBUTE);
            INamedTypeSymbol menu      = compiled.GetTypeByMetadataName(MENU);

            if (type == null || attribute == null || menu == null || !Derives(type, menu))
            {
                return null;
            }

            string           hintName    = HintName(type);
            List<Diagnostic> diagnostics = new List<Diagnostic>();
            ImmutableArray<ISymbol> hooks = type.GetMembers(HOOK);

            for (int i = 0; i < hooks.Length; i++)
            {
                diagnostics.Add(Diagnostic.Create(m_HandWritten, hooks[i].Locations[0], type.Name));
            }

            List<Command> commands = FindCommands(type, attribute, diagnostics);

            if (commands.Count == 0 || diagnostics.Count > 0)
            {
                return diagnostics.Count == 0 ? null : new MenuOutput(hintName, null, diagnostics.ToArray());
            }

            for (INamedTypeSymbol outer = type; outer != null; outer = outer.ContainingType)
            {
                if (!IsPartial(outer, cancellation))
                {
                    diagnostics.Add(Diagnostic.Create(m_NotPartial, outer.Locations[0], outer.Name));
                }
            }

            if (diagnostics.Count > 0)
            {
                return new MenuOutput(hintName, null, diagnostics.ToArray());
            }

            return new MenuOutput(hintName, Source(type, commands), Array.Empty<Diagnostic>());
        }

        // Every command the class implements, through any interface, in the order each interface declares them. A command
        // that cannot be called is left out, as its own assembly reports it where it is declared.
        private static List<Command> FindCommands(INamedTypeSymbol type, INamedTypeSymbol attribute, List<Diagnostic> diagnostics)
        {
            List<Command>                  commands   = new List<Command>();
            ImmutableArray<INamedTypeSymbol> interfaces = type.AllInterfaces;

            for (int i = 0; i < interfaces.Length; i++)
            {
                ImmutableArray<ISymbol> members = interfaces[i].GetMembers();

                for (int j = 0; j < members.Length; j++)
                {
                    IMethodSymbol method = members[j] as IMethodSymbol;

                    if (method == null || !IsMarked(method, attribute) || !IsCallable(method))
                    {
                        continue;
                    }

                    if (commands.Exists(command => command.Name == method.Name))
                    {
                        diagnostics.Add(Diagnostic.Create(m_SharedName, type.Locations[0], type.Name, method.Name));
                        continue;
                    }

                    commands.Add(new Command(interfaces[i], method.Name, method.Parameters.Length == 1));
                }
            }

            return commands;
        }

        private static bool IsMarked(IMethodSymbol method, INamedTypeSymbol attribute)
        {
            ImmutableArray<AttributeData> attributes = method.GetAttributes();

            for (int i = 0; i < attributes.Length; i++)
            {
                if (SymbolEqualityComparer.Default.Equals(attributes[i].AttributeClass, attribute))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsCallable(IMethodSymbol method)
        {
            if (!method.ReturnsVoid || method.IsStatic || method.IsGenericMethod)
            {
                return false;
            }

            if (method.Parameters.Length == 0)
            {
                return true;
            }

            IParameterSymbol entry = method.Parameters.Length == 1 ? method.Parameters[0] : null;

            return entry != null && entry.RefKind == RefKind.None && !entry.IsParams && entry.Type.SpecialType == SpecialType.System_Int32;
        }

        private static bool Derives(INamedTypeSymbol type, INamedTypeSymbol menu)
        {
            for (INamedTypeSymbol baseType = type.BaseType; baseType != null; baseType = baseType.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(baseType.OriginalDefinition, menu))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsPartial(INamedTypeSymbol type, CancellationToken cancellation)
        {
            ImmutableArray<SyntaxReference> declarations = type.DeclaringSyntaxReferences;

            for (int i = 0; i < declarations.Length; i++)
            {
                TypeDeclarationSyntax declaration = declarations[i].GetSyntax(cancellation) as TypeDeclarationSyntax;

                if (declaration == null || !declaration.Modifiers.Any(SyntaxKind.PartialKeyword))
                {
                    return false;
                }
            }

            return declarations.Length > 0;
        }

        private static string HintName(INamedTypeSymbol type)
        {
            StringBuilder name = new StringBuilder(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", string.Empty));

            for (int i = 0; i < name.Length; i++)
            {
                if (!char.IsLetterOrDigit(name[i]) && name[i] != '.' && name[i] != '_')
                {
                    name[i] = '_';
                }
            }

            return name.Append(".MenuCommands.g.cs").ToString();
        }

        private static string Source(INamedTypeSymbol type, List<Command> commands)
        {
            List<INamedTypeSymbol> types = new List<INamedTypeSymbol>();

            for (INamedTypeSymbol outer = type; outer != null; outer = outer.ContainingType)
            {
                types.Insert(0, outer);
            }

            StringBuilder source = new StringBuilder();
            string        indent = string.Empty;

            source.Append("// <auto-generated/>\n");
            source.Append("// Written by RPGFramework.Menu.Generators from the [MenuCommand] methods of the menu's interfaces.\n");
            source.Append("#nullable disable\n\n");

            if (!type.ContainingNamespace.IsGlobalNamespace)
            {
                source.Append("namespace ").Append(type.ContainingNamespace.ToDisplayString()).Append("\n{\n");
                indent = "    ";
            }

            for (int i = 0; i < types.Count; i++)
            {
                source.Append(indent).Append("partial ").Append(Keyword(types[i])).Append(' ').Append(Identifier(types[i].Name));
                AppendTypeParameters(source, types[i]);
                source.Append('\n').Append(indent).Append("{\n");
                indent += "    ";
            }

            AppendOnCommand(source, indent, commands);

            for (int i = 0; i < types.Count; i++)
            {
                indent = indent.Substring(4);
                source.Append(indent).Append("}\n");
            }

            if (!type.ContainingNamespace.IsGlobalNamespace)
            {
                source.Append("}\n");
            }

            return source.ToString();
        }

        private static void AppendOnCommand(StringBuilder source, string indent, List<Command> commands)
        {
            List<INamedTypeSymbol> interfaces = new List<INamedTypeSymbol>();
            List<string>           locals     = new List<string>();

            for (int i = 0; i < commands.Count; i++)
            {
                if (!interfaces.Exists(known => SymbolEqualityComparer.Default.Equals(known, commands[i].Interface)))
                {
                    interfaces.Add(commands[i].Interface);
                    locals.Add(LocalName(commands[i].Interface, locals));
                }
            }

            source.Append(indent).Append("protected override void ").Append(HOOK).Append("(ulong command, int entry)\n");
            source.Append(indent).Append("{\n");

            for (int i = 0; i < interfaces.Count; i++)
            {
                source.Append(indent).Append("    ").Append(interfaces[i].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))
                      .Append(' ').Append(locals[i]).Append(" = this;\n");
            }

            source.Append('\n').Append(indent).Append("    switch (command)\n");
            source.Append(indent).Append("    {\n");

            for (int i = 0; i < commands.Count; i++)
            {
                int local = interfaces.FindIndex(known => SymbolEqualityComparer.Default.Equals(known, commands[i].Interface));

                source.Append(indent).Append("        case 0x").Append(Hash(commands[i].Name).ToString("X16", CultureInfo.InvariantCulture))
                      .Append("UL: // ").Append(commands[i].Name).Append('\n');
                source.Append(indent).Append("            ").Append(locals[local]).Append('.').Append(Identifier(commands[i].Name))
                      .Append(commands[i].TakesEntry ? "(entry);\n" : "();\n");
                source.Append(indent).Append("            return;\n");
            }

            source.Append(indent).Append("    }\n");
            source.Append(indent).Append("}\n");
        }

        // The interface's name without its I, as a local: IItemMenu's is itemMenu. One taken, or a keyword, gets a number.
        private static string LocalName(INamedTypeSymbol type, List<string> taken)
        {
            string name = type.Name;

            if (name.Length > 1 && name[0] == 'I' && char.IsUpper(name[1]))
            {
                name = name.Substring(1);
            }

            name = char.ToLowerInvariant(name[0]) + name.Substring(1);

            string local = name;

            for (int n = 2; local == "command" || local == "entry" || taken.Contains(local) || IsKeyword(local); n++)
            {
                local = name + n.ToString(CultureInfo.InvariantCulture);
            }

            return local;
        }

        private static string Keyword(INamedTypeSymbol type)
        {
            if (type.IsRecord)
            {
                return type.TypeKind == TypeKind.Struct ? "record struct" : "record";
            }

            return type.TypeKind == TypeKind.Struct ? "struct" : "class";
        }

        private static void AppendTypeParameters(StringBuilder source, INamedTypeSymbol type)
        {
            if (type.TypeParameters.Length == 0)
            {
                return;
            }

            source.Append('<');

            for (int i = 0; i < type.TypeParameters.Length; i++)
            {
                source.Append(i == 0 ? string.Empty : ", ").Append(Identifier(type.TypeParameters[i].Name));
            }

            source.Append('>');
        }

        private static string Identifier(string name)
        {
            return IsKeyword(name) ? "@" + name : name;
        }

        private static bool IsKeyword(string name)
        {
            return SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None;
        }

        // FNV-1a, 64-bit, over the name's UTF-8: the framework's Fnv1a64.Hash, which never changes, as a generator cannot
        // load a Unity assembly. verify.sh checks every case against it.
        private static ulong Hash(string name)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(name);
            ulong  hash  = 14695981039346656037UL;

            for (int i = 0; i < bytes.Length; i++)
            {
                hash ^= bytes[i];
                hash *= 1099511628211UL;
            }

            return hash;
        }

        private static void Write(SourceProductionContext context, ImmutableArray<MenuOutput> outputs)
        {
            HashSet<string> written = new HashSet<string>();

            for (int i = 0; i < outputs.Length; i++)
            {
                MenuOutput output = outputs[i];

                // A class declared in several parts is found once for each with a base list.
                if (!written.Add(output.HintName))
                {
                    continue;
                }

                for (int j = 0; j < output.Diagnostics.Length; j++)
                {
                    context.ReportDiagnostic(output.Diagnostics[j]);
                }

                if (output.Source != null)
                {
                    context.AddSource(output.HintName, output.Source);
                }
            }
        }

        private static void Report(SourceProductionContext context, Diagnostic problem)
        {
            context.ReportDiagnostic(problem);
        }

        private sealed class Command
        {
            internal readonly INamedTypeSymbol Interface;
            internal readonly string           Name;
            internal readonly bool             TakesEntry;

            internal Command(INamedTypeSymbol @interface, string name, bool takesEntry)
            {
                Interface  = @interface;
                Name       = name;
                TakesEntry = takesEntry;
            }
        }

        // What one class gets, compared by value so an edit that changes nothing of it writes nothing again.
        private sealed class MenuOutput : IEquatable<MenuOutput>
        {
            internal readonly string       HintName;
            internal readonly string       Source;
            internal readonly Diagnostic[] Diagnostics;

            internal MenuOutput(string hintName, string source, Diagnostic[] diagnostics)
            {
                HintName    = hintName;
                Source      = source;
                Diagnostics = diagnostics;
            }

            bool IEquatable<MenuOutput>.Equals(MenuOutput other)
            {
                return SameAs(other);
            }

            public override bool Equals(object obj)
            {
                return SameAs(obj as MenuOutput);
            }

            public override int GetHashCode()
            {
                return HintName.GetHashCode() ^ (Source ?? string.Empty).GetHashCode();
            }

            private bool SameAs(MenuOutput other)
            {
                if (other == null || HintName != other.HintName || Source != other.Source || Diagnostics.Length != other.Diagnostics.Length)
                {
                    return false;
                }

                for (int i = 0; i < Diagnostics.Length; i++)
                {
                    if (!Diagnostics[i].Equals(other.Diagnostics[i]))
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }
}
