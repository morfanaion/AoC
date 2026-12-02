using AoC._2026_02_1;

Console.WriteLine(
    File
    .ReadAllText("input.txt")
    .Select(CharToWaypoint)
    .Aggregate<Waypoint, (Waypoint previous, int distance)>(
          new(Waypoint.Red, 0)
        , (current, waypoint) => 
            new(waypoint, current.distance + ((waypoint + 5 - current.previous) % 6) + 1)).distance);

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

