namespace AoC._2026._11._2
{
    internal class DecrementAccumulator(long decrementionValue, AccumulatorCondition condition) : IAccumulator
    {
        public long DecrementionValue { get; } = decrementionValue;
        AccumulatorCondition Condition { get; } = condition;
        public Func<long, bool> CheckCondition { get; } = condition.Evaluate;
        public long GetNewValue(long oldValue) => CheckCondition(oldValue) ? DecrementionValue - oldValue : oldValue;

        public IEnumerable<(long lowBound, long highBound)> GetInputRanges((long lowBound, long highBound) range)
        {
            if (range.lowBound > range.highBound)
                yield break;

            if (Condition.Operator == ConditionOperator.None)
            {
                yield return (
                    lowBound: DecrementionValue - range.highBound,
                    highBound: DecrementionValue - range.lowBound); 
                yield break;
            }

            var shifted = (
                lowBound: DecrementionValue - range.highBound,
                highBound: DecrementionValue - range.lowBound
            );
            if (Condition.Clamp(shifted, whenTrue: true) is { } trueRange)
                yield return trueRange;

            if (Condition.Clamp(range, whenTrue: false) is { } falseRange)
                yield return falseRange;
        }
    }
}
