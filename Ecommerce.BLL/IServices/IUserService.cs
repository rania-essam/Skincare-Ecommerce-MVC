using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.Dtos.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface IUserService
    {
        Task<IEnumerable<GetUserDto>> GetAllUsers();
        Task<GetUserDto> GetUserByEmail(string email);

        Task<GetUserDTO> GetUserByIDAsync(string id);
        Task AddUser(AddUserDto userDto);
        Task DeleteUser(string id);

        Task UpdateUser(string id, string UserName);

        Task SaveUserData();

        Task<IEnumerable<GetUserDTO>> GetAllUsersAsync();
    }
}
