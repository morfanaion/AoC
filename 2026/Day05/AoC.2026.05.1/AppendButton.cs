namespace AoC._2026._05._1
{
    internal class AppendButton : IButton
    {
        private readonly int _valueToAppend;
        private readonly int _multiplier;
        public AppendButton(int valueToAppend)
        {
            _valueToAppend = valueToAppend;
            int value = valueToAppend;
            _multiplier = 1;
            while (value > 0)
            {
                _multiplier *= 10;
                value /= 10;
            }
        }
        public int Press(int currentValue) => currentValue * _multiplier + _valueToAppend;
    }
}
