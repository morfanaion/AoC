using AoC._2026_02_2;
int distanceTraveled = 0;
Waypoint currentWaypoint = Waypoint.Red;
IEnumerable<Waypoint> waypoints = Rearrange(File.ReadAllText("input.txt").Select(CharToWaypoint));
foreach (Waypoint waypoint in waypoints)
{
    int distance = (waypoint - currentWaypoint);
    if (distance <= 0)
    {
        distance += 6;
    }
    distanceTraveled += distance;
    currentWaypoint = waypoint;
}
Console.WriteLine(distanceTraveled);

IEnumerable<Waypoint> Rearrange(IEnumerable<Waypoint> waypoints)
{
    Dictionary<Waypoint, int> waypointCounts = waypoints.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
    IEnumerable<Waypoint> result = Enumerable.Empty<Waypoint>();
    if(waypointCounts.TryGetValue(Waypoint.Red, out int redCount))
    {
        result = result.Concat(Enumerable.Repeat(Waypoint.Red, redCount));
    }
    if(waypointCounts.TryGetValue(Waypoint.Violet, out int violetCount))
    {
        result = result.Concat(Enumerable.Repeat(Waypoint.Violet, violetCount));
    }
    if(waypointCounts.TryGetValue(Waypoint.Blue, out int blueCount))
    {
        result = result.Concat(Enumerable.Repeat(Waypoint.Blue, blueCount));
    }
    if(waypointCounts.TryGetValue(Waypoint.Green, out int greenCount))
    {
        result = result.Concat(Enumerable.Repeat(Waypoint.Green, greenCount));
    }
    if(waypointCounts.TryGetValue(Waypoint.Yellow, out int yellowCount))
    {
        result = result.Concat(Enumerable.Repeat(Waypoint.Yellow, yellowCount));
    }
    if(waypointCounts.TryGetValue(Waypoint.Orange, out int orangeCount))
    {
        result = result.Concat(Enumerable.Repeat(Waypoint.Orange, orangeCount));
    }
    return result;
}

Waypoint CharToWaypoint(char c) => c switch
{
    'r' => Waypoint.Red,
    'o' => Waypoint.Orange,
    'y' => Waypoint.Yellow,
    'g' => Waypoint.Green,
    'b' => Waypoint.Blue,
    'v' => Waypoint.Violet,
    _ => throw new ArgumentException($"Invalid waypoint character: {c}")
};