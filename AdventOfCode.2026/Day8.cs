using System.Text;

namespace AdventOfCode._2026;

public class Day8: IDay
{
    public void Part1(List<string> inputLines)
    {
        string seed = inputLines[0].Replace("Seed: ", "");
        int start = int.Parse(inputLines[1].Replace("Password start: ",""));
        int lenght= int.Parse(inputLines[2].Replace("Password length: ",""));
        
        int index = 0;
        while (seed.Length < lenght+start)
        {
            string part = string.Join("",seed.Substring(index,index+1).Reverse());
            seed += part;
            index += 1;
        }
        Console.WriteLine(string.Join("",seed.Skip(start-1).Take(lenght)));
    }

    public void Part2(List<string> inputLines)
    {
        throw new NotImplementedException();
    }
}