using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.Dtos.UserDTOs;
using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Ecommerce.DAL.Repositaries;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class UserService : IUserService
    {

        private readonly IUserRepo _userRepo;

        public UserService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task AddUser(AddUserDto userDto)
        {
            ApplicationUser user = new ApplicationUser
            {
                  UserName = userDto.UserName,
                  Email=userDto.email,
                  PhoneNumber=userDto.phonenumber,
                  Address=userDto.Address
            };

           await _userRepo.AddAsync(user);
        }

        public async Task DeleteUser(string id)
        {
            await _userRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<GetUserDto>> GetAllUsers()
        {
            var users = await _userRepo.GetAllAsync();

            if(users.Count() == 0 || users is null)
                throw new Exception("No Users Found");
            return users.Select(u => new GetUserDto
            {
                Fullname = u.UserName,
                Email = u.Email
            }).ToList();
        }

        public async Task<IEnumerable<GetUserDTO>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllAsync();
            var result = new List<GetUserDTO>();

            if (users == null)
                return result;

            foreach (var user in users)
            {
                if (user != null)
                {
                    result.Add(new GetUserDTO
                    {
                        id = user.Id,
                        Name = user.UserName,
                        Email = user.Email,
                        Address = user.Address
                    });
                }
            }

            return result;
        }

        public async Task<GetUserDTO> GetUserByIDAsync(string id)
        {
            var user = await _userRepo.GetUserByIDAsync(id);
            if (user == null) throw new Exception("User Not Found");

            GetUserDTO userdto = new GetUserDTO()
            {
                id = user.Id,
                Name = user.UserName,
                Email = user.Email,
                Address = user.Address
            };
            return userdto;
        }

        public async Task<GetUserDto> GetUserByEmail(string email)
        {
            var user = await _userRepo.GetUserByEmailAsync(email);
            if (user == null)
                throw new Exception("User Can’t be found ");

            GetUserDto res = new GetUserDto
            {
                Fullname = user.UserName,
                Email = user.Email
            };
            return res;
        }

      

        public async Task SaveUserData()
        {
            await _userRepo.SaveChangesAsync();
        }

        public async Task UpdateUser(string id, string UserName)
        {

            var user = await _userRepo.GetUserByIDAsync(id);

            if(user is null)
                throw new Exception("User Can’t be found ");
            user.UserName = UserName;

            await _userRepo.UpdateAsync(user);

        }

    }
}
