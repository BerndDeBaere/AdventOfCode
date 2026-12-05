using System.Text.RegularExpressions;

namespace AdventOfCode._2026;

public class Day5 : IDay
{
    public void Part1(List<string> inputLines)
    {
        var instructions = inputLines.First().Split(' ').Select(x => new Instruction(x)).ToList();
        HashSet<int> results = new HashSet<int>();
        foreach (var instruction1 in instructions)
        foreach (var instruction2 in instructions)
        foreach (var instruction3 in instructions)
        {
            int test = instruction3.Execute(instruction2.Execute(instruction1.Execute(0)));
            results.Add(test);
        }

        Console.WriteLine(results.Sum());
    }

    public void Part2(List<string> inputLines)
    {
        var instructions = inputLines.First().Split(' ').Select(x => new Instruction(x)).ToList();
        HashSet<int> results = AddEveryInstruction(0, instructions, new HashSet<int>());
        Console.WriteLine(results.Sum());
    }

    private HashSet<int> AddEveryInstruction(int startingValue, List<Instruction> instructions, HashSet<int> knownResults)
    {
        HashSet<int> newValues = new HashSet<int>();
        foreach (var instruction in instructions)
        {
            var screen = instruction.Execute(startingValue);
            if (screen <= 9999)
            {
                newValues.Add(screen);
            }
        }

        foreach (var newValue in newValues)
        {
            if (knownResults.Add(newValue))
            {
                knownResults.UnionWith(AddEveryInstruction(newValue, instructions, knownResults));
            }
        }
        return knownResults;
    }

    private class Instruction
    {
        Regex replaceNumberRegex = new Regex(@"\[(\d+)->(\d+)\]");
        Regex divideNumberRegex = new Regex(@"\[\/(\d+)\]");
        Regex multiplyNumberRegex = new Regex(@"\[\*(\d+)\]");
        Regex addNumberRegex = new Regex(@"\[(\d+)\]");

        private enum Operator
        {
            AddNumber,
            Backspace,
            MultiplyNumber,
            DivideNumber,
            ReplaceNumber,
            OctDec,
            NoOp
        }

        private Operator op;
        private int Var1 = 0;
        private int Var2 = 0;

        public Instruction()
        {
            op = Operator.NoOp;
        }

        public Instruction(string instruction)
        {
            switch (instruction)
            {
                case "[oct]":
                    op = Operator.OctDec;
                    break;
                case "[bksp]":
                    op = Operator.Backspace;
                    break;
                default:
                    var match = replaceNumberRegex.Match(instruction);
                    if (match.Success)
                    {
                        op = Operator.ReplaceNumber;
                        Var1 = int.Parse(match.Groups[1].Value);
                        Var2 = int.Parse(match.Groups[2].Value);
                        break;
                    }

                    match = multiplyNumberRegex.Match(instruction);
                    if (match.Success)
                    {
                        op = Operator.MultiplyNumber;
                        Var1 = int.Parse(match.Groups[1].Value);
                        break;
                    }

                    match = divideNumberRegex.Match(instruction);
                    if (match.Success)
                    {
                        op = Operator.DivideNumber;
                        Var1 = int.Parse(match.Groups[1].Value);
                        break;
                    }

                    match = addNumberRegex.Match(instruction);
                    if (match.Success)
                    {
                        op = Operator.AddNumber;
                        Var1 = int.Parse(match.Groups[1].Value);
                    }

                    break;
            }
        }

        public int Execute(int input)
        {
            switch (op)
            {
                case Operator.AddNumber:
                    return input * 10 + Var1;
                case Operator.Backspace:
                    return input / 10;
                case Operator.MultiplyNumber:
                    return input * Var1;
                case Operator.DivideNumber:
                    return input / Var1;
                case Operator.ReplaceNumber:
                    return int.Parse(input.ToString().Replace(Var1.ToString(), Var2.ToString()));
                case Operator.OctDec:
                    return Convert.ToInt32(Convert.ToString(input, 8));
            }

            return input;
        }
    }
}