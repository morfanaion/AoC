namespace AoC._2026._09._2
{
    internal class DecisionPoint
    {
        public required int X { get; set; }
        public required int Y { get; set; }
        public required Queue<char> RemainingOptions { get; set; }
        public required ConnectionDirection InitialDirection { get; set; }
        public required char[] StateBeforeDecision { get; set; }
    }
}
