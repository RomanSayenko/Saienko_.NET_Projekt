using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GamingClubApp2.Models;

namespace GamingClubApp2.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<User> _userManager;

        public HomeController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        // Головна сторінка
        public IActionResult Index()
        {
            return View();
        }

        // Про клуб
        public IActionResult About()
        {
            return View();
        }

        // Новини
        public IActionResult News()
        {
            return View();
        }

        // Тимчасово для видачі ролі Admin
        public async Task<IActionResult> MakeAdmin()
        {
            var user = await _userManager.FindByEmailAsync("admin@email.com");

            if (user == null)
                return Content("User not found");

            await _userManager.AddToRoleAsync(user, "Admin");

            return Content("Admin OK");
        }
    }
}