using GymManagement.Entities;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
