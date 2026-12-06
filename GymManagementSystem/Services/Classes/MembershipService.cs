using AutoMapper;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Members;
using GymManagementSystem.ViewModel.Membership;
using GymManagementSystem.Views.Member;

namespace GymManagementSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository , IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            //var memberships = await _membershipRepository.GetAllMembershipWithMemberAndPLanAsync(m=>m.EndDate > DateTime.Now ,ct:ct);

            var memberships = await _membershipRepository.GetAllMembershipWithMemberAndPLanAsync(ct :  ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
