using System.ComponentModel.DataAnnotations;

namespace Formula1.Core.Models;

public class Driver
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    [Display(Name = "Име")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    [Display(Name = "Националност")]
    public string Nationality { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Дата на раждане")]
    public DateTime DateOfBirth { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Място на раждане")]
    public string BirthPlace { get; set; } = string.Empty;

    [Required, Range(0, 99)]
    [Display(Name = "Състезателен номер")]
    public int CarNumber { get; set; }

    [Required, Range(0, 20)]
    [Display(Name = "Световни титли")]
    public int Championships { get; set; }

    [Required, Range(0, 200)]
    [Display(Name = "Победи")]
    public int Wins { get; set; }

    [Required, Range(0, 300)]
    [Display(Name = "Подиуми")]
    public int Podiums { get; set; }

    [Required, StringLength(900)]
    [Display(Name = "Биография")]
    public string Biography { get; set; } = string.Empty;

    [Required, StringLength(500)]
    [Display(Name = "Интересен факт")]
    public string InterestingFact { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Активен през 2026")]
    public bool IsCurrent { get; set; }

    [Required]
    [Display(Name = "Отбор")]
    public int TeamId { get; set; }

    public Team? Team { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
