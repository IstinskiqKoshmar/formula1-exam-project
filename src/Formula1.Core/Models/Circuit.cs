using System.ComponentModel.DataAnnotations;

namespace Formula1.Core.Models;

public class Circuit
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Писта")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(60)]
    [Display(Name = "Държава")]
    public string Country { get; set; } = string.Empty;

    [Required, StringLength(80)]
    [Display(Name = "Град/регион")]
    public string City { get; set; } = string.Empty;

    [Required, Range(1, 10)]
    [Display(Name = "Дължина (km)")]
    public double LengthKm { get; set; }

    [Required, Range(1, 100)]
    [Display(Name = "Обиколки")]
    public int Laps { get; set; }

    [Required, Range(1900, 2100)]
    [Display(Name = "Първо Гран при")]
    public int FirstGrandPrixYear { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Рекорд")]
    public string LapRecord { get; set; } = string.Empty;

    [Required, StringLength(80)]
    [Display(Name = "Рекордьор")]
    public string LapRecordHolder { get; set; } = string.Empty;

    [Required, StringLength(500)]
    [Display(Name = "Интересен факт")]
    public string InterestingFact { get; set; } = string.Empty;

    [Required]
    [Display(Name = "В календара за 2026")]
    public bool IsCurrent { get; set; }

    [Required, StringLength(300)]
    public string LayoutPath { get; set; } = string.Empty;

    [Required, StringLength(200)]
    [Display(Name = "Години в календара")]
    public string CalendarYears { get; set; } = string.Empty;
}
