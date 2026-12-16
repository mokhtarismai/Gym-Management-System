using Gym_Management_System.Entities;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories;

public interface IMembershipRepository
{
    Task<bool> HasActiveOrUpcomingForPlan(Expression<Func<Membership, bool>> predicate, CancellationToken ct);
}