bool[][] forest = File.ReadAllLines("input.txt")
    .Select(line => line.Select(c => c == '#').ToArray())
    .ToArray();

int numSquares = 0;
for (int y = 0; y < forest.Length; y++)
{
    for (int x = 0; x < forest[y].Length; x++)
    {
        if (!forest[y][x])
        {
            continue;
        }
        for(int y2 = y; y2 < forest.Length && x - (y2 - y) >=0 ; y2++)
        {
            for (int x2 = x + 1; x2 < forest[y].Length && y2 + (x2 - x) < forest.Length; x2++)
            {
                int diffx = x2 - x;
                int diffy = y2 - y;
                int x3 = x2 - diffy;
                int y3 = y2 + diffx;
                int x4 = x - diffy;
                int y4 = y + diffx;
                if (forest[y2][x2] && forest[y3][x3] && forest[y4][x4])
                {
                    numSquares++;
                }
            }
        }
    }
}
Console.WriteLine(numSquares);