namespace AoC._2026._06._2
{
    internal class Light
    {
        public int Id { get; set; }
        public List<int> UnconnectedLightIds { get; } = new List<int>();
        public Light? Top { get; set; }
        public Light? Bottom { get; set; }
        public Light? Left { get; set; }
        public Light? Right { get; set; }
    }
}
