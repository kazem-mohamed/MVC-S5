namespace MVC_S2.Models;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
    public DateTime HireDate { get; set; }
    public string Speciality { get; set; } = string.Empty;

    public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
}
