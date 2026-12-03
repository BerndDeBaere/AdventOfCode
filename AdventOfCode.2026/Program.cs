using System.Diagnostics;
using AdventOfCode._2026;

Stopwatch watch = new Stopwatch();
IDay day = new Day3();
watch.Start();
// Console.WriteLine("Part 1:");
// day.Part1();
// Console.WriteLine(watch.ElapsedMilliseconds + "ms");
// watch.Restart();
Console.WriteLine("Part 2:");
day.Part2();
Console.WriteLine(watch.ElapsedMilliseconds + "ms");
Console.Write("Done!");