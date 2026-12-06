using AoC._2026._06._2;

Dictionary<int, Light> lights = new Dictionary<int, Light>();
foreach (string lightDefinition in File.ReadAllLines("input.txt"))
{
    string[] parts = lightDefinition.Split("-");
    int Id = int.Parse(parts[0]);
    if (!lights.TryGetValue(Id, out Light? light))
    {
        light = new Light() { Id = Id };
        lights[Id] = light;
    }
    int[] connectedIds = parts[1].Split(",").Select(int.Parse).ToArray();
    foreach (int connectedId in connectedIds)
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
    switch (group.Key)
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
puzzle[0, 0] = lights.Values.First(l => l.UnconnectedLightIds.Count == 2);
puzzle[0, 1] = lights.Values.First(l => l.UnconnectedLightIds.Count == 3 && l.UnconnectedLightIds.Contains(puzzle[0, 0]!.Id));
puzzle[0, 0]!.Bottom = puzzle[0, 1];
puzzle[0, 1]!.Top = puzzle[0, 1];
puzzle[0, 0]!.UnconnectedLightIds.Remove(puzzle[0, 1]!.Id);
puzzle[0, 1]!.UnconnectedLightIds.Remove(puzzle[0, 0]!.Id);
for (int x = 1; x < puzzleWidth; x++)
{
    Light nextTopEdgePiece = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x - 1, 0]!.Id));
    Light nextSecondRowPiece = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x - 1, 1]!.Id) && l.UnconnectedLightIds.Contains(nextTopEdgePiece!.Id));
    puzzle[x, 0] = nextSecondRowPiece.Top = nextTopEdgePiece;
    puzzle[x, 1] = nextTopEdgePiece.Bottom = nextSecondRowPiece;
    puzzle[x, 0]!.Left = puzzle[x - 1, 0];
    puzzle[x - 1, 0]!.Right = puzzle[x, 0];
    puzzle[x, 1]!.Left = puzzle[x - 1, 1];
    puzzle[x - 1, 1]!.Right = puzzle[x, 1];
    nextTopEdgePiece.UnconnectedLightIds.Remove(nextSecondRowPiece.Id);
    nextTopEdgePiece.UnconnectedLightIds.Remove(puzzle[x - 1, 0]!.Id);
    nextSecondRowPiece.UnconnectedLightIds.Remove(nextTopEdgePiece.Id);
    nextSecondRowPiece.UnconnectedLightIds.Remove(puzzle[x - 1, 1]!.Id);
    puzzle[x - 1, 0]!.UnconnectedLightIds.Remove(nextTopEdgePiece.Id);
    puzzle[x - 1, 1]!.UnconnectedLightIds.Remove(nextSecondRowPiece.Id);
}
for (int y = 2; y < puzzleHeight; y++)
{
    Light previousRowLight = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[0, y - 1]!.Id));
    puzzle[0, y] = previousRowLight;
    previousRowLight.Top = puzzle[0, y - 1];
    puzzle[0, y - 1]!.Bottom = previousRowLight;
    previousRowLight.UnconnectedLightIds.Remove(puzzle[0, y - 1]!.Id);
    puzzle[0, y - 1]!.UnconnectedLightIds.Remove(previousRowLight.Id);
    for (int x = 1; x < puzzleWidth; x++)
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
(int x, int y) positionLight1 = (0, 0);
(int x, int y) positionLight2 = (0, 0);
(int x, int y) positionLight3 = (0, 0);
(int x, int y) positionTargetLight = (0, 0);
(int x, int y) intendedPositionLight1 = (47, 30);
(int x, int y) intendedPositionLight2 = (29, 59);
(int x, int y) intendedPositionLight3 = (56, 35);
for (int x = 0; x < puzzleWidth; x++)
{
    for (int y = 0; y < puzzleHeight; y++)
    {
        switch(puzzle[x, y]!.Id)
        {
            case 1:
                positionLight1 = (x, y);
                break;
            case 2:
                positionLight2 = (x, y);
                break;
            case 3:
                positionLight3 = (x, y);
                break;
            default:
                if(puzzle[x, y]!.Id == 2026)
                {
                    positionTargetLight = (x, y);
                }
                break;
        }
    }
}
int xDistance1To2 = Math.Abs(positionLight1.x - positionLight2.x);
int yDistance1To2 = Math.Abs(positionLight1.y - positionLight2.y);
int xDistance1To3 = Math.Abs(positionLight1.x - positionLight3.x);
int yDistance1To3 = Math.Abs(positionLight1.y - positionLight3.y);
int xDistance2To3 = Math.Abs(positionLight2.x - positionLight3.x);
int yDistance2To3 = Math.Abs(positionLight2.y - positionLight3.y);
int xIntendedDistance1To2 = Math.Abs(intendedPositionLight1.x - intendedPositionLight2.x);
int yIntendedDistance1To2 = Math.Abs(intendedPositionLight1.y - intendedPositionLight2.y);
int xIntendedDistance1To3 = Math.Abs(intendedPositionLight1.x - intendedPositionLight3.x);
int yIntendedDistance1To3 = Math.Abs(intendedPositionLight1.y - intendedPositionLight3.y);
int xIntendedDistance2To3 = Math.Abs(intendedPositionLight2.x - intendedPositionLight3.x);
int yIntendedDistance2To3 = Math.Abs(intendedPositionLight2.y - intendedPositionLight3.y);
int scaleX = new int[] { xIntendedDistance1To2, xIntendedDistance1To3, xIntendedDistance2To3 }.Max() / new int[] { xDistance1To2, xDistance1To3, xDistance2To3 }.Max();
int scaleY = new int[] { yIntendedDistance1To2, yIntendedDistance1To3, yIntendedDistance2To3 }.Max() / new int[] { yDistance1To2, yDistance1To3, yDistance2To3 }.Max();
if(scaleX != scaleY)
{
    scaleX = new int[] { xIntendedDistance1To2, xIntendedDistance1To3, xIntendedDistance2To3 }.Max() / new int[] { yDistance1To2, yDistance1To3, yDistance2To3 }.Max();
    scaleY = new int[] { yIntendedDistance1To2, yIntendedDistance1To3, yIntendedDistance2To3 }.Max() / new int[] { xDistance1To2, xDistance1To3, xDistance2To3 }.Max();
}
int scale = scaleX;
bool xAndYReversed = !(xDistance1To2 * scale == xIntendedDistance1To2 && yDistance1To2 * scale == yIntendedDistance1To2 &&
    xDistance1To3 * scale == xIntendedDistance1To3 && yDistance1To3 * scale == yIntendedDistance1To3 &&
    xDistance2To3 * scale == xIntendedDistance2To3 && yDistance2To3 * scale == yIntendedDistance2To3);
