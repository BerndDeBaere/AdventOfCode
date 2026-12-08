using System.Text.RegularExpressions;

namespace AdventOfCode._2026;

public class Day7 : IDay
{
    public void Part1(List<string> inputLines)
    {
        var instructions = inputLines.Select(line => new Instruction(line)).GroupBy(x => x.SolvesFor).ToDictionary(x => x.Key, x => x.ToList());
        var firstOrDefault = instructions["SHOVEL"].Select(x => x.GetLocation(instructions, new HashSet<Instruction>()))
            .FirstOrDefault(x => x.HasValue);
        Console.WriteLine($"Result: {firstOrDefault?.x}, {firstOrDefault?.y}");
    }

    public void Part2(List<string> inputLines)
    {
        var allInstructions = inputLines.Select(line => new Instruction(line)).ToList();
        allInstructions.AddRange(GetReverseInstructions(allInstructions));
        allInstructions.AddRange(GetEquals(allInstructions));
        // allInstructions.AddRange(GetReverseInstructions(allInstructions));
        var instructions = allInstructions.GroupBy(x => x.SolvesFor).ToDictionary(x => x.Key, x => x.OrderBy(o => o.Prio).ToList());
        var firstOrDefault = instructions["X"].Select(x => x.GetLocation(instructions, new HashSet<Instruction>())).FirstOrDefault(x => x.HasValue);
        Console.WriteLine($"Result: {firstOrDefault?.x}, {firstOrDefault?.y}");
    }


    private List<Instruction> GetReverseInstructions(List<Instruction> instructions)
    {
        return instructions.SelectMany(x => x.ReverseInstruction()).ToList();
    }

    private List<Instruction> GetEquals(List<Instruction> instructions)
    {
        return instructions.Join(
            instructions,
            x => true,
            x => true,
            (
                x,
                y) => x != y ? x.GetEquals(y) : []
        ).SelectMany(x => x).ToList();
    }

    private class Instruction
    {
        public InstructionType Type { get; set; }
        public string SolvesFor { get; set; }

        public string MirrorPoint { get; set; }
        public string MirrorLocation { get; set; }

        public (string, string) Between { get; set; }
        public (int, int) Offset { get; set; }
        public string OffsetLocation { get; set; }
        public (int x, int y)? SolvedLocation { get; set; }
        public string EqualsTo { get; set; }

        public int Prio => Type switch
        {
            InstructionType.ExactLocation => 1,
            InstructionType.Equal => 2,
            InstructionType.OffsetToLocation => 3,
            InstructionType.BetweenLocation => 4,
            InstructionType.Mirror => 5,
            _ => throw new ArgumentOutOfRangeException()
        };

        public Instruction(string instruction)
        {
            var match = _exactLocation.Match(instruction);
            if (match.Success)
            {
                Type = InstructionType.ExactLocation;
                SolvesFor = match.Groups[1].Value;
                SolvedLocation = (int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value));
                return;
            }

            match = _betweenLocation.Match(instruction);
            if (match.Success)
            {
                Type = InstructionType.BetweenLocation;
                SolvesFor = match.Groups[1].Value;
                Between = (match.Groups[2].Value, match.Groups[3].Value);
                return;
            }

