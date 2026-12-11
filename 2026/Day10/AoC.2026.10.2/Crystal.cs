namespace AoC._2026._10._2
{
    internal class Crystal : IRegionLocation
    {
        public static Crystal Instance => field ??= new Crystal();
        private Crystal()
        { }
    }
}
