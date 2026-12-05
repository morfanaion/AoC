namespace AoC._2026._05._1
{
    internal class MultiplierButton : IButton
    {
        private readonly int _multiplier;
        public MultiplierButton(int multiplier)
        {
            _multiplier = multiplier;
        }
        public int Press(int currentValue) => currentValue * _multiplier;
    }
}
