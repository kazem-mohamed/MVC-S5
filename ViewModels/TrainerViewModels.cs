using System.ComponentModel.DataAnnotations;
using MVC_S2.Models;

namespace MVC_S2.ViewModels;

public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
}

public class TrainerDetailsViewModel : TrainerViewModel
{
    public string DateOfBirth { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string HireDate { get; set; } = string.Empty;
}

public class CreateTrainerViewModel
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-25);

    [Required]
    public Gender Gender { get; set; }

    [Required]
    public Specialty Specialty { get; set; }

    [Required, StringLength(20), Display(Name = "Building number")]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string City { get; set; } = string.Empty;
}

public class UpdateTrainerViewModel
{
    public string Name { get; set; } = string.Empty;
    public string DateOfBirthText { get; set; } = string.Empty;
    public string GenderText { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public Specialty Specialty { get; set; }

    [Required, StringLength(20), Display(Name = "Building number")]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string City { get; set; } = string.Empty;
}
