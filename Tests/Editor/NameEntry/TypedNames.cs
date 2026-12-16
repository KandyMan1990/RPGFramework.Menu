namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>Names of at most six letters and eighteen bytes, as the Starter's are in letters.</summary>
    internal static class TypedNames
    {
        internal const ulong CHARACTER = 7;

        internal static TypedName From(string defaultName) => new TypedName(defaultName, 6, 18);

        internal static string TextOf(TypedName name) => string.Concat(name.Letters);
    }
}
