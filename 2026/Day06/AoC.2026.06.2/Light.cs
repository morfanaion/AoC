namespace AoC._2026._06._2
{
    internal class Light
    {
        public int Id { get; set; }
        public List<int> TargetConnectedIds { get; } = new List<int>();
        public List<int> UnconnectedLightIds { get; } = new List<int>();
    }
}
