using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FirstAllyBanking.Core.DTOModels;
using FirstAllyBanking.Core.DTOModels.Commands;
using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Repositories.Interface;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class UsersService : IUsersService 
    {
        private readonly IGenericRepository<User> _userRepository;
        public UsersService(IGenericRepository<User> genericRepository)
        {
            _userRepository = genericRepository;
        }

        public async Task<GenericResponse<string>> RegisterUser(RegisterUser command)
        {
            var response = new GenericResponse<string>();
            try
            {
                var user = new User
                {
                    FirstName = command.FirstName,
                    MiddleName = command.MiddleName,
                    LastName = command.LastName,
                    UserId = command.UserId,
                    Email = command.Email,
                    Role = command.Role.ToString(),
                    PhoneNumber = command.PhoneNumber,
                    PasswordHash = HashPassword(command.Password),
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                response.Status = 200;
                response.Message = "User Registered Successfully";
                response.Data = command.UserId;

                return response;
            } 
            catch (Exception ex)
            {

                response.Status = 500;
                response.Message = "Something went wrong, Registeration Failed";
                return response;

            }
        }
        public async Task<GenericResponse<string>> UpdateUser(RegisterUser command)
        {
            var response = new GenericResponse<string>();

            try
            {
                var user = await _userRepository.GetQueryableAsync().FirstOrDefaultAsync(t => t.UserId == command.UserId);

                if (user is null)
                {
                    response.Status = 400;
                    response.Message = $"User with ID: {command.UserId} Not found";
                    return response;
                }

                user.Email = command.Email;
                user.FirstName = command.FirstName;
                user.MiddleName = command.MiddleName;
                user.LastName = command.LastName;
                user.PhoneNumber = command.PhoneNumber;
                user.UpdatedAt = DateTime.Now;
                user.Role = command.Role.ToString();


                await _userRepository.UpdateAsync(user);

                await _userRepository.SaveChangesAsync();

                response.Status = 200;
                response.Message = "Success";
                response.Data = "User successfully updated";
                return response;


            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Message = "Something went wrong, Update Failed";
                return response;

            }
        }
        private static string HashPassword(string password, int iterations = 100_000)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            byte[] hashBytes = new byte[salt.Length + hash.Length];
            Buffer.BlockCopy(salt, 0, hashBytes, 0, salt.Length);
            Buffer.BlockCopy(hash, 0, hashBytes, salt.Length, hash.Length);

            return Convert.ToBase64String(hashBytes);
        }
    }
}
