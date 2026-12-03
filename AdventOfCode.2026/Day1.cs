namespace AdventOfCode._2026;

public class Day1: IDay
{
    public void Part1()
    {
        List<int> lines = File.ReadAllLines("Input/Day1_1.txt").Select(int.Parse).ToList();
        var groups = lines.GroupBy(x => x).Select(x => new {ID = x.Key, Count = x.Count()}).ToList();
        var multiply = 1;
        foreach (var grouping in groups.OrderByDescending(x => x.Count).Take(3))
        {
            Console.WriteLine(grouping.ID + " " + grouping.Count);
            multiply *= grouping.ID;
        }
        Console.WriteLine(multiply);
        
    }
    public void Part2()
    {
        List<int> lines = File.ReadAllLines("Input/Day1_2.txt").Select(int.Parse).ToList();
        var groups = lines.GroupBy(x => x).Select(x => new {ID = x.Key, Count = x.Count()}).ToList();
        var multiply = 1;
        foreach (var grouping in groups.OrderBy(x => x.Count).Take(3))
        {
            Console.WriteLine(grouping.ID + " " + grouping.Count);
            multiply *= grouping.ID;
        }
        Console.WriteLine(multiply);
        
    }
}