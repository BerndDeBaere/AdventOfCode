using AdventOfCode._2026;

IDay day = new Day10();
List<string> inputLines = File.ReadAllLines(@"D:\Users\bernd.debaere\Desktop\input.txt").ToList();
ExecuteWithSimpleTiming(() => day.Part1(inputLines));

// Benchmark (run in Release)
// BenchmarkDotNet.Running.BenchmarkRunner.Run<DayBenchmarks<Day6>>();

void ExecuteWithSimpleTiming(Action action)
{
    Console.WriteLine("Execution started");
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    action();
    stopwatch.Stop();
    Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
}

