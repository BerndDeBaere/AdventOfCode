using System.Diagnostics;
using AdventOfCode._2026;

Stopwatch watch = new Stopwatch();
IDay day = new Day4();
List<string> inputLines = File.ReadAllLines(@"C:\Users\BerndDeBaere\Desktop\AdventOfCode\input.txt.txt").ToList();
day.Part1(inputLines);
day.Part2(inputLines);
Console.Write("Done!");