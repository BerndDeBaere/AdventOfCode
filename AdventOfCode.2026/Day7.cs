using System.Text.RegularExpressions;

namespace AdventOfCode._2026;

public class Day7 : IDay
{
    public void Part1(List<string> inputLines)
    {
        var instructions = inputLines.Select(line => new Instruction(line)).GroupBy(x => x.Code).ToDictionary(x => x.Key, x => x.ToList());
        var firstOrDefault = instructions["SHOVEL"].Select(x => x.GetLocation(instructions, new HashSet<Instruction>())).FirstOrDefault(x => x.HasValue);
        Console.WriteLine($"Result: {firstOrDefault?.x}, {firstOrDefault?.y}");
    }

    public void Part2(List<string> inputLines)
    {
        var allInstructions = inputLines.Select(line => new Instruction(line)).ToList();
        allInstructions.AddRange(GetReverseInstructions(allInstructions));
        var instructions = allInstructions.GroupBy(x => x.Code).ToDictionary(x => x.Key, x => x.OrderBy(o => o.Priority).ToList());
        var firstOrDefault = instructions["X"].Select(x => x.GetLocation(instructions, new HashSet<Instruction>())).FirstOrDefault(x => x.HasValue);
        Console.WriteLine($"Result: {firstOrDefault?.x}, {firstOrDefault?.y}");
    }

    private List<Instruction> GetReverseInstructions(List<Instruction> instructions)
    {
        return instructions.SelectMany(x => x.ReverseInstruction()).ToList();
    }

    private class Instruction
    {
        private readonly Regex _exactLocation = new(@"[A-Z]* is at (\d+),(\d+)");
        private readonly Regex _betweenLocation = new(@"[A-Z]* is between ([A-Z]*) and ([A-Z]*)");
        private readonly Regex _relativeToLocation = new(@"[A-Z]* is ([\-,+]?\d*),([\-,+]?\d*) from ([A-Z]*)");
        private readonly Regex _otherSideOfLocation = new(@"[A-Z]* is mirror from ([A-Z]*) over ([A-Z]*)");

        private string _instruction;
        private (int x, int y)? _location = null;
        public string Code { get; set; }
        public bool IsReverse { get; set; }
        public int Priority { get; set; }

        public Instruction(
            string instruction,
            bool isReverse = false)
        {
            Code = instruction.Split(" ")[0];
            IsReverse = isReverse;
            _instruction = instruction;

            if (_exactLocation.IsMatch(_instruction))
            {
                Priority = 1 + (isReverse ? 4 : 0);
            }

            if (_exactLocation.IsMatch(_instruction))
            {
                Priority = 2 + (isReverse ? 4 : 0);
            }

            if (_exactLocation.IsMatch(_instruction))
            {
                Priority = 3 + (isReverse ? 4 : 0);
            }

            if (_otherSideOfLocation.IsMatch(_instruction))
            {
                Priority = 4 + (isReverse ? 4 : 0);
            }
        }

        public IEnumerable<Instruction> ReverseInstruction()
        {
            var match = _relativeToLocation.Match(_instruction);
            if (match.Success)
            {
                var code = match.Groups[3].Value;
                var x = -1 * int.Parse(match.Groups[1].Value);
                var y = -1 * int.Parse(match.Groups[2].Value);
                yield return new Instruction($"{code} is {x},{y} from {Code}", !IsReverse);
            }
            match = _betweenLocation.Match(_instruction);
            if (match.Success)
            {
                var code1 = match.Groups[1].Value;
                var code2 = match.Groups[2].Value;
                
                yield return new Instruction($"{code1} is mirror from {code2} over {Code}", !IsReverse);
                yield return new Instruction($"{code2} is mirror from {code1} over {Code}", !IsReverse);
            }
        }

        public (int x, int y)? GetLocation(Dictionary<string, List<Instruction>> instructions, HashSet<Instruction> visitedInstructions)
        {
            if (!visitedInstructions.Add(this))
            {
                return null;
            }
            
            Console.WriteLine($"get loction for {Code} with instruction {_instruction}");
            
            if (_location.HasValue)
            {
                return _location;
            }

            var match = _exactLocation.Match(_instruction);
            if (match.Success)
            {
                _location = (int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
                return _location;
            }

            match = _betweenLocation.Match(_instruction);
            if (match.Success)
            {
                var code1 = match.Groups[1].Value;
                var code2 = match.Groups[2].Value;
                if (!(instructions.TryGetValue(code1, out var instruction1) &&
                      instructions.TryGetValue(code2, out var instruction2)))
                {
                    return null;
                }

                var location1 = instruction1.Select(x => x.GetLocation(instructions, visitedInstructions)).FirstOrDefault(x => x.HasValue);
                if (location1 is null)
                {
                    return null;
                }

                var location2 = instruction2.Select(x => x.GetLocation(instructions, visitedInstructions)).FirstOrDefault(x => x.HasValue);
                if (location2 is null)
                {
                    return null;
                }

                _location = ((location1.Value.x + location2.Value.x) / 2, (location1.Value.y + location2.Value.y) / 2);
                return _location;
            }

            match = _relativeToLocation.Match(_instruction);
            if (match.Success)
            {
                var code = match.Groups[3].Value;
                if (!instructions.ContainsKey(code))
                {
                    return null;
                }

                var location = instructions[code].Select(x => x.GetLocation(instructions, visitedInstructions)).FirstOrDefault(x => x.HasValue);
                if (location is null)
                {
                    return null;
                }

                var x = location.Value.x + int.Parse(match.Groups[1].Value);
                var y = location.Value.y + int.Parse(match.Groups[2].Value);
                _location = (x, y);
                return _location;
            }

            match = _otherSideOfLocation.Match(_instruction);
            if (match.Success)
            {
                var code1 = match.Groups[1].Value;
                var code2 = match.Groups[2].Value;
                if (!(instructions.TryGetValue(code1, out var instruction1) &&
                      instructions.TryGetValue(code2, out var instruction2)))
                {
                    return null;
                }

                var location1 = instruction1.Select(x => x.GetLocation(instructions, visitedInstructions)).FirstOrDefault(x => x.HasValue);
                if (location1 is null)
                {
                    return null;
                }

                var mirrorPoint = instruction2.Select(x => x.GetLocation(instructions, visitedInstructions)).FirstOrDefault(x => x.HasValue);
                if (mirrorPoint is null)
                {
                    return null;
                }
                
                var offsetXOverMirrorPoint = mirrorPoint.Value.x - location1.Value.x;
                var offsetYOverMirrorPoint = mirrorPoint.Value.y - location1.Value.y;
                _location = (mirrorPoint.Value.x + offsetXOverMirrorPoint, mirrorPoint.Value.y + offsetYOverMirrorPoint);
                
                return _location;
            }
            
            return (0, 0);
        }
    }
}