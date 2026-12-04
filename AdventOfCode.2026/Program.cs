using AdventOfCode._2026;

IDay day = new Day4();
List<string> inputLines = File.ReadAllLines(@"C:\Users\BerndDeBaere\Desktop\AdventOfCode\input.txt.txt").ToList();
ExecuteWithSimpleTiming(() => day.Part2(inputLines));

// Benchmark (run in Release)
// BenchmarkDotNet.Running.BenchmarkRunner.Run<DayBenchmarks<Day4>>();

void ExecuteWithSimpleTiming(Action action)
{
    Console.WriteLine("Exectuion started");
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    action();
    stopwatch.Stop();
    Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms");
}

