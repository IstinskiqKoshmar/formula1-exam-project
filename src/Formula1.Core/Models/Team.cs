using System.ComponentModel.DataAnnotations;

namespace Formula1.Core.Models;

public class Team
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string BaseCountry { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string TeamPrincipal { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string EngineSupplier { get; set; } = string.Empty;

    [Required]
    public int FirstSeason { get; set; }

    [Required]
    public int ConstructorsTitles { get; set; }

    [Required]
    public bool IsCurrent { get; set; }

    [Required, StringLength(7)]
    public string ColorHex { get; set; } = "#E10600";

    public ICollection<Driver> Drivers { get; set; } = new List<Driver>();
}