            match = _relativeToLocation.Match(instruction);
            if (match.Success)
            {
                Type = InstructionType.OffsetToLocation;
                SolvesFor = match.Groups[1].Value;
                Offset = (int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value));
                OffsetLocation = match.Groups[4].Value;
            }
        }

        public List<Instruction> GetEquals(Instruction instruction)
        {
            var equalInstruction = new List<Instruction>();
            if (instruction.Type == InstructionType.OffsetToLocation && Type == InstructionType.OffsetToLocation)
            {
                if (OffsetLocation == instruction.OffsetLocation &&
                    Offset.Item1 == instruction.Offset.Item1 &&
                    Offset.Item2 == instruction.Offset.Item2 &&
                    SolvesFor != instruction.SolvesFor)
                {
                    equalInstruction.Add(CreateEqual(SolvesFor, instruction.SolvesFor));
                    return equalInstruction;
                }

                if (SolvesFor == instruction.OffsetLocation &&
                    Offset.Item1 == instruction.Offset.Item1 * -1 &&
                    Offset.Item2 == instruction.Offset.Item2 * -1 &&
                    OffsetLocation != instruction.SolvesFor &&
                    SolvesFor != instruction.OffsetLocation
                   )
                {
                    equalInstruction.Add(CreateEqual(OffsetLocation, instruction.SolvesFor));
                    equalInstruction.Add(CreateEqual(instruction.SolvesFor, OffsetLocation));
                    return equalInstruction;
                }

                if (SolvesFor == instruction.SolvesFor &&
                    OffsetLocation != instruction.OffsetLocation &&
                    Offset.Item1 == instruction.Offset.Item1 &&
                    Offset.Item2 == instruction.Offset.Item2)
                {
                    equalInstruction.Add(CreateEqual(OffsetLocation, instruction.OffsetLocation));
                    return equalInstruction;
                }
            }
            
            if (instruction.Type == InstructionType.BetweenLocation && Type == InstructionType.BetweenLocation)
            {
                if(Between.Item1 == instruction.Between.Item1 &&
                   Between.Item2 == instruction.Between.Item2 ||
                   Between.Item1 == instruction.Between.Item2 &&
                   Between.Item2 == instruction.Between.Item1)
                {
                    equalInstruction.Add(CreateEqual(SolvesFor, instruction.SolvesFor));
                    return equalInstruction;
                }
                
            }

            return [];
        }

        public Instruction(InstructionType type)
        {
            Type = type;
        }

        public Instruction CreateEqual(
            string solvesFor,
            string equalsTo)
            => new Instruction(InstructionType.Equal)
            {
                SolvesFor = solvesFor,
                EqualsTo = equalsTo
            };

        public Instruction CreateOffset(
            string solvesFor,
            string offsetLocation,
            (int x, int y) offset) => new Instruction(InstructionType.OffsetToLocation)
        {
            SolvesFor = solvesFor,
            OffsetLocation = offsetLocation,
            Offset = offset
        };

        public Instruction CreateMirror(
            string solvesFor,
            string mirrorPoint,
            string mirrorLocation)
            => new Instruction(InstructionType.Mirror)
            {
                SolvesFor = solvesFor,
                MirrorPoint = mirrorPoint,
                MirrorLocation = mirrorLocation
            };

        public IEnumerable<Instruction> ReverseInstruction()
        {
            switch (Type)
            {
                case InstructionType.Equal:
                    yield return CreateEqual(EqualsTo, SolvesFor);
                    break;
                case InstructionType.OffsetToLocation:
                    yield return CreateOffset(
                        OffsetLocation,
                        SolvesFor,
                        (Offset.Item1 * -1, Offset.Item2 * -1)
                    );
                    break;
                case InstructionType.BetweenLocation:
                    yield return CreateMirror(
                        Between.Item1,
                        SolvesFor,
                        Between.Item2
                    );
                    yield return CreateMirror(
                        Between.Item2,
                        SolvesFor,
                        Between.Item1
                    );
                    break;
            }
        }

        public (int x, int y)? GetLocation(
            Dictionary<string, List<Instruction>> instructions,
            HashSet<Instruction> visitedInstructions)
        {
            if (SolvedLocation.HasValue)
            {
                return SolvedLocation;
            }

            if (visitedInstructions.Contains(this))
            {
                return null;
            }

            switch (Type)
            {
                case InstructionType.Equal:
                    if (instructions.TryGetValue(EqualsTo, out var equalsToInstructions))
                    {
                        var visited = new HashSet<Instruction>(visitedInstructions) { this };
                        var equalsSolution = equalsToInstructions.Select(x => x.GetLocation(instructions, visited))
                            .FirstOrDefault(x => x.HasValue);
                        if (equalsSolution.HasValue)
                        {
                            SolvedLocation = equalsSolution;
                        }
                    }

                    break;
                case InstructionType.BetweenLocation:
                    var betweenSolution = GetLocationForBetween(instructions, visitedInstructions);
                    if (betweenSolution.HasValue)
                    {
                        SolvedLocation = betweenSolution;
                    }

                    break;
                case InstructionType.OffsetToLocation:
                    var offsetSolution = GetLocationFromOffset(instructions, visitedInstructions);
                    if (offsetSolution.HasValue)
                    {
                        SolvedLocation = offsetSolution;
                    }

                    break;
                case InstructionType.Mirror:
                    var mirrorSolution = SolveForMirror(instructions, visitedInstructions);
                    if (mirrorSolution.HasValue)
                    {
                        SolvedLocation = mirrorSolution;
                    }

                    break;
            }


            return SolvedLocation;
        }

        private (int x, int y)? SolveForMirror(
            Dictionary<string, List<Instruction>> instructions,
            HashSet<Instruction> visitedInstructions)
        {
            if (!(instructions.TryGetValue(MirrorPoint, out var mirrorPointInstructions) &&
                  instructions.TryGetValue(MirrorLocation, out var mirrorLocationInstructions)))
            {
                return null;
            }

            var visited1 = new HashSet<Instruction>(visitedInstructions) { this };
            var mirrorLocation = mirrorLocationInstructions.Select(x => x.GetLocation(instructions, visited1)).FirstOrDefault(x => x.HasValue);
            if (mirrorLocation is null)
            {
                return null;
            }

            var visited2 = new HashSet<Instruction>(visitedInstructions) { this };
            var mirrorPoint = mirrorPointInstructions.Select(x => x.GetLocation(instructions, visited2)).FirstOrDefault(x => x.HasValue);
            if (mirrorPoint is null)
            {
                return null;
            }

            var offsetXOverMirrorPoint = mirrorPoint.Value.x - mirrorLocation.Value.x;
            var offsetYOverMirrorPoint = mirrorPoint.Value.y - mirrorLocation.Value.y;
            return (mirrorPoint.Value.x + offsetXOverMirrorPoint, mirrorPoint.Value.y + offsetYOverMirrorPoint);
        }

        private (int x, int y)? GetLocationFromOffset(
            Dictionary<string, List<Instruction>> instructions,
            HashSet<Instruction> visitedInstructions)
        {
            var visited = new HashSet<Instruction>(visitedInstructions) { this };
            var location = instructions[OffsetLocation].Select(x => x.GetLocation(instructions, visited)).FirstOrDefault(x => x.HasValue);
            if (location is null)
            {
                return null;
            }

            return (location.Value.x + Offset.Item1, location.Value.y + Offset.Item2);
        }

        private (int x, int y)? GetLocationForBetween(
            Dictionary<string, List<Instruction>> instructions,
            HashSet<Instruction> visitedInstructions)
        {
            if (!(instructions.TryGetValue(Between.Item1, out var instruction1) &&
                  instructions.TryGetValue(Between.Item2, out var instruction2)))
            {
                return null;
            }

            var visited1 = new HashSet<Instruction>(visitedInstructions) { this };
            var location1 = instruction1.Select(x => x.GetLocation(instructions, visited1)).FirstOrDefault(x => x.HasValue);
            if (location1 is null)
            {
                return null;
            }

            var visited2 = new HashSet<Instruction>(visitedInstructions) { this };
            var location2 = instruction2.Select(x => x.GetLocation(instructions, visited2)).FirstOrDefault(x => x.HasValue);
            if (location2 is null)
            {
                return null;
            }

            return ((location1.Value.x + location2.Value.x) / 2, (location1.Value.y + location2.Value.y) / 2);
        }


        public enum InstructionType
        {
            ExactLocation,
            BetweenLocation,
            OffsetToLocation,
            Mirror,
            Equal
        }

        private readonly Regex _exactLocation = new(@"([A-Z]*) is at (\d+),(\d+)");
        private readonly Regex _betweenLocation = new(@"([A-Z]*) is between ([A-Z]*) and ([A-Z]*)");
        private readonly Regex _relativeToLocation = new(@"([A-Z]*) is ([\-,+]?\d*),([\-,+]?\d*) from ([A-Z]*)");
    }
}