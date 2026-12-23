namespace AoC._2026._10._2
{
    internal class Node : IRegionLocation
    {
        public NodeType Type { get; set; }
        public List<Path> ConnectedPaths { get; set; } = [];
    }
}
