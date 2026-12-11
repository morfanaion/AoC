namespace AoC._2026._11._2
{
    internal interface IAccumulator
    {
        long GetNewValue(long oldValue);

        IEnumerable<(long lowBound, long highBound)> GetInputRanges((long lowBound, long highBound) range);
    }
}
