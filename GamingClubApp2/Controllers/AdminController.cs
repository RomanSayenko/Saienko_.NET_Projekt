using GamingClubApp2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GamingClubApp2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<User> _userManager;

        public AdminController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AssignSMM()
        {
            return View(_userManager.Users.ToList());
        }

        public IActionResult AssignAdmin()
        {
            return View(_userManager.Users.ToList());
        }

        public async Task<IActionResult> MakeSMM(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user != null)
                await _userManager.AddToRoleAsync(user, "SMM");

            return RedirectToAction(nameof(AssignSMM));
        }

        public async Task<IActionResult> MakeAdmin(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user != null)
                await _userManager.AddToRoleAsync(user, "Admin");

            return RedirectToAction(nameof(AssignAdmin));
        }
        public async Task<IActionResult> RemoveSMM(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user != null)
                await _userManager.RemoveFromRoleAsync(user, "SMM");

            return RedirectToAction(nameof(AssignSMM));
        }

        public async Task<IActionResult> RemoveAdmin(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return RedirectToAction(nameof(AssignAdmin));

            if (user.Id == _userManager.GetUserId(User))
            {
                return RedirectToAction(nameof(AssignAdmin));
            }

            await _userManager.RemoveFromRoleAsync(user, "Admin");

            return RedirectToAction(nameof(AssignAdmin));
        }
    }
}