namespace AoC._2026._11._1
{
    internal interface IAccumulator
    {
        long GetNewValue(long oldValue);

        IEnumerable<long> GetPossibleInputValues(long output);
    }
}
