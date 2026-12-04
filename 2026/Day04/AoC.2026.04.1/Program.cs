using AoC._2026._04._1;
using System.Diagnostics;

int totalNumInstructions = 0;
Stopwatch sw = new();
sw.Start();
foreach (Color[] barcode in File.ReadAllLines("input.txt").Select(line => line.Select(CharToColor).ToArray()))
{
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
    if (colorPositions.Count == 0)
    {
        totalNumInstructions += 1;
        continue;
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
            if(!patternHolds)
            {
                break;
            }
        }
        if ((patternHolds))
        {
            totalNumInstructions += patternLength;
            break;
        }
    }
}
sw.Stop();
Console.WriteLine($"Time: {sw.ElapsedMilliseconds} ms");
Console.WriteLine(totalNumInstructions);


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