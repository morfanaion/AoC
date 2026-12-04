using AoC._2026._04._2;
using System.Diagnostics;
Stopwatch sw = new();
sw.Start();
Color[] barcode = string.Join("", File.ReadAllLines("input.txt")).Select(CharToColor).ToArray();
Dictionary<Color, List<int>> colorPositions = new Dictionary<Color, List<int>>();
for (int i = 0; i < barcode.Length; i++)
{
    if (barcode[i] == Color.Unknown)
    {
        continue;
    }
    if (!colorPositions.ContainsKey(barcode[i]))
    {
        colorPositions[barcode[i]] = new List<int>();
    }
    colorPositions[barcode[i]].Add(i);
}
bool patternDone = false;
if (colorPositions.Count == 0)
{
    Console.WriteLine(1);
    patternDone = true;
}
for (int patternLength = colorPositions.Count; patternLength <= barcode.Length; patternLength++)
{
    Color[] pattern = Enumerable.Repeat(Color.Unknown, patternLength).ToArray();
    bool patternHolds = true;
    foreach (Color color in colorPositions.Keys)
    {
        foreach (int idx in colorPositions[color])
        {
            int idxInPattern = idx % patternLength;
            if (pattern[idxInPattern] != Color.Unknown && pattern[idxInPattern] != color)
            {
                patternHolds = false;
                break;
            }
            pattern[idxInPattern] = color;
        }
        if (!patternHolds)
        {
            break;
        }
    }
    if ((patternHolds))
    {
        Console.WriteLine(patternLength);
        patternDone = true;
        break;
    }
}
if (!patternDone)
{
    Console.WriteLine("No pattern found");
}
sw.Stop();
Console.WriteLine($"Time: {sw.ElapsedMilliseconds} ms");

Color CharToColor(char c)
{
    return c switch
    {
        'r' => Color.Red,
        'o' => Color.Orange,
        'y' => Color.Yellow,
        'g' => Color.Green,
        'b' => Color.Blue,
        'v' => Color.Violet,
        _ => Color.Unknown
    };
}