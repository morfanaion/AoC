namespace AoC._2026._11._2
{
    internal readonly record struct AccumulatorCondition(ConditionOperator Operator, long Threshold)
    {
        public bool Evaluate(long value) => Operator switch
        {
            ConditionOperator.None => true,
            ConditionOperator.LessThan => value < Threshold,
            ConditionOperator.GreaterThan => value > Threshold,
            _ => throw new ArgumentOutOfRangeException(nameof(Operator))
        };

        public (long lowBound, long highBound)? Clamp((long lowBound, long highBound) range, bool whenTrue)
        {
            long low = range.lowBound;
            long high = range.highBound;

            if (Operator == ConditionOperator.None)
                return whenTrue ? (low <= high ? (low, high) : null) : null;

            if (Operator == ConditionOperator.LessThan)
            {
                // Waar: x < Threshold  <=>  x <= Threshold - 1
                // Onwaar: x >= Threshold
                if (whenTrue)
                    high = Math.Min(high, Threshold - 1);
                else
                    low = Math.Max(low, Threshold);
            }
            else if (Operator == ConditionOperator.GreaterThan)
            {
                // Waar: x > Threshold  <=>  x >= Threshold + 1
                // Onwaar: x <= Threshold
                if (whenTrue)
                    low = Math.Max(low, Threshold + 1);
                else
                    high = Math.Min(high, Threshold);
            }

            return low <= high ? (low, high) : null;
        }
    }
}
