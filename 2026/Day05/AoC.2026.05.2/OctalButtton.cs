namespace AoC._2026._05._2
{
    internal class OctalButton : IButton
    {
        public int Press(int currentValue)
        {
            int result = int.Parse(Convert.ToString(currentValue, 8));
            if (result > 9999)
            {
                return currentValue;
            }
            return result;
        }
    }
}
