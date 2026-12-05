namespace AoC._2026._05._2
{
    internal class MultiplierButton : IButton
    {
        private readonly int _multiplier;
        public MultiplierButton(int multiplier)
        {
            _multiplier = multiplier;
        }
        public int Press(int currentValue)
        {
            int result = currentValue * _multiplier;
            if (result > 9999)
            {
                return currentValue;
            }
            return result;
        }
    }
}
