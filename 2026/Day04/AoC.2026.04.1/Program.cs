using AoC._2026._04._1;

int totalNumInstructions = 0;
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
        colorPositions[Color.Red] = new List<int>();
    }
    bool patternDone = false;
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
            patternDone = true;
            break;
        }
    }
}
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