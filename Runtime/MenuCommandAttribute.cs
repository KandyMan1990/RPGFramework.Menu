using System;

namespace RPGFramework.Menu
{
    /// <summary>
    /// A command a menu carries out itself, a method on the interface it is bound to — <c>[MenuCommand] void Sort();</c>
    /// — named by the method, so the UI Builder offers it for an entry's <c>command</c>. The class implementing the
    /// interface is <c>partial</c>, and Menu's source generator writes its <c>OnCommand</c> from these methods.
    /// </summary>
    /// <remarks>
    /// Kept in a player build, unlike the framework's other markers: the generator reads it from Menu's interfaces as
    /// a game's assembly compiles, which a player build's metadata would otherwise lack.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Method, Inherited = false)]
    public sealed class MenuCommandAttribute : Attribute
    {
    }
}
