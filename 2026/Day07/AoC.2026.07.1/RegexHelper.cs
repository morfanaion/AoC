using System.Text.RegularExpressions;

namespace AoC._2026._07._1
{
    internal static partial class RegexHelper
    {
        [GeneratedRegex("(?<nodename>.*) is (?<type>(at)|(between)|((?<xoperand>[+-])(?<xvalue>\\d*),(?<yoperand>[+-])(?<yvalue>\\d*))) ((?<xcoord>\\d*),(?<ycoord>\\d*)|(from (?<offsetNode>.*))|((?<firstNode>.*) and (?<secondNode>.*)))")]
        public static partial Regex GetLineRegex();
    }
}
