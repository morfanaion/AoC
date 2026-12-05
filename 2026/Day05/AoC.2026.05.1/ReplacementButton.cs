namespace AoC._2026._05._1
{
    internal class ReplacementButton : IButton
    {
        private readonly string _replacementValue;
        private readonly string _valueToReplace;
        public ReplacementButton(int valueToReplace, int replacementValue)
        {
            _valueToReplace = valueToReplace.ToString();
            _replacementValue = replacementValue.ToString();
        }
        public int Press(int currentValue)
        {
            string temp = currentValue.ToString();
            temp = temp.Replace(_valueToReplace, _replacementValue);
            return int.Parse(temp);
        }
    }
}
