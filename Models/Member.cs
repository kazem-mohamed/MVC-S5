namespace MVC_S2.Models;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
    public DateTime JoinDate { get; set; }
    public string? Photo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
