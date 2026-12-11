namespace AoC._2026._11._1
{
    internal class DecrementAccumulator(long decrementionValue, Func<long, bool> checkCondition) : IAccumulator
    {
        public long DecrementionValue { get; } = decrementionValue;
        public Func<long, bool> CheckCondition { get; } = checkCondition;
        public long GetNewValue(long oldValue) => CheckCondition(oldValue) ? DecrementionValue - oldValue : oldValue;

        public IEnumerable<long> GetPossibleInputValues(long output)
        {
            if (!CheckCondition(output))
            {
                yield return output;
            }
            long originalValueIfCalculated = DecrementionValue - output;
            if (CheckCondition(originalValueIfCalculated))
            {
                yield return originalValueIfCalculated;
            }
        }
    }
}
