namespace AoC._2026._12._1
{
    record BoundaryDoor(char Side, int X, int Y, int Offset);

    internal class Room
    {
        public required char Id { get; set; }

        public required char[][] Mundane { get; set; }
        public required char[][] Recursive { get; set; }

        public Dictionary<string, long> LastLevelCosts { get; set; } = new Dictionary<string, long>();
        public Dictionary<string, long> CurrentLevelCosts { get; set; } = new Dictionary<string, long>();
    }
}
