using System.Globalization;
using RPGFramework.Localisation;

namespace RPGFramework.Menu.UI
{
    internal static class MenuFormat
    {
        private const string NUMBER = "#,0.##";

        /// <summary>The culture of the language the game is shown in, for its dates and numbers.</summary>
        internal static CultureInfo CultureOf(ILocalisationService localisation) => CultureInfo.GetCultureInfo(localisation.CurrentLanguage);

        /// <summary>A number as the language the game is shown in writes it: its thousands grouped, up to two decimals.</summary>
        internal static string Number(double value, ILocalisationService localisation) => value.ToString(NUMBER, CultureOf(localisation));
    }
}
