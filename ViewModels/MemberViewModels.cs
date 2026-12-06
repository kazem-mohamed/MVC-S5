using System.ComponentModel.DataAnnotations;
using MVC_S2.Models;

namespace MVC_S2.ViewModels;

public class MemberViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string? PlanName { get; set; }
    public string? MembershipStatus { get; set; }
}

public class MemberDetailsViewModel : MemberViewModel
{
    public string DateOfBirth { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string JoinDate { get; set; } = string.Empty;
}

public class CreateMemberViewModel
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

    [Required]
    public Gender Gender { get; set; }

    [Required, StringLength(20), Display(Name = "Building number")]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string City { get; set; } = string.Empty;
}

public class UpdateMemberViewModel
{
    public string Name { get; set; } = string.Empty;
    public string DateOfBirthText { get; set; } = string.Empty;
    public string GenderText { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(20), Display(Name = "Building number")]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string City { get; set; } = string.Empty;
}
