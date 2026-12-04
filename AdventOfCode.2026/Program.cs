using System.Diagnostics;
using AdventOfCode._2026;

Stopwatch watch = new Stopwatch();
IDay day = new Day4();
watch.Start();
// day.Part1();
day.Part2();
Console.WriteLine(watch.ElapsedMilliseconds + "ms");
Console.Write("Done!");