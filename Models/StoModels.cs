using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentRecords.Models;

public class Mechanic
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "ПІБ механіка")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [StringLength(100, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    [Display(Name = "Кваліфікація")]
    public string Qualification { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    public List<Repair> Repairs { get; set; } = [];
}

public class Repair
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "Поле «{0}» має містити рівно {1} символів.")]
    [RegularExpression(@"^[А-ЯІЇЄҐA-Z]{2}\d{4}[А-ЯІЇЄҐA-Z]{2}$",
        ErrorMessage = "Поле «{0}» має відповідати формату AA0000AA (наприклад, ВМ4821КТ або AA1234BB).")]
    [Display(Name = "Держномер авто")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [Display(Name = "Вид робіт")]
    public string WorkType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата ремонту")]
    public DateTime RepairDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [Range(0, 500000, ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2} грн.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Вартість (грн)")]
    public decimal Cost { get; set; }

    [Display(Name = "Виконано")]
    public bool IsDone { get; set; }

    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [Display(Name = "Механік")]
    public int MechanicId { get; set; }

    [Display(Name = "Механік")]
    public Mechanic? Mechanic { get; set; }

    [StringLength(300, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    [Display(Name = "Примітка")]
    public string? Notes { get; set; }
}