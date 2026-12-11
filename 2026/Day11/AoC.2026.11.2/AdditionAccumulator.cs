namespace AoC._2026._11._2
{
    internal class AdditionAccumulator(long incrementionValue, AccumulatorCondition condition) : IAccumulator
    {
        public long IncrementionValue { get; } = incrementionValue;
        AccumulatorCondition Condition { get; } = condition;
        public Func<long, bool> CheckCondition { get; } = condition.Evaluate;

        public IEnumerable<(long lowBound, long highBound)> GetInputRanges((long lowBound, long highBound) range)
        {
            if (range.lowBound > range.highBound)
                yield break;

            if (Condition.Operator == ConditionOperator.None)
            {
                yield return (range.lowBound - IncrementionValue, range.highBound - IncrementionValue);
                yield break;
            }

            var shifted = (
                lowBound: range.lowBound - IncrementionValue,
                highBound: range.highBound - IncrementionValue
            );
            if (Condition.Clamp(shifted, whenTrue: true) is { } trueRange)
                yield return trueRange;

            if (Condition.Clamp(range, whenTrue: false) is { } falseRange)
                yield return falseRange;
        }

        public long GetNewValue(long oldValue) => CheckCondition(oldValue) ? oldValue + IncrementionValue : oldValue;

    }
}
