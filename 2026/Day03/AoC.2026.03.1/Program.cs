bool[][] forest = File.ReadAllLines("input.txt")
    .Select(line => line.Select(c => c == '#').ToArray())
    .ToArray();

int numSquares = 0;
for(int y = 0; y < forest.Length; y++)
{
    for (int x = 0; x < forest[y].Length; x++)
    {
        if(!forest[y][x])
        {
            continue;
        }
        for(int x2 = x + 1; x2 < forest[y].Length && y + (x2 - x) < forest.Length; x2++)
        {
            int diff = x2 - x;
            if (forest[y][x + diff] && forest[y + diff][x] && forest[y + diff][x + diff])
            {
                numSquares++;
            }
        }
    }
}
Console.WriteLine(numSquares);