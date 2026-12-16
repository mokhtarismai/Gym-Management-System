using Gym_Management_System.Data;
using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Repositories;

public class PlanRepository : IPlanRepository

{
    private readonly GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Plan>> GetAll(CancellationToken ct = default!)
    {
        return await _dbContext.Plans
                                .AsNoTracking()
                                .ToListAsync(ct);
    }

    public async Task<Plan?> GetById(int id, CancellationToken ct)
    {
        return await _dbContext.Plans.FindAsync([id], ct);
    }

    public async Task<int> Update(CancellationToken ct)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(ct);

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating plan: {ex.Message}");
            return 0;
        }
    }
}