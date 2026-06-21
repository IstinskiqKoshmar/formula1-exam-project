using System.ComponentModel.DataAnnotations;

namespace Formula1.Core.Models;

public class HistoricalEvent
{
    public int Id { get; set; }

    [Required, Range(1900, 2100)]
    public int Year { get; set; }

    [Required, StringLength(140)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(900)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string KeyPerson { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [Required, StringLength(400)]
    public string Impact { get; set; } = string.Empty;
}
