using AoC._2026._06._1;

Dictionary<int, Light> lights = new Dictionary<int, Light>();
foreach (string lightDefinition in File.ReadAllLines("input.txt"))
{
    string[] parts = lightDefinition.Split("-");
    int Id = int.Parse(parts[0]);
    if(!lights.TryGetValue(Id, out Light? light))
    {
        light = new Light() { Id = Id };
        lights[Id] = light;
    }
    int[] connectedIds = parts[1].Split(",").Select(int.Parse).ToArray();
    foreach(int connectedId in connectedIds)
    {
        if (!lights.TryGetValue(connectedId, out Light? connectedLight))
        {
            connectedLight = new Light() { Id = connectedId };
            lights[connectedId] = connectedLight;
        }
        light.UnconnectedLightIds.Add(connectedId);
        connectedLight.UnconnectedLightIds.Add(Id);
    }
}

int numCornerLights = 0;
int numEdgeLights = 0;
int numInteriorLights = 0;
foreach (IGrouping<int, Light> group in lights.Values.GroupBy(l => l.UnconnectedLightIds.Count).OrderBy(g => g.Key))
{
    switch(group.Key)
    {
        case 2:
            numCornerLights += group.Count();
            break;
        case 3:
            numEdgeLights += group.Count();
            break;
        case 4:
            numInteriorLights += group.Count();
            break;
    }
}
int puzzleWidth = 0;
int puzzleHeight = 0;
for (int numHorizontalLightsOnEdge = 1; numHorizontalLightsOnEdge < numEdgeLights / 2; numHorizontalLightsOnEdge++)
{
    int numVerticalLightsOnEdge = (numEdgeLights / 2) - numHorizontalLightsOnEdge;
    if (numHorizontalLightsOnEdge * numVerticalLightsOnEdge == numInteriorLights)
    {
        puzzleWidth = numHorizontalLightsOnEdge + 2;
        puzzleHeight = numVerticalLightsOnEdge + 2;
        break;
    }
}
Light?[,] puzzle = new Light?[puzzleWidth, puzzleHeight];
puzzle[0,0] = lights.Values.First(l => l.UnconnectedLightIds.Count == 2);
puzzle[0,1] = lights.Values.First(l => l.UnconnectedLightIds.Count == 3 && l.UnconnectedLightIds.Contains(puzzle[0, 0]!.Id));
puzzle[0,0]!.Bottom = puzzle[0, 1];
puzzle[0, 1]!.Top = puzzle[0, 1];
puzzle[0,0]!.UnconnectedLightIds.Remove(puzzle[0, 1]!.Id);
puzzle[0, 1]!.UnconnectedLightIds.Remove(puzzle[0, 0]!.Id);
for (int x = 1; x < puzzleWidth; x++)
{
    Light nextTopEdgePiece = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x -1, 0]!.Id));
    Light nextSecondRowPiece = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x - 1, 1]!.Id) && l.UnconnectedLightIds.Contains(nextTopEdgePiece!.Id));
    puzzle[x, 0] = nextSecondRowPiece.Top = nextTopEdgePiece;
    puzzle[x, 1] = nextTopEdgePiece.Bottom = nextSecondRowPiece;
    puzzle[x, 0]!.Left = puzzle[x - 1, 0];
    puzzle[x -1, 0]!.Right = puzzle[x, 0];
    puzzle[x,1]!.Left = puzzle[x - 1, 1];
    puzzle[x -1, 1]!.Right = puzzle[x, 1];
    nextTopEdgePiece.UnconnectedLightIds.Remove(nextSecondRowPiece.Id);
    nextTopEdgePiece.UnconnectedLightIds.Remove(puzzle[x - 1, 0]!.Id);
    nextSecondRowPiece.UnconnectedLightIds.Remove(nextTopEdgePiece.Id);
    nextSecondRowPiece.UnconnectedLightIds.Remove(puzzle[x - 1, 1]!.Id);
    puzzle[x - 1, 0]!.UnconnectedLightIds.Remove(nextTopEdgePiece.Id);
    puzzle[x - 1, 1]!.UnconnectedLightIds.Remove(nextSecondRowPiece.Id);
}
for(int y = 2; y < puzzleHeight; y++)
{
    Light previousRowLight = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[0, y - 1]!.Id));
    puzzle[0, y] = previousRowLight;
    previousRowLight.Top = puzzle[0, y - 1];
    puzzle[0, y -1]!.Bottom = previousRowLight;
    previousRowLight.UnconnectedLightIds.Remove(puzzle[0, y - 1]!.Id);
    puzzle[0, y - 1]!.UnconnectedLightIds.Remove(previousRowLight.Id);
    for(int x = 1; x < puzzleWidth; x++)
    {
        Light nextLight = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x, y - 1]!.Id) && l.UnconnectedLightIds.Contains(puzzle[x - 1, y]!.Id));
        puzzle[x, y] = nextLight;
        nextLight.Top = puzzle[x, y - 1];
        nextLight.Left = puzzle[x - 1, y];
        puzzle[x, y - 1]!.Bottom = nextLight;
        puzzle[x - 1, y]!.Right = nextLight;
        nextLight.UnconnectedLightIds.Remove(puzzle[x, y - 1]!.Id);
        nextLight.UnconnectedLightIds.Remove(puzzle[x - 1, y]!.Id);
        puzzle[x, y - 1]!.UnconnectedLightIds.Remove(nextLight.Id);
        puzzle[x - 1, y]!.UnconnectedLightIds.Remove(nextLight.Id);
    }
}
int middlex = puzzleWidth / 2;
int middley = puzzleHeight / 2;
Console.WriteLine(puzzle[middlex, middley]!.Id);