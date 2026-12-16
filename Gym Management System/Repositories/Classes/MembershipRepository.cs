using Gym_Management_System.Data;
using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories;

public class MembershipRepository : IMembershipRepository 
{
    private readonly GymDbContext _dbContext;

    public MembershipRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> HasActiveOrUpcomingForPlan(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
    {
        return await _dbContext.Memberships
            .AsNoTracking()
            .AnyAsync(predicate, ct);
    }
}