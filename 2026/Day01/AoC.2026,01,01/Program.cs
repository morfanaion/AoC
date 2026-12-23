long result = 1;
foreach(long id in File.ReadAllLines("input.txt").Select(long.Parse).GroupBy(l => l).OrderByDescending(g => g.Count()).Select(g => g.Key).Take(3))
{
    Console.WriteLine($"Found {id}");
    result *= id;
}
Console.WriteLine($"Result: {result}");