using AoC._2026._09._1;

string[] input = File.ReadAllLines("input.txt");
int lengthY = input.Length;
int lengthX = input[0].Length;
char[] mainboard = input.SelectMany(str => str).ToArray();

const char BottomRightCorner = 'F';
const char BottomLeftCorner = '7';
const char TopLeftCorner = 'J';
const char TopRightCorner = 'L';
const char TopBottomStraight = '|';
const char LeftRightStraight = '-';
const char Damaged = '.';

HashSet<(int x, int y)> nodesToRevisit = new HashSet<(int x, int y)>();
for (int y = 0; y < lengthY; y++)
{
    for (int x = 0; x < lengthX; x++)
    {
        if (mainboard[x + y * lengthX] != Damaged)
        {
            continue;
        }
        (ConnectionDirection required, ConnectionDirection possible) = GetDirectionsForDamaged(x, y);
        if (FixTraceInitialRun(required, x, y))
        {
            continue;
        }
        FixTraceInitialRun(possible, x, y);
    }
}

while (nodesToRevisit.Count > 0)
{
    (int x, int y) = nodesToRevisit.First();
    nodesToRevisit.Remove((x, y));
    if (mainboard[x + y * lengthX] != Damaged)
    {
        continue;
    }
    (ConnectionDirection required, ConnectionDirection possible) = GetDirectionsForDamaged(x, y);
    if (FixTrace(required, x, y))
    {
        continue;
    }
    FixTrace(possible, x, y);
}
PrintCost();

bool FixTraceInitialRun(ConnectionDirection direction, int x, int y)
{
    // this is only used in the initial run through the grid, don't add traces to the hashset that haven't been visited once yet
    switch (direction)
    {
        case ConnectionDirection.TopRight:
            mainboard[x + y * lengthX] = TopRightCorner;
            break;
        case ConnectionDirection.TopLeft:
            mainboard[x + y * lengthX] = TopLeftCorner;
            break;
        case ConnectionDirection.BottomRight:
            mainboard[x + y * lengthX] = BottomRightCorner;
            break;
        case ConnectionDirection.BottomLeft:
            mainboard[x + y * lengthX] = BottomLeftCorner;
            break;
        case ConnectionDirection.TopBottom:
            mainboard[x + y * lengthX] = TopBottomStraight;
            break;
        case ConnectionDirection.LeftRight:
            mainboard[x + y * lengthX] = LeftRightStraight;
            break;
        default:
            return false;
    }
    if (y > 0)
    {
        nodesToRevisit.Add((x, y - 1));
    }
    if (x > 0)
    {
        nodesToRevisit.Add((x - 1, y));
    }
    return true;
}

bool FixTrace(ConnectionDirection direction, int x, int y)
{
    // this is only used in postprocessing, add all connection to the hashset
    switch (direction)
    {
        case ConnectionDirection.TopRight:
            mainboard[x + y * lengthX] = TopRightCorner;
            break;
        case ConnectionDirection.TopLeft:
            mainboard[x + y * lengthX] = TopLeftCorner;
            break;
        case ConnectionDirection.BottomRight:
            mainboard[x + y * lengthX] = BottomRightCorner;
            break;
        case ConnectionDirection.BottomLeft:
            mainboard[x + y * lengthX] = BottomLeftCorner;
            break;
        case ConnectionDirection.TopBottom:
            mainboard[x + y * lengthX] = TopBottomStraight;
            break;
        case ConnectionDirection.LeftRight:
            mainboard[x + y * lengthX] = LeftRightStraight;
            break;
        default:
            return false;
    }
    if (y > 0)
    {
        nodesToRevisit.Add((x, y - 1));
    }
    if (y < lengthY - 1)
    {
        nodesToRevisit.Add((x, y + 1));
    }
    if (x > 0)
    {
        nodesToRevisit.Add((x - 1, y));
    }
    if (x < lengthX - 1)
    {
        nodesToRevisit.Add((x + 1, y));
    }
    return true;
}

(ConnectionDirection required, ConnectionDirection possible) GetDirectionsForDamaged(int x, int y)
{
    ConnectionDirection required = ConnectionDirection.None;
    ConnectionDirection possible = ConnectionDirection.None;
    if (x > 0)
    {
        switch (mainboard[x - 1 + (y) * lengthX])
        {
            case LeftRightStraight:
            case BottomRightCorner:
            case TopRightCorner:
                required |= ConnectionDirection.Left;
                possible |= ConnectionDirection.Left;
                break;
            case Damaged:
                possible |= ConnectionDirection.Left;
                break;
        }
    }
    if (x < lengthX - 1)
    {
        switch (mainboard[x + 1 + (y) * lengthX])
        {
            case LeftRightStraight:
            case BottomLeftCorner:
            case TopLeftCorner:
                required |= ConnectionDirection.Right;
                possible |= ConnectionDirection.Right;
                break;
            case Damaged:
                possible |= ConnectionDirection.Right;
                break;
        }
    }
    if (y > 0)
    {
        switch (mainboard[x + (y - 1) * lengthX])
        {
            case TopBottomStraight:
            case BottomRightCorner:
            case BottomLeftCorner:
                required |= ConnectionDirection.Top;
                possible |= ConnectionDirection.Top;
                break;
            case Damaged:
                possible |= ConnectionDirection.Top;
                break;
        }
    }
    if (y < lengthY - 1)
    {
        switch (mainboard[x + (y + 1) * lengthX])
        {
            case TopBottomStraight:
            case TopRightCorner:
            case TopLeftCorner:
                required |= ConnectionDirection.Bottom;
                possible |= ConnectionDirection.Bottom;
                break;
            case Damaged:
                possible |= ConnectionDirection.Bottom;
                break;
        }
    }
    return (required, possible);
}


void PrintCost()
{
    long printCost = 0;
    for (int y = 0; y < lengthY; y++)
    {
        for (int x = 0; x < lengthX; x++)
        {
            long basePrintTime = mainboard[x + y * lengthX] switch
            {
                TopBottomStraight => 2,
                LeftRightStraight => 3,
                BottomRightCorner => 5,
                BottomLeftCorner => 7,
                TopRightCorner => 11,
                TopLeftCorner => 13,
                _ => 0
            };
            if (basePrintTime == 0)
            {
                continue;
            }
            long positionFactor = (1 + x * 1000 + y);
            long printCostThisTile = basePrintTime * positionFactor;
            printCost += printCostThisTile;
        }
    }
    Console.WriteLine(printCost);
}