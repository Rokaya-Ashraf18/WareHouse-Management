using AutoMapper;
using LogicStock.BLL.Constants;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.BLL.Services.Implementation;
using LogicStock.PL.ViewModels.RolesVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin)]
public class RoleController : Controller
    {
        private readonly IRoleService _roleService;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roles = await _roleService.GetAllRolesAsync();

            return View(roles);
        }
        public RoleController(RoleManager<IdentityRole> roleManager, IRoleService roleService)
        {
            roleManager = roleManager;
            _roleService = roleService;
        }

        public RoleManager<IdentityRole> roleManager { get; }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RoleVM roleVM)
        {
              
                var getRoleByName = await roleManager.FindByNameAsync(roleVM.Name);
                if (getRoleByName is not { })
                {
                    var role = new IdentityRole() { Name = roleVM.Name };//Mapper.Map<IdentityRole>(roleVM);
                    var result = await roleManager.CreateAsync(role);
                    return RedirectToAction("");
                }
           
            return View(roleVM);
        }
    }

