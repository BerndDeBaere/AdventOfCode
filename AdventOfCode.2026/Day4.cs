using System.Text;

namespace AdventOfCode._2026;

public class Day4 : IDay
{
    private readonly char[] _allowedColors = ['r', 'o', 'y', 'g', 'b', 'v'];

    public void Part1(List<string> inputLines)
    {
        var totalCount = 0;
        foreach (var input in inputLines)
        {
            Dictionary<char, List<int>> charIndexes = new Dictionary<char, List<int>>();
            foreach (var c in input.Index())
            {
                if (c.Item == '?')
                {
                    continue;
                }

                if (charIndexes.ContainsKey(c.Item))
                {
                    charIndexes[c.Item].Add(c.Index);
                }
                else
                {
                    charIndexes.Add(c.Item, new List<int> { c.Index });
                }
            }

            var maxLenght = 0;
            for (int i = 1; i <= input.Length; i++)
            {
                HashSet<int> takenIndexes = new HashSet<int>();
                bool success = true;
                foreach (var c in charIndexes)
                {
                    var neededIndexes = c.Value.Select(x => x % i).Distinct().ToHashSet();
                    if (takenIndexes.Overlaps(neededIndexes))
                    {
                        success = false;
                        break;
                    }

                    takenIndexes.UnionWith(neededIndexes);
                }

                if (success)
                {
                    maxLenght = i;
                    break;
                }
            }

            totalCount += maxLenght;
        }

        Console.WriteLine($"Totale aantal instructies: {totalCount}");
    }

    public void Part2(List<string> inputLines)
    {
        var input = string.Join("", inputLines);

        Dictionary<char, List<int>> charIndexes = new Dictionary<char, List<int>>();
        foreach (var c in input.Index())
        {
            if (c.Item == '?')
            {
                continue;
            }

            if (charIndexes.ContainsKey(c.Item))
            {
                charIndexes[c.Item].Add(c.Index);
            }
            else
            {
                charIndexes.Add(c.Item, new List<int> { c.Index });
            }
        }

        var maxLenght = 0;
        for (int i = 1; i <= input.Length; i++)
        {
            HashSet<int> takenIndexes = new HashSet<int>();
            bool success = true;
            foreach (var c in charIndexes)
            {
                var neededIndexes = c.Value.Select(x => x % i).Distinct().ToHashSet();
                if (takenIndexes.Overlaps(neededIndexes))
                {
                    success = false;
                    break;
                }

                takenIndexes.UnionWith(neededIndexes);
            }

            if (success)
            {
                maxLenght = i;
                break;
            }
        }

        Console.WriteLine($"Totale aantal instructies: {maxLenght}");
    }
}