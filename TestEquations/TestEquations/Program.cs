using TestEquations;

string[] input = File.ReadAllLines("input.txt");
BoardLocation.TheBoard = new BoardLocation[input.Length][];
for(int y = 0; y < input.Length; y++)
{
    BoardLocation.TheBoard[y] = new BoardLocation[input[y].Length];
    for(int x = 0; x < input[y].Length; x++)
    {
        BoardLocation.TheBoard[y][x] = new BoardLocation(input[y][x], x, y);
    }
}
foreach(BoardLocation location in BoardLocation.TheBoard.SelectMany(row => row).Where(l => l.Set))
{
    location.RequiredConnections = location.AvailableConnections;
}

Queue<BoardLocation> queue = new Queue<BoardLocation>();
EliminateBorders();
AddInitialToQueue();

while(queue.Count > 0)
{
    HandleQueue(queue);
    PreventLoops(queue);
}

PrintBoard();

Console.WriteLine(BoardLocation.TheBoard.SelectMany(row => row).Sum(location => location.PrintCost));

void PreventLoops(Queue<BoardLocation> queue)
{
    List<BoardLocation> firstLooseEnds = BoardLocation.TheBoard.SelectMany(row => row).Where(trace => trace.End1 is not null && trace.End2 is null).ToList();
    if(firstLooseEnds.Count == 1)
    {
        BoardLocation firstLooseEnd = firstLooseEnds[0];
        BoardLocation pairedLooseEnd = firstLooseEnd.End1!;
        while (pairedLooseEnd.End1 is not null)
        {
            pairedLooseEnd = pairedLooseEnd.End1;
        }
        if (firstLooseEnd.X == pairedLooseEnd.X)
        {
            int diffY = firstLooseEnd.Y - pairedLooseEnd.Y;
            if (diffY == 1)
            {
                firstLooseEnd.AddAvailable(ConnectionDirection.Top);
                pairedLooseEnd.AddAvailable(ConnectionDirection.Bottom);
                queue.Enqueue(firstLooseEnd);
                queue.Enqueue(pairedLooseEnd);
            }
            else if (diffY == -1)
            {
                firstLooseEnd.AddAvailable(ConnectionDirection.Bottom);
                pairedLooseEnd.AddAvailable(ConnectionDirection.Top);
                queue.Enqueue(firstLooseEnd);
                queue.Enqueue(pairedLooseEnd);
            }
            else
            {
                Console.WriteLine("Final pair not neighbours");
            }
        }
        else if (firstLooseEnd.Y == pairedLooseEnd.Y)
        {
            int diffX = firstLooseEnd.X - pairedLooseEnd.X;
            if (diffX == 1)
            {
                firstLooseEnd.AddAvailable(ConnectionDirection.Left);
                pairedLooseEnd.AddAvailable(ConnectionDirection.Right);
                queue.Enqueue(firstLooseEnd);
                queue.Enqueue(pairedLooseEnd);
            }
            else if (diffX == -1)
            {
                firstLooseEnd.AddAvailable(ConnectionDirection.Right);
                pairedLooseEnd.AddAvailable(ConnectionDirection.Left);
                queue.Enqueue(firstLooseEnd);
                queue.Enqueue(pairedLooseEnd);
            }
            else
            {
                Console.WriteLine("Final pair not neighbours");
            }
        }
        else
        {
            Console.WriteLine("Final pair not neighbours");
        }
    }
    else
    {
        foreach(BoardLocation firstLooseEnd in firstLooseEnds)
        {
            BoardLocation pairedLooseEnd = firstLooseEnd.End1!;
            while(pairedLooseEnd.End1 is not null)
            {
                pairedLooseEnd = pairedLooseEnd.End1;
            }
            if(firstLooseEnd.X == pairedLooseEnd.X)
            {
                int diffY = firstLooseEnd.Y - pairedLooseEnd.Y;
                if (diffY == 1)
                {
                    firstLooseEnd.RemoveAvailable(ConnectionDirection.Top);
                    pairedLooseEnd.RemoveAvailable(ConnectionDirection.Bottom);
                    queue.Enqueue(firstLooseEnd);
                    queue.Enqueue(pairedLooseEnd);
                }
                else if (diffY == -1)
                {
                    firstLooseEnd.RemoveAvailable(ConnectionDirection.Bottom);
                    pairedLooseEnd.RemoveAvailable(ConnectionDirection.Top);
                    queue.Enqueue(firstLooseEnd);
                    queue.Enqueue(pairedLooseEnd);
                }
            }
            else if (firstLooseEnd.Y == pairedLooseEnd.Y)
            {
                int diffX = firstLooseEnd.X - pairedLooseEnd.X;
                if (diffX == 1)
                {
                    firstLooseEnd.RemoveAvailable(ConnectionDirection.Left);
                    pairedLooseEnd.RemoveAvailable(ConnectionDirection.Right);
                    queue.Enqueue(firstLooseEnd);
                    queue.Enqueue(pairedLooseEnd);
                }
                else if (diffX == -1)
                {
                    firstLooseEnd.RemoveAvailable(ConnectionDirection.Right);
                    pairedLooseEnd.RemoveAvailable(ConnectionDirection.Left);
                    queue.Enqueue(firstLooseEnd);
                    queue.Enqueue(pairedLooseEnd);
                }
            }
        }
    }
}

void PrintBoard()
{
    foreach(BoardLocation[] row in BoardLocation.TheBoard)
    {
        foreach(BoardLocation location in row)
        {
            Console.Write(location.Character);
        }
        Console.WriteLine();
    }
}

void HandleQueue(Queue<BoardLocation> queue)
{
    while(queue.Count > 0)
    {
        BoardLocation location = queue.Dequeue();
        if(location.Set)
        {
            if(location.X > 0)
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
    for(int y = 0; y < BoardLocation.TheBoard.Length; y++)
    {
        for(int x = 0; x < BoardLocation.TheBoard[y].Length; x++)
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
    for(int i = 0; i < BoardLocation.TheBoard.Length; i++)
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
int test = 0;