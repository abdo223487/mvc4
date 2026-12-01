using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
    }
}
