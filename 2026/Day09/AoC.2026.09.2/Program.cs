using AoC._2026._09._2;

string[] input = File.ReadAllLines("input.txt");
BoardLocation.TheBoard = new BoardLocation[input.Length][];
for (int y = 0; y < input.Length; y++)
{
    BoardLocation.TheBoard[y] = new BoardLocation[input[y].Length];
    for (int x = 0; x < input[y].Length; x++)
    {
        BoardLocation.TheBoard[y][x] = new BoardLocation(input[y][x], x, y);
    }
}
foreach (BoardLocation location in BoardLocation.TheBoard.SelectMany(row => row).Where(l => l.Set))
{
    location.RequiredConnections = location.AvailableConnections;
}

Queue<BoardLocation> queue = new Queue<BoardLocation>();
EliminateBorders();
AddInitialToQueue();

while (queue.Count > 0)
{
    HandleQueue(queue);
    PreventLoops(queue);
}

PrintBoard();

Console.WriteLine(BoardLocation.TheBoard.SelectMany(row => row).Sum(location => location.PrintCost));

void PreventLoops(Queue<BoardLocation> queue)
{
    List<BoardLocation> traceNodes = BoardLocation.TheBoard
        .SelectMany(row => row)
        .Where(IsActiveTraceNode)
        .ToList();

    if (traceNodes.Count == 0)
    {
        return;
    }

    Dictionary<BoardLocation, int> componentByNode = BuildComponents(traceNodes);
    List<BoardLocation> looseEnds = traceNodes
        .Where(n => GetRequiredTraceNeighbours(n).Count == 1)
        .ToList();

    // Finale sluiting: precies 2 losse eindjes die buren zijn.
    if (looseEnds.Count == 2 &&
        componentByNode[looseEnds[0]] == componentByNode[looseEnds[1]] &&
        TryGetNeighbourDirections(looseEnds[0], looseEnds[1], out ConnectionDirection aToB, out ConnectionDirection bToA))
    {
        looseEnds[0].AddRequired(aToB);
        looseEnds[1].AddRequired(bToA);
        queue.Enqueue(looseEnds[0]);
        queue.Enqueue(looseEnds[1]);
        return;
    }

    // Premature loops verbieden binnen dezelfde component.
    foreach (IGrouping<int, BoardLocation> componentEnds in looseEnds.GroupBy(n => componentByNode[n]))
    {
        BoardLocation[] ends = componentEnds.ToArray();
        for (int i = 0; i < ends.Length; i++)
        {
            for (int j = i + 1; j < ends.Length; j++)
            {
                BoardLocation a = ends[i];
                BoardLocation b = ends[j];

                if (!TryGetNeighbourDirections(a, b, out ConnectionDirection fromA, out ConnectionDirection fromB))
                {
                    continue;
                }

                bool changed = false;

                if (HasDirection(a.AvailableConnections, fromA) && !HasDirection(a.RequiredConnections, fromA))
                {
                    a.RemoveAvailable(fromA);
                    changed = true;
                }

                if (HasDirection(b.AvailableConnections, fromB) && !HasDirection(b.RequiredConnections, fromB))
                {
                    b.RemoveAvailable(fromB);
                    changed = true;
                }

                if (changed)
                {
                    queue.Enqueue(a);
                    queue.Enqueue(b);
                }
            }
        }
    }
}

Dictionary<BoardLocation, int> BuildComponents(List<BoardLocation> traceNodes)
{
    Dictionary<BoardLocation, int> componentByNode = [];
    int nextComponentId = 0;

    foreach (BoardLocation start in traceNodes)
    {
        if (componentByNode.ContainsKey(start))
        {
            continue;
        }

        Queue<BoardLocation> bfs = new();
        bfs.Enqueue(start);
        componentByNode[start] = nextComponentId;

        while (bfs.Count > 0)
        {
            BoardLocation current = bfs.Dequeue();
            foreach (BoardLocation neighbour in GetRequiredTraceNeighbours(current))
            {
                if (componentByNode.ContainsKey(neighbour))
                {
                    continue;
                }

                componentByNode[neighbour] = nextComponentId;
                bfs.Enqueue(neighbour);
            }
        }

        nextComponentId++;
    }

    return componentByNode;
}

List<BoardLocation> GetRequiredTraceNeighbours(BoardLocation location)
{
    List<BoardLocation> result = [];

    foreach ((ConnectionDirection direction, int dx, int dy) in CardinalDirections())
    {
        if (!HasDirection(location.RequiredConnections, direction))
        {
            continue;
        }

        int nx = location.X + dx;
        int ny = location.Y + dy;
        if (ny < 0 || ny >= BoardLocation.TheBoard.Length || nx < 0 || nx >= BoardLocation.TheBoard[ny].Length)
        {
            continue;
        }

        BoardLocation other = BoardLocation.TheBoard[ny][nx];
        if (!IsActiveTraceNode(other))
        {
            continue;
        }

        ConnectionDirection opposite = Opposite(direction);
        if (!HasDirection(other.RequiredConnections, opposite))
        {
            continue;
        }

        result.Add(other);
    }

    return result;
}

static IEnumerable<(ConnectionDirection direction, int dx, int dy)> CardinalDirections()
{
    yield return (ConnectionDirection.Top, 0, -1);
    yield return (ConnectionDirection.Right, 1, 0);
    yield return (ConnectionDirection.Bottom, 0, 1);
    yield return (ConnectionDirection.Left, -1, 0);
}

