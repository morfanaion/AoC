using AoC._2026._10._2;
using System.Text;
using Path = AoC._2026._10._2.Path;
string[] input = File.ReadAllLines("input.txt");

List<string> regiondDefinition = new List<string>();
List<Region> regions = new List<Region>();
foreach(string line in input)
{
    if(string.IsNullOrWhiteSpace(line))
    {
        regions.Add(CreateRegion(regiondDefinition));
        regiondDefinition.Clear();
    }
    else
    {
        regiondDefinition.Add(line);
    }
}
if(regiondDefinition.Count != 0)
{
    regions.Add(CreateRegion(regiondDefinition));
}

long result = 1;
foreach (Region region in regions)
{
    List<string> instructions = new List<string>();
    foreach (Node robot in region.Robots)
    {
        Node shelter = region.SheltersByRobot[robot];
        instructions.Add(FindShortestPath(robot, shelter));
    }
    string instruction = FindCommonInstructions(region, instructions.ToArray());
    result *= instruction.Length;
}

Console.WriteLine(result);

Region CreateRegion(List<string> regiondDefinition)
{
    IRegionLocation[][] regionGrid = new IRegionLocation[regiondDefinition.Count][];
    Region result = new Region();
    List<(int y, int x)> robotLocations = new List<(int y, int x)>();
    for (int y = 0; y < regiondDefinition.Count; y++)
    {
        regionGrid[y] = new IRegionLocation[regiondDefinition[y].Length];
        for(int x = 0; x < regionGrid[y].Length; x++)
        {
            switch (regiondDefinition[y][x])
            {
                case '#':
                    regionGrid[y][x] = Crystal.Instance;
                    break;
                case 'S':
                    regionGrid[y][x] = new Node() { Type = NodeType.Shelter };
                    break;
                case '@':
                    regionGrid[y][x] = new Node() { Type = NodeType.Robot};
                    result.Robots.Add((Node)regionGrid[y][x]);
                    result.RobotPositions.Add((y, x));
                    robotLocations.Add((y, x));
                    break;
                case '.':
                    int surroundingPathCount = 0;
                    if (x > 0 && regiondDefinition[y][x - 1] is not '#')
                    {
                        surroundingPathCount++;
                    }
                    if (x < regiondDefinition[y].Length - 1 && regiondDefinition[y][x + 1] is not '#')
                    {
                        surroundingPathCount++;
                    }
                    if (y > 0 && regiondDefinition[y - 1][x] is not '#')
                    {
                        surroundingPathCount++;
                    }
                    if (y < regiondDefinition.Count - 1 && regiondDefinition[y + 1][x] is not '#')
                    {
                        surroundingPathCount++;
                    }
                    regionGrid[y][x] = new Node()
                    {
                        Type = surroundingPathCount switch
                        {
                            0 or 1 => NodeType.DeadEnd,
                            2 => NodeType.Path,
                            3 or 4 => NodeType.Junction,
                            _ => throw new InvalidDataException("Impossible")
                        }
                    };

                    break;
            }
        }
    }
    foreach((int y, int x) robotLocation in robotLocations)
    {
        Node robot = (Node)regionGrid[robotLocation.y][robotLocation.x];
        result.SheltersByRobot[robot] = BuildGraph(regionGrid, robotLocation);
    }
    result.TheGrid = regionGrid;
    return result;
}

Node BuildGraph(IRegionLocation[][] regionGrid, (int y, int x) robotLocation)
{
    Queue<(int y, int x)> nodesToProcess = new();
    nodesToProcess.Enqueue(robotLocation);

    Node? shelter = null;

    while (nodesToProcess.TryDequeue(out var location))
    {
        Node currentNode = (Node)regionGrid[location.y][location.x];
        if (currentNode.Type == NodeType.Shelter)
        {
            shelter = currentNode;
        }

        CheckDirection(0, -1);
        CheckDirection(0, 1);
        CheckDirection(-1, 0);
        CheckDirection(1, 0);

        void CheckDirection(int dy, int dx)
        {
            int nextY = location.y + dy;
            int nextX = location.x + dx;

            if (regionGrid[nextY][nextX] is Crystal or Path)
            {
                return;
            }

            if (regionGrid[nextY][nextX] is Node node)
            {
                if (currentNode.ConnectedPaths.Any(p =>
                    p.ConnectedNodes.Contains(node)))
                {
                    return;
                }

                CreatePath(dy, dx);
            }
        }

        void CreatePath(int dy, int dx)
        {
            Path path = new()
            {
                ConnectedNodes = [currentNode]
            };

            currentNode.ConnectedPaths.Add(path);

            StringBuilder instructions = new();

            int pathY = location.y + dy;
            int pathX = location.x + dx;

            int previousY = location.y;
            int previousX = location.x;

            while (true)
            {
                instructions.Append((pathY - previousY, pathX - previousX) switch
                {
                    (-1, 0) => 'U',
                    (1, 0) => 'D',
                    (0, -1) => 'L',
                    (0, 1) => 'R',
                    _ => throw new InvalidDataException("Invalid direction")
                });

                if (regionGrid[pathY][pathX] is Node { Type: not NodeType.Path } nextNode)
                {
                    path.ConnectedNodes.Add(nextNode);
                    nextNode.ConnectedPaths.Add(path);

                    string forward = instructions.ToString();
                    string backward = new(forward.Reverse().Select(c => c switch
                    {
                        'U' => 'D',
                        'D' => 'U',
                        'L' => 'R',
                        'R' => 'L',
                        _ => throw new InvalidDataException("Invalid instruction")
                    }).ToArray());

                    path.InstructionsToTravers.Add((currentNode, nextNode), forward);
                    path.InstructionsToTravers.Add((nextNode, currentNode), backward);

                    nodesToProcess.Enqueue((pathY, pathX));

                    return;
                }

                regionGrid[pathY][pathX] = path;
                path.Length++;

                (int nextY, int nextX) = GetNextPosition(
                    pathY, pathX, previousY, previousX);

                previousY = pathY;
                previousX = pathX;
                pathY = nextY;
                pathX = nextX;
            }
        }
    }

    return shelter ?? throw new InvalidDataException("No shelter found");

    (int y, int x) GetNextPosition(
        int y, int x, int previousY, int previousX)
    {
        (int y, int x)[] directions =
        [
            (y - 1, x),
            (y + 1, x),
            (y, x - 1),
            (y, x + 1)
        ];

        foreach (var (nextY, nextX) in directions)
        {
            if (nextY == previousY && nextX == previousX)
                continue;

            if (regionGrid[nextY][nextX] is Node)
                return (nextY, nextX);
        }

        throw new InvalidDataException("Dead end encountered in path.");
    }
}

