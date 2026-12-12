using LogicStock.BLL.ModelDTOs.AccountDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Abstraction
{
    public interface IRoleService
    {
        Task<List<RoleDTO>> GetAllRolesAsync();
    }
}
