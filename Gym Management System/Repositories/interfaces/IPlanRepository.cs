using Gym_Management_System.Entities;

namespace Gym_Management_System.Repositories;

public interface IPlanRepository
{
    Task<IEnumerable<Plan>> GetAll(CancellationToken ct = default!);
    Task<Plan?> GetById(int id, CancellationToken ct);
    Task<int> Update( CancellationToken ct);
}
    