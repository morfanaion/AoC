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
        for(int y2 = y; y2 < forest.Length; y2++)
        {
            for (int x2 = x + 1; x2 < forest[y].Length; x2++)
            {
                if(!WithinBounds(x, y, x2, y2, out int x3, out int y3, out int x4, out int y4))
                {
                    continue;
                }
                if (forest[y2][x2] && forest[y3][x3] && forest[y4][x4])
                {
                    numSquares++;
                }
                else
                {
                    int p = 0;
                }
            }
        }
        
    }
}
bool WithinBounds(int x, int y, int x2, int y2, out int x3, out int y3, out int x4, out int y4)
{
    int diffx = x2 - x;
    int diffy = y2 - y;
    x3 = x2 - diffy;
    y3 = y2 + diffx;
    x4 = x - diffy;
    y4 = y + diffx;
    return x >=0 && x < forest[0].Length 
        && y >=0 && y < forest.Length 
        && x2 >= 0 && x2 < forest[0].Length
        && y2 >= 0 && y2 < forest.Length
        && x3 >= 0 && x3 < forest[0].Length 
        && y3 >= 0 && y3 < forest.Length 
        && x4 >= 0 && x4 < forest[0].Length 
        && y4 >= 0 && y4 < forest.Length;
}
Console.WriteLine(numSquares);