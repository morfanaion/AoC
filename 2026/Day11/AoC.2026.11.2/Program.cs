using AoC._2026._11._1;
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
Dictionary<(int id, long outputValue), long> cache = new Dictionary<(int id, long outputValue), long>();

Console.WriteLine(countSolutions(accumulators.Count - 1, startValue));

Func<long, bool> GetComparer(Match match)
{
    switch(match.Groups["comparer"].Value)
    {
        case "<":
            long lesserThanValue = long.Parse(match.Groups["compareValue"].Value);
            return value => value < lesserThanValue;
        case ">":
            long greatedThanValue = long.Parse(match.Groups["compareValue"].Value);
            return value => value > greatedThanValue;
        default:
            return _ => true;
    }
}

long countSolutions(int id, long outputValue)
{
    if(!cache.TryGetValue((id, outputValue), out long count))
    {
        count = 0;
        foreach(long inputValue in accumulators[id].GetPossibleInputValues(outputValue))
        {
            if(id > 0)
            {
                count += countSolutions(id - 1, inputValue);
            }
            else
            {
                count++;
            }
        }
        cache[(id, outputValue)] = count;
    }
    return count;
}