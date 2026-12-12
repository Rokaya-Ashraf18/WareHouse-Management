using LogicStock.BLL.ModelDTOs.AccountDTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Implementation
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleService(
            RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<List<RoleDTO>> GetAllRolesAsync()
        {
            return await _roleManager.Roles
                .OrderBy(role => role.Name)
                .Select(role => new RoleDTO
                {
                    Id = role.Id,
                    Name = role.Name ?? string.Empty
                })
                .ToListAsync();
        }
    }
}
