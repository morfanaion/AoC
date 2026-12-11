namespace AoC._2026._10._2
{
    internal class Region
    {
        public List<Node> Robots { get; set; } = [];
        public List<(int y, int x)> RobotPositions { get; set; } = [];
        public Dictionary<Node, Node> SheltersByRobot { get; set; } = [];

        public IRegionLocation[][] TheGrid { get; set; } = [];
        public long GetTotalInstructions()
        {
            return 0;
        }
    }
}
