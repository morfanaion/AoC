namespace AoC._2026._11._1
{
    internal class AdditionAccumulator(long incrementionValue, Func<long, bool> checkCondition) : IAccumulator
    {
        public long IncrementionValue { get; } = incrementionValue;
        public Func<long, bool> CheckCondition { get; } = checkCondition;
        public long GetNewValue(long oldValue) => CheckCondition(oldValue) ? oldValue + IncrementionValue : oldValue;

        public IEnumerable<long> GetPossibleInputValues(long output)
        {
            if (!CheckCondition(output))
            {
                yield return output;
            }
            long originalValueIfCalculated = output - IncrementionValue;
            if (CheckCondition(originalValueIfCalculated))
            {
                yield return originalValueIfCalculated;
            }
        }
    }
}
