using BenchmarkDotNet.Attributes;

namespace AdventOfCode._2026;

[MemoryDiagnoser]
public class DayBenchmarks<TDay> where TDay : IDay, new()
{
    private readonly TDay _day = new();
    private List<string> _inputLines = null!;

    [GlobalSetup]
    public void Setup()
    {
        _inputLines = File.ReadAllLines(@"C:\Users\BerndDeBaere\Desktop\AdventOfCode\input.txt.txt").ToList();
        Console.SetOut(TextWriter.Null); // hide the solutions' Console output
    }

    [Benchmark]
    public void Part1() => _day.Part1(_inputLines);

    [Benchmark]
    public void Part2() => _day.Part2(_inputLines);
}