bool xMirrored = false;
bool yMirrored = false;
if (xAndYReversed)
{
    if (intendedPositionLight1.x != intendedPositionLight2.x)
    {
        xMirrored = (positionLight1.y < positionLight2.y) != (intendedPositionLight1.x < intendedPositionLight2.x);

    }
    else if (intendedPositionLight1.x != intendedPositionLight3.x)
    {
        xMirrored = (positionLight1.y < positionLight3.y) != (intendedPositionLight1.x < intendedPositionLight3.x);
    }
    else
    {
        xMirrored = (positionLight2.y < positionLight3.y) != (intendedPositionLight2.x < intendedPositionLight3.x);
    }
    if (intendedPositionLight1.y != intendedPositionLight2.y)
    {
        yMirrored = (positionLight1.x < positionLight2.x) != (intendedPositionLight1.y < intendedPositionLight2.y);
    }
    else if (intendedPositionLight1.y != intendedPositionLight3.y)
    {
        yMirrored = (positionLight1.x < positionLight3.x) != (intendedPositionLight1.y < intendedPositionLight3.y);
    }
    else
    {
        yMirrored = (positionLight2.x < positionLight3.x) != (intendedPositionLight2.y < intendedPositionLight3.y);
    }
    int originX = xMirrored ? intendedPositionLight1.x - (puzzleHeight - 1 - positionLight1.y) * scale : intendedPositionLight1.x - positionLight1.y * scale;
    int originY = yMirrored ? intendedPositionLight1.y - (puzzleHeight - 1 - positionLight1.x) * scale : intendedPositionLight1.y - positionLight1.x * scale;
    int targetX = xMirrored ? originX + (puzzleHeight - 1 - positionTargetLight.y) * scale : originX + positionTargetLight.y * scale;
    int targetY = yMirrored ? originY + (puzzleHeight - 1 - positionTargetLight.x) * scale : originY + positionTargetLight.x * scale;
    Console.WriteLine($"Position {puzzle[positionTargetLight.x, positionTargetLight.y]!.Id} at {targetX}, {targetY}");
}
else
{
    if (intendedPositionLight1.x != intendedPositionLight2.x)
    {
        xMirrored = (positionLight1.x < positionLight2.x) != (intendedPositionLight1.x < intendedPositionLight2.x);
    }
    else if (intendedPositionLight1.x != intendedPositionLight3.x)
    {
        xMirrored = (positionLight1.x < positionLight3.x) != (intendedPositionLight1.x < intendedPositionLight3.x);
    }
    else
    {
        xMirrored = (positionLight2.x < positionLight3.x) != (intendedPositionLight2.x < intendedPositionLight3.x);
    }
    if (intendedPositionLight1.y != intendedPositionLight2.y)
    {
        yMirrored = (positionLight1.y < positionLight2.y) != (intendedPositionLight1.y < intendedPositionLight2.y);
    }
    else if (intendedPositionLight1.y != intendedPositionLight3.y)
    {
        yMirrored = (positionLight1.y < positionLight3.y) != (intendedPositionLight1.y < intendedPositionLight3.y);
    }
    else
    {
        yMirrored = (positionLight2.y < positionLight3.y) != (intendedPositionLight2.y < intendedPositionLight3.y);
    }
    int originX = xMirrored ? intendedPositionLight1.x - (puzzleWidth - 1 - positionLight1.x) * scale : intendedPositionLight1.x - positionLight1.x * scale;
    int originY = yMirrored ? intendedPositionLight1.y - (puzzleHeight - 1 - positionLight1.y) * scale : intendedPositionLight1.y - positionLight1.y * scale;
    int targetX = xMirrored ? originX + (puzzleWidth - 1 - positionTargetLight.x) * scale : originX + positionTargetLight.x * scale;
    int targetY = yMirrored ? originY + (puzzleHeight - 1 - positionTargetLight.y) * scale : originY + positionTargetLight.y * scale;
    Console.WriteLine($"Position {puzzle[positionTargetLight.x, positionTargetLight.y]!.Id} at {targetX}, {targetY}");
}
int test = 0;