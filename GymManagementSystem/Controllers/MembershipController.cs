using GymManagementSystem.Entities;
using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index()
        {
            var memberships = await _membershipService.GetAllMembershipsAsync();
            return View(memberships);
        }
    }
}
