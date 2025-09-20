using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMonkeyApp;

/// <summary>
/// Provides helper methods for managing monkey data.
/// </summary>
public static class MonkeyHelper
{
    private static readonly List<Monkey> monkeys = new()
    {
        new Monkey("Capuchin", "Central & South America", 100000, @"  .-""""-.
 / -   -  \
|  o   o  |
|    ^    |
|  '-'    |
 \       /
  '-...-'"),
        new Monkey("Mandrill", "West Africa", 20000, @"   .-""""-.
  / -   -  \
 |  o   o  |
 |    ^    |
 |  '-'    |
  \     /
   '-.-'"),
        new Monkey("Proboscis", "Borneo", 6000, @"   .-""""-.
  / -   -  \
 |  o   o  |
 |   ---   |
 |  '-'    |
  \     /
   '-.-'"),
        new Monkey("Golden Lion Tamarin", "Brazil", 3500, @"   .-""""-.
  / -   -  \
 |  o   o  |
 |   ~~~   |
 |  '-'    |
  \     /
   '-.-'"),
    };
    };
    private static int randomAccessCount = 0;

    /// <summary>
    /// Gets all monkeys.
    /// </summary>
    public static IReadOnlyList<Monkey> GetMonkeys() => monkeys;

    /// <summary>
    /// Gets a monkey by name (case-insensitive).
    /// </summary>
    public static Monkey? GetMonkeyByName(string name)
    {
        return monkeys.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets a random monkey.
    /// </summary>
    public static Monkey GetRandomMonkey()
    {
        var random = new Random();
        randomAccessCount++;
        return monkeys[random.Next(monkeys.Count)];
    }

    /// <summary>
    /// Gets the number of times a random monkey has been accessed.
    /// </summary>
    public static int GetRandomAccessCount() => randomAccessCount;
}
