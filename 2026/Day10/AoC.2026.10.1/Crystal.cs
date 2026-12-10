namespace AoC._2026._10._1
{
    internal class Crystal
    {
        public static Crystal Instance => field ??= new Crystal();
        private Crystal()
        { }
    }
}
