namespace AoC._2026._10._1
{
    internal class Crystal : IRegionLocation
    {
        public static Crystal Instance => field ??= new Crystal();
        private Crystal()
        { }
    }
}
