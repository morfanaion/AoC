using AoC._2026._09._2;
using System.Reflection.Metadata.Ecma335;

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

int damagedTraces = 0;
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
        if(FixTraceInitialRun(possible, x, y))
        {
            continue;
        }
        damagedTraces++;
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
        damagedTraces--;
        continue;
    }
    if (FixTrace(possible, x, y))
    {
        damagedTraces--;
        continue;
    }
}

int repairedTraces = 0;
DecisionPoint?[] history = new DecisionPoint?[damagedTraces];
int indexOfFirstBottomRightCorner = mainboard.IndexOf(BottomRightCorner);
int startX = indexOfFirstBottomRightCorner % lengthX;
int startY = indexOfFirstBottomRightCorner / lengthX;
int currentX = startX;
int currentY = startY;
ConnectionDirection facing = ConnectionDirection.Top;
char[] currentBoardState = Enumerable.Repeat(Damaged, mainboard.Length).ToArray();
currentBoardState[currentX + currentY * lengthX] = mainboard[currentX + currentY * lengthX];
for (int i = 0; i < mainboard.Length; i++)
{
    if (mainboard[i] == '#')
    {
        currentBoardState[i] = '#';
    }
}
while (repairedTraces < damagedTraces)
{
    while (mainboard[currentX + currentY * lengthX] != Damaged)
    {
        facing = GetOtherDirectionForTrace(mainboard[currentX + currentY * lengthX], facing);
        switch (facing)
        {
            case ConnectionDirection.Top:
                currentY--;
                break;
            case ConnectionDirection.Bottom:
                currentY++;
                break;
            case ConnectionDirection.Left:
                currentX--;
                break;
            case ConnectionDirection.Right:
                currentX++;
                break;
        }
        if (currentX == startX && currentY == startY)
        {
            Console.WriteLine($"Revert for early completion, while at {repairedTraces} repaired traces");
            // if we get here, we've completed the loop without filling all traces. Here we will trace back to the last decision that has options left, place that option and move on
            if (!Revert())
            {
                return;
            }
        }
        currentBoardState[currentX + currentY * lengthX] = mainboard[currentX + currentY * lengthX];
    }
    (ConnectionDirection required, ConnectionDirection possible) = GetDirectionsForDamaged(currentX, currentY);
    bool placed = false;
    switch (required)
    {
        case ConnectionDirection.BottomRight:
        case ConnectionDirection.BottomLeft:
        case ConnectionDirection.TopRight:
        case ConnectionDirection.TopLeft:
        case ConnectionDirection.TopBottom:
        case ConnectionDirection.LeftRight:
            history[repairedTraces] = CreateDecisionPoint(currentX, currentY, [], currentBoardState, facing);
            char repairedTrace = GetOptionsForDirection(required, facing).Single();
            currentBoardState[currentX + currentY * lengthX] = repairedTrace;
            mainboard[currentX + currentY * lengthX] = repairedTrace;
            repairedTraces++;
            placed = true;
            break;
    }
    if (!placed)
    {
        char[] options = GetOptionsForDirection(possible, facing);
        if (options.Length != 0)
        {
            char firstOption = options[0];
            history[repairedTraces] = CreateDecisionPoint(currentX, currentY, new Queue<char>(options.Skip(1)), currentBoardState, facing);
            currentBoardState[currentX + currentY * lengthX] = firstOption;
            mainboard[currentX + currentY * lengthX] = firstOption;
            repairedTraces++;
            placed = true;
        }
    }
    if(!placed)
    {
        Console.WriteLine($"Revert for inability to place, while at {repairedTraces} repaired traces");
        if (!Revert())
        {
            return;
        }
    }
    if (currentBoardState[startX + (startY + 1) * lengthX] == Damaged)
    {
        HashSet<(int x, int y)> bloodFillQueue = [(startX, startY + 1)];
        char[] bloodFillBoard = currentBoardState.ToArray();
        while(bloodFillQueue.Count > 0)
        {
            (int x, int y) = bloodFillQueue.First();
            bloodFillQueue.Remove((x, y));
            bloodFillBoard[x + y * lengthX] = 'B';
            if (x > 0 && bloodFillBoard[x - 1 + y * lengthX] == Damaged)
            {
                bloodFillQueue.Add((x - 1, y));
            }
            if(x < lengthX - 1 && bloodFillBoard[x + 1 + y * lengthX] == Damaged)
            {
                bloodFillQueue.Add((x + 1, y));
            }
            if (y > 0 && bloodFillBoard[x + (y - 1) * lengthX] == Damaged)
            {
                bloodFillQueue.Add((x, y - 1));
            }
            if (y < lengthY - 1 && bloodFillBoard[x + (y + 1) * lengthX] == Damaged)
            {
                bloodFillQueue.Add((x, y + 1));
            }
        }
        if(bloodFillBoard.Any(c => c == Damaged))
        {
            Console.WriteLine($"Revert because of failed bloodfill, while at {repairedTraces} repaired traces");
            if (!Revert())
            {
                return;
            }
        }
    }
}

for (int y = 0; y < lengthY; y++)
{
    Console.WriteLine(string.Join("", mainboard.Skip(y * lengthX).Take(lengthX)));
}

PrintCost();
Console.WriteLine(damagedTraces);


