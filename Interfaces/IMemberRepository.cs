using MVC_S2.Models;

namespace MVC_S2.Interfaces;

public interface IMemberRepository
{
    Task<List<Member>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, int? excludedId = null, CancellationToken cancellationToken = default);
    Task<bool> PhoneExistsAsync(string phone, int? excludedId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Member member, CancellationToken cancellationToken = default);
    void Remove(Member member);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
