using System;
using AdventOfCode2025.Helpers;
using AdventOfCode2025.Services;

namespace AdventOfCode2025.Days;

public class First
{

  public static void Execute()
  {
    PartOne();
    PartTwo();
  }

  private static void PartOne()
  {
    string[] fileinput = FileInputHelper.ReadResourceFile("day1-input.txt");
    Safe safe = new();
    foreach (var direction in fileinput)
    {
      safe.Turn(direction);
    }

    Console.WriteLine($"Password Part 1 is: {safe.GetZeroStateCount()}");
  }

  private static void PartTwo()
  {
    string[] fileinput = FileInputHelper.ReadResourceFile("day1-input.txt");
    Safe safe = new(true);
    foreach (var direction in fileinput)
    {
      safe.Turn(direction);
    }
    Console.WriteLine($"Password Part 2 is: {safe.GetZeroStateCount()}");
  }
}
