namespace AoC._2026._10._2
{
    internal class SearchState
    {
        public string CurrentInstructionSet { get; set; } = string.Empty;
        public (int y, int x)[] RobotLocations { get; set; } = [];
        public string[] RemainingInstructionsPerRobot { get; set; } = [];
    }
}
