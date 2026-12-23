namespace AoC._2026._10._2
{
    internal class Path : IRegionLocation
    {
        public List<Node> ConnectedNodes { get; set; } = [];
        public long Length { get; set; }
        public Dictionary<(Node from, Node to), string> InstructionsToTravers { get; set; } = [];
    }
}