bool Revert()
{
    while (repairedTraces > 0)
    {
        repairedTraces--;
        DecisionPoint decisionPoint = history[repairedTraces]!;
        if (decisionPoint.RemainingOptions.Count > 0)
        {
            facing = decisionPoint.InitialDirection;
            currentX = decisionPoint.X;
            currentY = decisionPoint.Y;
            currentBoardState = decisionPoint.StateBeforeDecision.ToArray();
            char nextOption = decisionPoint.RemainingOptions.Dequeue();
            currentBoardState[currentX + currentY * lengthX] = nextOption;
            mainboard[currentX + currentY * lengthX] = nextOption;
            repairedTraces++;
            break;
        }
        else
        {
            mainboard[decisionPoint.X + decisionPoint.Y * lengthX] = Damaged;
        }
    }
    if (repairedTraces == 0)
    {
        Console.WriteLine("No solutions");
        return false;
    }
    return true;
}
char[] GetOptionsForDirection(ConnectionDirection direction, ConnectionDirection facing)
{
    switch(facing)
    {
        case ConnectionDirection.Top:
            switch(direction)
            {
                case ConnectionDirection.All: return [BottomRightCorner, BottomLeftCorner, TopBottomStraight];
                case ConnectionDirection.BottomLeftRight: return [BottomLeftCorner, BottomRightCorner];
                case ConnectionDirection.TopBottomLeft: return [BottomLeftCorner, TopBottomStraight];
                case ConnectionDirection.TopBottomRight: return [BottomRightCorner, TopBottomStraight];
                case ConnectionDirection.TopBottom: return [TopBottomStraight];
                case ConnectionDirection.BottomLeft: return [BottomLeftCorner];
                case ConnectionDirection.BottomRight: return [BottomRightCorner];
            }
            break;
        case ConnectionDirection.Bottom:
            switch(direction)
            {
                case ConnectionDirection.All: return [TopRightCorner, TopLeftCorner, TopBottomStraight];
                case ConnectionDirection.TopLeftRight: return [TopRightCorner, TopLeftCorner];
                case ConnectionDirection.TopBottomLeft: return [TopLeftCorner, TopBottomStraight];
                case ConnectionDirection.TopBottomRight: return [TopRightCorner, TopBottomStraight];
                case ConnectionDirection.TopBottom: return [TopBottomStraight];
                case ConnectionDirection.TopLeft: return [TopLeftCorner];
                case ConnectionDirection.TopRight: return [TopRightCorner];
            }
            break;
        case ConnectionDirection.Left:
            switch(direction)
            {
                case ConnectionDirection.All: return [TopRightCorner, BottomRightCorner, LeftRightStraight];
                case ConnectionDirection.TopLeftRight: return [TopRightCorner, LeftRightStraight];
                case ConnectionDirection.BottomLeftRight: return [BottomRightCorner, LeftRightStraight];
                case ConnectionDirection.TopBottomRight: return [BottomRightCorner, TopRightCorner];
                case ConnectionDirection.TopRight: return [TopRightCorner];
                case ConnectionDirection.BottomRight: return [BottomRightCorner];
                case ConnectionDirection.LeftRight: return [LeftRightStraight];
            }
            break;
        case ConnectionDirection.Right:
            switch(direction)
            {
                case ConnectionDirection.All: return [TopLeftCorner, BottomLeftCorner, LeftRightStraight];
                case ConnectionDirection.TopLeftRight: return [TopLeftCorner, LeftRightStraight];
                case ConnectionDirection.BottomLeftRight: return [BottomLeftCorner, LeftRightStraight];
                case ConnectionDirection.TopBottomLeft: return [TopLeftCorner, BottomLeftCorner];
                case ConnectionDirection.TopLeft: return [TopLeftCorner];
                case ConnectionDirection.BottomLeft: return [BottomLeftCorner];
                case ConnectionDirection.LeftRight: return [LeftRightStraight];
            }
            break;
    }
    return [];
    
}

DecisionPoint CreateDecisionPoint(int x, int y, Queue<char> remainingPossibilities, char[] currentBoardState, ConnectionDirection facing)
{
    return new DecisionPoint() { X = x, Y = y, RemainingOptions = remainingPossibilities, StateBeforeDecision = currentBoardState.ToArray(), InitialDirection = facing };
}

ConnectionDirection GetOtherDirectionForTrace(char trace, ConnectionDirection facing)
{
    switch(trace)
    {
        case BottomRightCorner:
            switch(facing)
            {
                case ConnectionDirection.Top:
                    return ConnectionDirection.Right;
                case ConnectionDirection.Left:
                    return ConnectionDirection.Bottom;
            }
            break;
        case BottomLeftCorner:
            switch (facing)
            {
                case ConnectionDirection.Top:
                    return ConnectionDirection.Left;
                case ConnectionDirection.Right:
                    return ConnectionDirection.Bottom;
            }
            break;
        case TopRightCorner:
            switch (facing)
            {
                case ConnectionDirection.Bottom:
                    return ConnectionDirection.Right;
                case ConnectionDirection.Left:
                    return ConnectionDirection.Top;
            }
            break;
        case TopLeftCorner:
            switch (facing)
            {
                case ConnectionDirection.Bottom:
                    return ConnectionDirection.Left;
                case ConnectionDirection.Right:
                    return ConnectionDirection.Top;
            }
            break;
        case TopBottomStraight:
            switch(facing)
            {
                case ConnectionDirection.Bottom:
                case ConnectionDirection.Top:
                    return facing;
            }
            break;
        case LeftRightStraight:
            switch (facing)
            {
                case ConnectionDirection.Left:
                case ConnectionDirection.Right:
                    return facing;
            }
            break;
    }
    throw new InvalidDataException($"Entry direction {facing} invalid for trace {trace}");
}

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