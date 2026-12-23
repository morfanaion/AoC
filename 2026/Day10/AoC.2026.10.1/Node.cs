namespace AoC._2026._10._1
{
    internal class Node : IRegionLocation
    {
        public NodeType Type { get; set; }
        public List<Path> ConnectedPaths { get; set; } = [];
    }
}
