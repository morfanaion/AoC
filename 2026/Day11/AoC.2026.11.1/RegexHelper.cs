using System.Text.RegularExpressions;

namespace AoC._2026._11._1
{
    internal static partial class RegexHelper
    {
        [GeneratedRegex("acc = acc \\+ (?<increment>-?\\d*)( if acc (?<comparer>\\>|\\<) (?<compareValue>-?\\d*))?")]
        public static partial Regex IncrementerRegex();

        [GeneratedRegex("acc = (?<decrement>-?\\d*) - acc( if acc (?<comparer>\\>|\\<) (?<compareValue>-?\\d*))?")]
        public static partial Regex DecrementerRegex();
    }
}
