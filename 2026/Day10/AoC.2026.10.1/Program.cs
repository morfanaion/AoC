using AoC._2026._10._1;
using System.Xml.Linq;
using Path = AoC._2026._10._1.Path;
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

long totalCost = 1;
foreach (Region region in regions)
{
    long totalCostForRegion = 0;
    foreach (Node robot in region.Robots)
    {
        Node shelter = region.SheltersByRobot[robot];
        totalCostForRegion += FindShortestPath(robot, shelter);
    }
    totalCost *= totalCostForRegion;
}
Console.WriteLine(totalCost);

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

            int pathY = location.y + dy;
            int pathX = location.x + dx;

            int previousY = location.y;
            int previousX = location.x;

            while (true)
            {
                if (regionGrid[pathY][pathX] is Node { Type: not NodeType.Path } nextNode)
                {
                    path.ConnectedNodes.Add(nextNode);
                    nextNode.ConnectedPaths.Add(path);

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

long FindShortestPath(Node start, Node end)
{
    PriorityQueue<Node, long> queue = new();
    queue.Enqueue(start, 0);
    Node? currentNode;
    HashSet<Node> visitedNodes = [];
    Dictionary<Node, long> traversalCosts = new()
    {
        [start] = 0
    };
    while (queue.TryDequeue(out currentNode, out long traveledCost) && !Equals(currentNode, end))
    {
        if (!visitedNodes.Add(currentNode))
        {
            continue;
        }
        foreach ((Node nextNode, long cost) in currentNode.ConnectedPaths.Select(p => (p.ConnectedNodes.First(n => !n.Equals(currentNode)), p.Length + 1)))
        {
            if (!visitedNodes.Contains(nextNode) && (!traversalCosts.TryGetValue(nextNode, out long traversalCost) || traversalCost > traveledCost + cost))
            {
                long newPriority = traversalCosts[nextNode] = traveledCost + cost;
                queue.Enqueue(nextNode, newPriority);
            }
        }
    }
    return traversalCosts[end];
}