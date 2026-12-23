namespace AoC._2026._05._2
{
    internal class DividerButton : IButton
    {
        private readonly int _divisor;
        public DividerButton(int divisor)
        {
            _divisor = divisor;
        }
        public int Press(int currentValue) => currentValue / _divisor;
    }
}
