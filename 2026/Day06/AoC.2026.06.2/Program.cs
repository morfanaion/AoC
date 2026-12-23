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
        light.TargetConnectedIds.Add(connectedId);
        light.UnconnectedLightIds.Add(connectedId);
        connectedLight.TargetConnectedIds.Add(Id);
        connectedLight.UnconnectedLightIds.Add(Id);
    }
}

int numEdgeLights = lights.Values.Count(l => l.TargetConnectedIds.Count == 3);
int numInteriorLights = lights.Values.Count(l => l.TargetConnectedIds.Count == 4);
int puzzleWidth = 0;
int puzzleHeight = 0;
for (int numHorizontalLightsOnEdge = 1; numHorizontalLightsOnEdge <= numEdgeLights / 4; numHorizontalLightsOnEdge++)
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
puzzle[0, 0]!.UnconnectedLightIds.Remove(puzzle[0, 1]!.Id);
puzzle[0, 1]!.UnconnectedLightIds.Remove(puzzle[0, 0]!.Id);
for (int x = 1; x < puzzleWidth; x++)
{
    Light nextTopEdgePiece = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x - 1, 0]!.Id));
    Light nextSecondRowPiece = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x - 1, 1]!.Id) && l.UnconnectedLightIds.Contains(nextTopEdgePiece!.Id));
    puzzle[x, 0] = nextTopEdgePiece;
    puzzle[x, 1] = nextSecondRowPiece;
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
    previousRowLight.UnconnectedLightIds.Remove(puzzle[0, y - 1]!.Id);
    puzzle[0, y - 1]!.UnconnectedLightIds.Remove(previousRowLight.Id);
    for (int x = 1; x < puzzleWidth; x++)
    {
        Light nextLight = lights.Values.Single(l => l.UnconnectedLightIds.Contains(puzzle[x, y - 1]!.Id) && l.UnconnectedLightIds.Contains(puzzle[x - 1, y]!.Id));
        puzzle[x, y] = nextLight;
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
(int x, int y) actualDiff1To2 = (positionLight2.x - positionLight1.x, positionLight2.y - positionLight1.y);
(int x, int y) actualDiff1To3 = (positionLight3.x - positionLight1.x, positionLight3.y - positionLight1.y);
(int x, int y) intendedDiff1To2 = (intendedPositionLight2.x - intendedPositionLight1.x, intendedPositionLight2.y - intendedPositionLight1.y);
(int x, int y) intendedDiff1To3 = (intendedPositionLight3.x - intendedPositionLight1.x, intendedPositionLight3.y - intendedPositionLight1.y);

foreach(TransformationStrategy transformationStrategy in Enum.GetValues<TransformationStrategy>())
{
    (int x, int y) transformedDiff1To2 = Transform(actualDiff1To2.x, actualDiff1To2.y, transformationStrategy);

    if (!TryGetScale(transformedDiff1To2, intendedDiff1To2, out int scale))
    {
        continue;
    }
    
    (int x, int y) transformedDiff1To3 = Transform(actualDiff1To3.x, actualDiff1To3.y, transformationStrategy);

    if(transformedDiff1To3.x * scale != intendedDiff1To3.x || transformedDiff1To3.y * scale != intendedDiff1To3.y)
    {
        continue;
    }

    (int x, int y) transformedTarget = Transform(positionTargetLight.x - positionLight1.x, positionTargetLight.y - positionLight1.y, transformationStrategy);

    int targetX = intendedPositionLight1.x + transformedTarget.x * scale;
    int targetY = intendedPositionLight1.y + transformedTarget.y * scale;

    Console.WriteLine($"Position {puzzle[positionTargetLight.x, positionTargetLight.y]!.Id} at {targetX},{targetY}");
    break;
}


(int x, int y) Transform(int x, int y, TransformationStrategy transformationStrategy)
{
    return transformationStrategy switch
    {
        TransformationStrategy.NoTransform => (x, y),
        TransformationStrategy.MirrorX => (-x, y),
        TransformationStrategy.MirrorY => (x, -y),
        TransformationStrategy.Rotate180 => (-x, -y),
        TransformationStrategy.MirrorTopLeftToBottomRight => (y, x),
        TransformationStrategy.Rotate90 => (-y, x),
        TransformationStrategy.Rotate270 => (y, -x),
        TransformationStrategy.MirrorTopRightToBottomLeft => (-y, -x),
        _ => throw new ArgumentOutOfRangeException(nameof(transformationStrategy), transformationStrategy, null)
    };
}

bool TryGetScale((int x, int y) actual, (int x, int y) intended, out int scale)
{
    scale = 0;

    if(actual.x != 0)
    {
        if(intended.x % actual.x != 0)
        {
            return false;
        }
        scale = intended.x / actual.x;
    }
    else if(actual.y != 0)
    {
        if (intended.y % actual.y != 0)
        {
            return false;
        }
        scale = intended.y / actual.y;
    }
    else
    {
        return false;
    }

    return scale > 0 && (actual.x * scale == intended.x && actual.y * scale == intended.y);
}