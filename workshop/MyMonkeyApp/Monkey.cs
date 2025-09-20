namespace MyMonkeyApp;

/// <summary>
/// Represents a monkey species with basic information.
/// </summary>
public class Monkey
{
    /// <summary>
    /// Gets or sets the name of the monkey species.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the location where the monkey species is found.
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// Gets or sets the estimated population of the monkey species.
    /// </summary>
    public int Population { get; set; }

    /// <summary>
    /// Gets or sets the ASCII art representing the monkey.
    /// </summary>
    public string AsciiArt { get; set; }

    public Monkey(string name, string location, int population, string asciiArt)
    {
        Name = name;
        Location = location;
        Population = population;
        AsciiArt = asciiArt;
    }
}