string FindShortestPath(Node start, Node end)
{
    PriorityQueue<Node, long> queue = new();
    queue.Enqueue(start, 0);

    HashSet<Node> visitedNodes = [];
    Dictionary<Node, long> traversalCosts = new()
    {
        [start] = 0
    };
    Dictionary<Node, string> instructions = new()
    {
        [start] = string.Empty
    };

    while (queue.TryDequeue(out Node? currentNode, out long traveledCost))
    {
        if (!visitedNodes.Add(currentNode))
            continue;

        if (ReferenceEquals(currentNode, end))
            return instructions[currentNode];

        foreach (Path path in currentNode.ConnectedPaths)
        {
            Node nextNode = path.ConnectedNodes.First(
                n => !ReferenceEquals(n, currentNode));

            long newCost = traveledCost + path.Length + 1;

            if (visitedNodes.Contains(nextNode) ||
                (traversalCosts.TryGetValue(nextNode, out long oldCost) &&
                 oldCost <= newCost))
            {
                continue;
            }

            traversalCosts[nextNode] = newCost;

            instructions[nextNode] =
                instructions[currentNode] +
                path.InstructionsToTravers[(currentNode, nextNode)];

            queue.Enqueue(nextNode, newCost);
        }
    }

    throw new InvalidDataException("No route to shelter found.");
}

string FindCommonInstructions(Region region, string[] robotInstructions)
{
    PriorityQueue<SearchState, long> queue = new();

    SearchState initialState = new()
    {
        RobotLocations = [.. region.RobotPositions],
        RemainingInstructionsPerRobot = [.. robotInstructions],
        CurrentInstructionSet = string.Empty
    };

    queue.Enqueue(initialState, GetPriority(initialState));

    Dictionary<string, long> bestCosts = new()
    {
        [GetStateKey(initialState)] = 0
    };

    while (queue.TryDequeue(out SearchState? state, out long priority))
    {
        long currentCost = state.CurrentInstructionSet.Length;
        string stateKey = GetStateKey(state);

        if (bestCosts[stateKey] < currentCost)
            continue;

        if (state.RemainingInstructionsPerRobot.All(string.IsNullOrEmpty))
            return state.CurrentInstructionSet;

        foreach (char instruction in new[] { 'U', 'D', 'L', 'R' })
        {
            SearchState nextState = GetNextState(region, state, instruction);

            string nextKey = GetStateKey(nextState);
            long nextCost = nextState.CurrentInstructionSet.Length;

            if (bestCosts.TryGetValue(nextKey, out long bestCost) &&
                bestCost <= nextCost)
                continue;

            bestCosts[nextKey] = nextCost;
            queue.Enqueue(nextState, GetPriority(nextState));
        }
    }

    throw new InvalidDataException("No common instruction set found.");
}

string GetStateKey(SearchState state)
{
    return string.Join("|",
        state.RobotLocations.Select(p => $"{p.y},{p.x}"));
}

long GetPriority(SearchState state)
{
    return state.CurrentInstructionSet.Length +
        state.RemainingInstructionsPerRobot.Max(i => (long)i.Length);
}

SearchState GetNextState(
    Region region,
    SearchState currentState,
    char instruction)
{
    SearchState nextState = new()
    {
        CurrentInstructionSet = currentState.CurrentInstructionSet + instruction,
        RobotLocations = new (int y, int x)[currentState.RobotLocations.Length],
        RemainingInstructionsPerRobot = new string[currentState.RemainingInstructionsPerRobot.Length]
    };

    for (int i = 0; i < currentState.RobotLocations.Length; i++)
    {
        (int y, int x) location = currentState.RobotLocations[i];
        string remaining = currentState.RemainingInstructionsPerRobot[i];

        (int dy, int dx) = instruction switch
        {
            'U' => (-1, 0),
            'D' => (1, 0),
            'L' => (0, -1),
            'R' => (0, 1),
            _ => throw new InvalidDataException("Invalid instruction")
        };

        int nextY = location.y + dy;
        int nextX = location.x + dx;

        if (region.TheGrid[nextY][nextX] is Crystal)
        {
            nextState.RobotLocations[i] = location;
            nextState.RemainingInstructionsPerRobot[i] = remaining;
            continue;
        }

        nextState.RobotLocations[i] = (nextY, nextX);

        if (remaining.Length > 0 && remaining[0] == instruction)
        {
            nextState.RemainingInstructionsPerRobot[i] = remaining[1..];
        }
        else
        {
            char reverseInstruction = instruction switch
            {
                'U' => 'D',
                'D' => 'U',
                'L' => 'R',
                'R' => 'L',
                _ => throw new InvalidDataException("Invalid instruction")
            };

            nextState.RemainingInstructionsPerRobot[i] =
                reverseInstruction + remaining;
        }
    }

    return nextState;
}