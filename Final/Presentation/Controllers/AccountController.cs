using LogicStock.BLL.ModelDTOs.AccountDTOs;
using LogicStock.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> signInManager;

        public AccountController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            this.signInManager = signInManager;
        }


        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO model)
        {
            var user =new AppUser()
            { 
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName,
                WarehouseId = model.WarehouseId,

            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                var isHaveRole = await _userManager.IsInRoleAsync(user, "Admin");
                if (!isHaveRole)
                {
                    var resultRole = await _userManager.AddToRoleAsync(user, "User");
                }
                return RedirectToAction("Login");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Password",item.Description);
                }
            }
            return View();

        }
  
        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            var result=await signInManager.PasswordSignInAsync(model.UserName,model.Password,true,false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Invalid UserName Or Password");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();

            return RedirectToAction("Login");
        }
    }
}
