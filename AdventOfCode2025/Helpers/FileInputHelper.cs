using System;

namespace AdventOfCode2025.Helpers;

public class FileInputHelper
{
  public static string[] ReadResourceFile(string fileName)
  {
    return File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Days", "Resources", fileName));
  }

}
