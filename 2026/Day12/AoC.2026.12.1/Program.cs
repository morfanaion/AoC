using AoC._2026._12._1;

List<Room> rooms = new List<Room>();
char id = (char)0;
List<string> mundane = new List<string>();
List<string> recursive = new List<string>();
int parseState = 0;
foreach(string line in File.ReadAllLines("input.txt"))
{
    if(string.IsNullOrWhiteSpace(line))
    {
        if(id == 0)
        {
            continue;
        }
        parseState++;
        if(parseState == 3)
        {
            rooms.Add(new Room()
            { 
                Id = id,
                Mundane = mundane.Select(l => l.ToArray()).ToArray(),
                Recursive = recursive.Select(l => l.ToArray()).ToArray()
            });
            id = (char)0;
            parseState = 0;
            mundane.Clear();
            recursive.Clear();
        }
        continue;
    }
    switch(parseState)
    {
        case 0:
            id = line["Room \"".Length];
            break;
        case 1:
            recursive.Add(line);
            break;
        case 2:
            mundane.Add(line);
            break;
    }
}
rooms.Add(new Room()
{
    Id = id,
    Mundane = mundane.Select(l => l.ToArray()).ToArray(),
    Recursive = recursive.Select(l => l.ToArray()).ToArray()
});
mundane.Clear();
recursive.Clear();


foreach(Room room in rooms)
{
    CalculateDijkstraDistancesForMundane(room);
}

CalculateRecursiveLevels(rooms);
Room roomT = rooms.Single(r => r.Id == 'T');
long distanceWE = roomT.CurrentLevelCosts["WE"];
Console.WriteLine($"T (W -> E) na 8 recursies: {distanceWE}");

void CalculateRecursiveLevels(List<Room> rooms, int levels = 9)
{
    Dictionary<char, Room> roomById = rooms.ToDictionary(r => r.Id);
    int height = rooms[0].Recursive.Length;
    int width = rooms[0].Recursive[0].Length;
    int middleX = width / 2;
    int middleY = height / 2;

    Dictionary<char, BoundaryDoor> middleDoors = new Dictionary<char, BoundaryDoor>
    {
        ['N'] = new BoundaryDoor('N', middleX, 0, middleX),
        ['E'] = new BoundaryDoor('E', width - 1, middleY, middleY),
        ['S'] = new BoundaryDoor('S', middleX, height - 1, middleX),
        ['W'] = new BoundaryDoor('W', 0, middleY, middleY)
    };

    for (int level = 1; level <= levels; level++)
    {
        foreach (Room room in rooms)
        {
            room.CurrentLevelCosts.Clear();

            foreach ((char startSide, BoundaryDoor? startDoor) in middleDoors)
            {
                Dictionary<(int x, int y, char side), long> bestCosts =
                    RunRecursiveDijkstraFrom(startDoor, room.Recursive, roomById);

                foreach ((char targetSide, BoundaryDoor? targetDoor) in middleDoors)
                {
                    if (targetSide == startSide)
                    {
                        continue;
                    }

                    (int X, int Y, char Side) targetState = (targetDoor.X, targetDoor.Y, targetDoor.Side);
                    if (bestCosts.TryGetValue(targetState, out long totalCost))
                    {
                        string key = $"{startSide}{targetSide}";
                        room.CurrentLevelCosts[key] = totalCost;
                    }
                }
            }
        }

        foreach (Room room in rooms)
        {
            room.LastLevelCosts = new Dictionary<string, long>(room.CurrentLevelCosts);
        }
    }
}

