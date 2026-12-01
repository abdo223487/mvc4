using GymManagement.Entities;

namespace GymManagement.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAll(CancellationToken ct = default);

        Task<Plan?> GetPlanById(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
