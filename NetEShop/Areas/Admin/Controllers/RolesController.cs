using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NetEShop.Data;

namespace NetEShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ادمین")]
    public class RolesController : Controller
    {
        RoleManager<IdentityRole> _roleManager;
        UserManager<ApplicationUser> _userManager;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        public async Task<IActionResult> ListUserRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            ViewData["UserSelect"] = user;

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();
            ViewData["RoleSelect"] = new SelectList(_roleManager.Roles, "Name", "Name", role);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                List<string> lst = new List<string>();
                var roles = _roleManager.Roles.ToList();

                foreach (var item in roles)
                {
                    var delete = await _userManager.RemoveFromRoleAsync(user, item.NormalizedName);
                    // lst.Add(item.NormalizedName);
                }
                var result = await _userManager.AddToRoleAsync(user, role);
                return RedirectToAction(nameof(Listuser));
            }

            return RedirectToAction(nameof(ListUserRole));
        }

        public IActionResult Listuser()
        {
            var result = _userManager.Users;
            ViewData["Listusers"] = result;
            return View();
        }

        public IActionResult Create()
        {
            return View(new IdentityRole());
        }

        [HttpPost]
        public async Task<IActionResult> Create(IdentityRole role)
        {
            await _roleManager.CreateAsync(role);
            return RedirectToAction("Index");
        }
    }
}