Dictionary<(int x, int y, char side), long> RunRecursiveDijkstraFrom(
    BoundaryDoor startDoor,
    char[][] grid,
    Dictionary<char, Room> roomById)
{
    int height = grid.Length;
    int width = grid[0].Length;

    Dictionary<(int x, int y, char side), long> dist = new Dictionary<(int x, int y, char side), long>();
    PriorityQueue<(int x, int y, char side), long> pq = new PriorityQueue<(int x, int y, char side), long>();

    (int X, int Y, char Side) startState = (startDoor.X, startDoor.Y, startDoor.Side);
    dist[startState] = 0;
    pq.Enqueue(startState, 0);

    char[] allSides = { 'N', 'E', 'S', 'W' };

    while (pq.TryDequeue(out (int x, int y, char side) current, out long currentCost))
    {
        if (dist.TryGetValue(current, out long knownBest) && currentCost > knownBest)
        {
            continue;
        }

        char subRoomId = grid[current.y][current.x];
        Room subRoom = roomById[subRoomId];

        foreach (char nextSide in allSides)
        {
            if (nextSide == current.side)
            {
                continue;
            }

            string moveKey = $"{current.side}{nextSide}";
            if (!subRoom.LastLevelCosts.TryGetValue(moveKey, out long innerCost))
            {
                continue;
            }

            long nextCost = currentCost + innerCost;
            (int x, int y, char nextSide) nextState = (current.x, current.y, nextSide);
            if (!dist.TryGetValue(nextState, out long existing) || nextCost < existing)
            {
                dist[nextState] = nextCost;
                pq.Enqueue(nextState, nextCost);
            }
        }

        (int nx, int ny, char entrySide)? neighbor = current.side switch
        {
            'N' when current.y > 0 => (current.x, current.y - 1, 'S'),
            'S' when current.y < height - 1 => (current.x, current.y + 1, 'N'),
            'W' when current.x > 0 => (current.x - 1, current.y, 'E'),
            'E' when current.x < width - 1 => (current.x + 1, current.y, 'W'),
            _ => null
        };

        if (neighbor is not null)
        {
            long stepCost = currentCost + 1;
            (int nx, int ny, char entrySide) neighborState = (neighbor.Value.nx, neighbor.Value.ny, neighbor.Value.entrySide);
            if (!dist.TryGetValue(neighborState, out long existing) || stepCost < existing)
            {
                dist[neighborState] = stepCost;
                pq.Enqueue(neighborState, stepCost);
            }
        }
    }

    return dist;
}

void CalculateDijkstraDistancesForMundane(Room room)
{
    room.LastLevelCosts.Clear();

    char[] directions = { 'N', 'E', 'S', 'W' };
    foreach (char direction in directions)
    {
        CalculateMundaneDijkstraFromDirection(room, direction);
    }
}

void CalculateMundaneDijkstraFromDirection(Room room, char startDirection)
{
    char[][] grid = room.Mundane;
    int height = grid.Length;
    int width = grid[0].Length;
    int middleX = width / 2;
    int middleY = height / 2;

    (int x, int y) startCell = startDirection switch
    {
        'N' => (middleX, 0),
        'E' => (width - 1, middleY),
        'S' => (middleX, height - 1),
        'W' => (0, middleY),
        _ => throw new ArgumentException($"Onbekende richting: {startDirection}", nameof(startDirection))
    };

    if (grid[startCell.y][startCell.x] != '.')
    {
        return;
    }

    Dictionary<char, (int x, int y)> doorPositions = new Dictionary<char, (int x, int y)>
    {
        ['N'] = (middleX, 0),
        ['E'] = (width - 1, middleY),
        ['S'] = (middleX, height - 1),
        ['W'] = (0, middleY)
    };

    long[,] dist = new long[height, width];
    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            dist[y, x] = long.MaxValue;
        }
    }

    dist[startCell.y, startCell.x] = 0;

    PriorityQueue<(int x, int y), long> pq = new PriorityQueue<(int x, int y), long>();
    pq.Enqueue(startCell, 0);

    (int dx, int dy)[] moves = { (0, -1), (1, 0), (0, 1), (-1, 0) };

    while (pq.TryDequeue(out (int x, int y) current, out long currentCost))
    {
        if (currentCost > dist[current.y, current.x])
        {
            continue;
        }

        foreach ((int dx, int dy) in moves)
        {
            int nx = current.x + dx;
            int ny = current.y + dy;

            if (nx < 0 || nx >= width || ny < 0 || ny >= height)
            {
                continue;
            }

            if (grid[ny][nx] != '.')
            {
                continue;
            }

            long nextCost = currentCost + 1;
            if (nextCost < dist[ny, nx])
            {
                dist[ny, nx] = nextCost;
                pq.Enqueue((nx, ny), nextCost);
            }
        }
    }

    foreach ((char targetDirection, (int x, int y) targetCell) in doorPositions)
    {
        if (targetDirection == startDirection)
        {
            continue;
        }

        long reachableSteps = dist[targetCell.y, targetCell.x];
        if (reachableSteps != long.MaxValue)
        {
            string key = $"{startDirection}{targetDirection}";
            room.LastLevelCosts[key] = reachableSteps;
        }
    }
}