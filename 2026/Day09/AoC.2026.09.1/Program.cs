using AoC._2026._09._1;
using System.Runtime.CompilerServices;

char[][] mainboard = File.ReadAllLines("input.txt").Select(line => line.ToArray()).ToArray();

HashSet<(int x, int y)> nodesToRevisit = new HashSet<(int x, int y)>();
for(int y = 0; y < mainboard.Length; y++)
{
    for(int x = 0; x < mainboard.Length; x++)
    {
        if (mainboard[y][x] != '.')
        {
            continue;
        }
        (ConnectionDirection required, ConnectionDirection possible) = GetDirectionsForDamaged(x, y);
        if(FixTraceInitialRun(required, x, y))
        {
            continue;
        }
        FixTraceInitialRun(possible, x, y);
    }
}

while(nodesToRevisit.Count > 0)
{
    (int x, int y) = nodesToRevisit.First();
    nodesToRevisit.Remove((x, y));
    if (mainboard[y][x] != '.')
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
            mainboard[y][x] = 'L';
            break;
        case ConnectionDirection.TopLeft:
            mainboard[y][x] = 'J';
            break;
        case ConnectionDirection.BottomRight:
            mainboard[y][x] = 'F';
            break;
        case ConnectionDirection.BottomLeft:
            mainboard[y][x] = '7';
            break;
        case ConnectionDirection.TopBottom:
            mainboard[y][x] = '|';
            break;
        case ConnectionDirection.LeftRight:
            mainboard[y][x] = '-';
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
            mainboard[y][x] = 'L';
            break;
        case ConnectionDirection.TopLeft:
            mainboard[y][x] = 'J';
            break;
        case ConnectionDirection.BottomRight:
            mainboard[y][x] = 'F';
            break;
        case ConnectionDirection.BottomLeft:
            mainboard[y][x] = '7';
            break;
        case ConnectionDirection.TopBottom:
            mainboard[y][x] = '|';
            break;
        case ConnectionDirection.LeftRight:
            mainboard[y][x] = '-';
            break;
        default:
            return false;
    }
    if (y > 0)
    {
        nodesToRevisit.Add((x, y - 1));
    }
    if (y < mainboard.Length - 1)
    {
        nodesToRevisit.Add((x, y + 1));
    }
    if (x > 0)
    {
        nodesToRevisit.Add((x - 1, y));
    }
    if (x < mainboard[y].Length - 1)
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
        switch (mainboard[y][x - 1])
        {
            case '-':
            case 'F':
            case 'L':
                required |= ConnectionDirection.Left;
                possible |= ConnectionDirection.Left;
                break;
            case '.':
                possible |= ConnectionDirection.Left;
                break;
        }
    }
    if (x < mainboard[y].Length - 1)
    {
        switch (mainboard[y][x + 1])
        {
            case '-':
            case '7':
            case 'J':
                required |= ConnectionDirection.Right;
                possible |= ConnectionDirection.Right;
                break;
            case '.':
                possible |= ConnectionDirection.Right;
                break;
        }
    }
    if (y > 0)
    {
        switch (mainboard[y - 1][x])
        {
            case '|':
            case 'F':
            case '7':
                required |= ConnectionDirection.Top;
                possible |= ConnectionDirection.Top;
                break;
            case '.':
                possible |= ConnectionDirection.Top;
                break;
        }
    }
    if (y < mainboard.Length - 1)
    {
        switch (mainboard[y + 1][x])
        {
            case '|':
            case 'L':
            case 'J':
                required |= ConnectionDirection.Bottom;
                possible |= ConnectionDirection.Bottom;
                break;
            case '.':
                possible |= ConnectionDirection.Bottom;
                break;
        }
    }
    return (required, possible);
}

void PrintCost()
{
    long printCost = 0;
    for (int y = 0; y < mainboard.Length; y++)
    {
        for (int x = 0; x < mainboard[y].Length; x++)
        {
            long basePrintTime = mainboard[y][x] switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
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