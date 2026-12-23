using AoC._2026_02_2;

Waypoint[] preferredOrder = [Waypoint.Red, Waypoint.Violet, Waypoint.Blue, Waypoint.Green, Waypoint.Yellow, Waypoint.Orange];
Dictionary<Waypoint, int> waypointCounts = File.ReadAllText("input.txt").Select(CharToWaypoint).GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
Console.WriteLine(
    preferredOrder
        .Aggregate<Waypoint, (Waypoint previous, int distance)>(
              new(Waypoint.Red, 0)
            , (current, waypoint) => 
                waypointCounts.TryGetValue(waypoint, out int count) && count > 0 
                    ? new(waypoint, current.distance + ((waypoint + 5 - current.previous) % 6) + 1 + (count -1) * 6) 
                    : current)
        .distance);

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

