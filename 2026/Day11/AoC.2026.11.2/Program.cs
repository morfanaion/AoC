using AoC._2026._11._2;
using System.Text.RegularExpressions;

List<IAccumulator> accumulators = new List<IAccumulator>();
Regex incrementRegex = RegexHelper.IncrementerRegex();
Regex decrementRegex = RegexHelper.DecrementerRegex();
foreach (string line in File.ReadAllLines("input.txt"))
{
    Match match = incrementRegex.Match(line);
    if (match.Success)
    {
        long increment = long.Parse(match.Groups["increment"].Value);
        accumulators.Add(new AdditionAccumulator(increment, GetComparer(match)));
        continue;
    }
    match = decrementRegex.Match(line);
    if (match.Success)
    {
        long decrement = long.Parse(match.Groups["decrement"].Value);
        accumulators.Add(new DecrementAccumulator(decrement, GetComparer(match)));
        continue;
    }
}
long startValue = 2026;

Console.WriteLine(CalculateNumStartValues(accumulators, startValue));
//Console.WriteLine(countSolutions(accumulators.Count - 1, startValue));

AccumulatorCondition GetComparer(Match match)
{
    switch(match.Groups["comparer"].Value)
    {
        case "<":
            long lesserThanValue = long.Parse(match.Groups["compareValue"].Value);
            return new AccumulatorCondition(ConditionOperator.LessThan, lesserThanValue);
        case ">":
            long greatedThanValue = long.Parse(match.Groups["compareValue"].Value);
            return new AccumulatorCondition(ConditionOperator.GreaterThan, greatedThanValue);
        default:
            return new AccumulatorCondition(ConditionOperator.None, 0);
    }
}

long CalculateNumStartValues(List<IAccumulator> accumulators, long startValue)
{
    List<IAccumulator> reversedAccumulators = [.. accumulators];
    reversedAccumulators.Reverse();
    List<(long lowBound, long highBound)> currentRanges = [(startValue, startValue)];
    List<(long lowBound, long highBound)> resultingRanges = new List<(long lowBound, long highBound)>();
    foreach (IAccumulator accumalator in reversedAccumulators)
    {
        foreach ((long lowBound, long highBound) range in currentRanges)
        {
            resultingRanges.AddRange(accumalator.GetInputRanges(range));
        }
        currentRanges = MergeRanges(resultingRanges);
        resultingRanges.Clear();
    }
    long count = 0;
    foreach (var range in currentRanges)
    {
        count += range.highBound - range.lowBound + 1;
    }
    return count;
}

List<(long lowBound, long highBound)> MergeRanges(List<(long lowBound, long highBound)> resultingRanges)
{
    if (resultingRanges.Count == 0)
        return new List<(long lowBound, long highBound)>();

    resultingRanges.Sort((a, b) => a.lowBound.CompareTo(b.lowBound));
    List<(long lowBound, long highBound)> mergedRanges = new List<(long lowBound, long highBound)>();
    (long lowBound, long highBound) currentRange = resultingRanges[0];

    for (int i = 1; i < resultingRanges.Count; i++)
    {
        var range = resultingRanges[i];
        if (range.lowBound <= currentRange.highBound + 1)
        {
            currentRange.highBound = Math.Max(currentRange.highBound, range.highBound);
        }
        else
        {
            mergedRanges.Add(currentRange);
            currentRange = range;
        }
    }
    mergedRanges.Add(currentRange);
    return mergedRanges;
}