using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.BLL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.IServices
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetALLMembersAsync();
        Task<MemberViewModel?> GetMemberDetailsAsync(int memberId);
        Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberid);
        Task<bool> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model);
        Task<HealthRecordViewModel?> GetmemberHealthRecordAsync(int memberId);
        Task<bool> RemoveMemberAsync(int id);
    }
}
