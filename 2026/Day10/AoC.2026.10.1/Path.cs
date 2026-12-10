namespace AoC._2026._10._1
{
    internal class Path : IRegionLocation
    {
        public List<Node> ConnectedNodes { get; set; } = [];
        public long Length { get; set; }
    }
}
