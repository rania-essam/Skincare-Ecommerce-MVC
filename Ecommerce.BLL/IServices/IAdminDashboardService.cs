using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface IAdminDashboardService
    {
        Task<AdminDashboardDto> GetDashboardDataAsync();


    }

}
