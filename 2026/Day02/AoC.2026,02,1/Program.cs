using AoC._2026_02_1;
int distanceTraveled = 0;
Waypoint currentWaypoint = Waypoint.Red;
foreach(Waypoint waypoint in File.ReadAllText("input.txt").Select(CharToWaypoint))
{
    int distance = (waypoint - currentWaypoint);
    if(distance <= 0)
    {
        distance += 6;
    }
    distanceTraveled += distance;
    currentWaypoint = waypoint;
}
Console.WriteLine(distanceTraveled);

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