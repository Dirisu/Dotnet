using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FirstAllyBanking.Core.DTOModels;
using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Repositories.Interface;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<User> _UserRepository;
        private readonly IConfiguration _configuration;
        public AuthService(IGenericRepository<User> userRepository, IConfiguration configuration)
        {
            _UserRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }
        public async Task<dynamic> AuthenticateUser(string username, string password)
        {
            var response = new GenericResponse<string>();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Username and password cannot be null or empty.");
            }
            var userData = await _UserRepository.GetQueryableAsync().FirstOrDefaultAsync(u => u.UserId == username);

            if (userData == null)
            {
                response.Status = 400;
                response.Message = "Failed";
                response.Data = "User not found.";
                return response;
            }

            if (!VerifyPassword(password, userData.PasswordHash))
            {
                response.Status = 400;
                response.Message = "Failed";
                response.Data = "User not found.";
                return response;
            }

            response.Status = 200;
            response.Message = "User authenticated successfully.";
            response.Data = GenerateToken(userData.UserId, userData.Role);
            return response;
        }

        private static bool VerifyPassword(string password, string storedHash, int iterations = 100_000)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            byte[] salt = new byte[16];
            Buffer.BlockCopy(hashBytes, 0, salt, 0, salt.Length);

            byte[] storedKey = new byte[32];
            Buffer.BlockCopy(hashBytes, salt.Length, storedKey, 0, storedKey.Length);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            byte[] computedKey = pbkdf2.GetBytes(32);

            return CryptographicOperations.FixedTimeEquals(storedKey, computedKey);
        }

        public string GenerateToken(string userId, string role)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt:Key").Value));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Add each role as a claim
            claims.Add(new Claim(ClaimTypes.Role, role));

            var token = new JwtSecurityToken(
                issuer: _configuration.GetSection("JWT:Issuer").Value,
                audience: _configuration.GetSection("JWT:Audience").Value,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