static ConnectionDirection Opposite(ConnectionDirection direction) => direction switch
{
    ConnectionDirection.Top => ConnectionDirection.Bottom,
    ConnectionDirection.Right => ConnectionDirection.Left,
    ConnectionDirection.Bottom => ConnectionDirection.Top,
    ConnectionDirection.Left => ConnectionDirection.Right,
    _ => ConnectionDirection.None
};

static bool HasDirection(ConnectionDirection value, ConnectionDirection direction) =>
    (value & direction) == direction;

static bool TryGetNeighbourDirections(
    BoardLocation a,
    BoardLocation b,
    out ConnectionDirection fromA,
    out ConnectionDirection fromB)
{
    fromA = ConnectionDirection.None;
    fromB = ConnectionDirection.None;

    if (a.X == b.X)
    {
        if (a.Y - b.Y == 1)
        {
            fromA = ConnectionDirection.Top;
            fromB = ConnectionDirection.Bottom;
            return true;
        }

        if (a.Y - b.Y == -1)
        {
            fromA = ConnectionDirection.Bottom;
            fromB = ConnectionDirection.Top;
            return true;
        }

        return false;
    }

    if (a.Y == b.Y)
    {
        if (a.X - b.X == 1)
        {
            fromA = ConnectionDirection.Left;
            fromB = ConnectionDirection.Right;
            return true;
        }

        if (a.X - b.X == -1)
        {
            fromA = ConnectionDirection.Right;
            fromB = ConnectionDirection.Left;
            return true;
        }

        return false;
    }

    return false;
}

bool IsActiveTraceNode(BoardLocation n) =>
    !n.IsBlocked && n.RequiredConnections != ConnectionDirection.None;

void PrintBoard()
{
    foreach (BoardLocation[] row in BoardLocation.TheBoard)
    {
        foreach (BoardLocation location in row)
        {
            Console.Write(location.Character);
        }
        Console.WriteLine();
    }
}

void HandleQueue(Queue<BoardLocation> queue)
{
    while (queue.Count > 0)
    {
        BoardLocation location = queue.Dequeue();
        if (location.Set)
        {
            if (location.X > 0)
            {
                BoardLocation left = BoardLocation.TheBoard[location.Y][location.X - 1];
                if (!left.Set)
                {
                    if ((location.RequiredConnections & ConnectionDirection.Left) == ConnectionDirection.Left)
                    {
                        left.AddRequired(ConnectionDirection.Right);
                    }
                    else
                    {
                        left.RemoveAvailable(ConnectionDirection.Right);
                    }
                    if (left.Set)
                    {
                        queue.Enqueue(left);
                    }
                }
            }
            if (location.X < BoardLocation.TheBoard[0].Length - 1)
            {
                BoardLocation right = BoardLocation.TheBoard[location.Y][location.X + 1];
                if (!right.Set)
                {
                    if ((location.RequiredConnections & ConnectionDirection.Right) == ConnectionDirection.Right)
                    {
                        right.AddRequired(ConnectionDirection.Left);
                    }
                    else
                    {
                        right.RemoveAvailable(ConnectionDirection.Left);
                    }
                    if (right.Set)
                    {
                        queue.Enqueue(right);
                    }
                }
            }
            if (location.Y > 0)
            {
                BoardLocation top = BoardLocation.TheBoard[location.Y - 1][location.X];
                if (!top.Set)
                {
                    if ((location.RequiredConnections & ConnectionDirection.Top) == ConnectionDirection.Top)
                    {
                        top.AddRequired(ConnectionDirection.Bottom);
                    }
                    else
                    {
                        top.RemoveAvailable(ConnectionDirection.Bottom);
                    }
                    if (top.Set)
                    {
                        queue.Enqueue(top);
                    }
                }
            }
            if (location.Y < BoardLocation.TheBoard.Length - 1)
            {
                BoardLocation bottom = BoardLocation.TheBoard[location.Y + 1][location.X];
                if (!bottom.Set)
                {
                    if ((location.RequiredConnections & ConnectionDirection.Bottom) == ConnectionDirection.Bottom)
                    {
                        bottom.AddRequired(ConnectionDirection.Top);
                    }
                    else
                    {
                        bottom.RemoveAvailable(ConnectionDirection.Top);
                    }
                    if (bottom.Set)
                    {
                        queue.Enqueue(bottom);
                    }
                }
            }
        }
    }
}

void AddInitialToQueue()
{
    for (int y = 0; y < BoardLocation.TheBoard.Length; y++)
    {
        for (int x = 0; x < BoardLocation.TheBoard[y].Length; x++)
        {
            if (BoardLocation.TheBoard[y][x].Set)
            {
                queue.Enqueue(BoardLocation.TheBoard[y][x]);
            }
        }
    }
}

void EliminateBorders()
{
    for (int i = 0; i < BoardLocation.TheBoard.Length; i++)
    {
        BoardLocation.TheBoard[i][0].RemoveAvailable(ConnectionDirection.Left);
        queue.Enqueue(BoardLocation.TheBoard[i][0]);
        BoardLocation.TheBoard[i][BoardLocation.TheBoard[0].Length - 1].RemoveAvailable(ConnectionDirection.Right);
        queue.Enqueue(BoardLocation.TheBoard[i][BoardLocation.TheBoard[0].Length - 1]);
    }
    for (int i = 0; i < BoardLocation.TheBoard[0].Length; i++)
    {
        BoardLocation.TheBoard[0][i].RemoveAvailable(ConnectionDirection.Top);
        queue.Enqueue(BoardLocation.TheBoard[0][i]);
        BoardLocation.TheBoard[BoardLocation.TheBoard.Length - 1][i].RemoveAvailable(ConnectionDirection.Bottom);
        queue.Enqueue(BoardLocation.TheBoard[BoardLocation.TheBoard.Length - 1][i]);
    }
}