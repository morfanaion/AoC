namespace AoC._2026._05._1
{
    internal class OctalButton : IButton
    {
        public int Press(int currentValue) => int.Parse(Convert.ToString(currentValue, 8));
    }
}
