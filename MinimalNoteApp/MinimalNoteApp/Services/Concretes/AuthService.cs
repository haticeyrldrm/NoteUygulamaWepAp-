using Microsoft.IdentityModel.Tokens;
using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Models;
using MinimalNoteApp.Repositories.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MinimalNoteApp.Services.Concretes
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        private readonly IConfiguration _configuration;
        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }
        public async Task<ServiceResult<string>> LoginAsync(LoginDto dto)
        {
            
            var user =await _userRepository.GetByUsernameAsync(dto.Usernamme);

            if (user == null) 
                {
                return ServiceResult<string>.Fail(new List<string> { "User not found" });
            }
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isPasswordValid) 
                {
                return ServiceResult<string>.Fail(new List<string> { "Invalid password" });
            }

            var token = GenerateJwtToken(user);
            return ServiceResult<string>.Ok(token);




        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings= _configuration.GetSection("JwtSettings");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name ,user.UserName),
                 new Claim(ClaimTypes.Email, user.Email)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);



        }





    }
}
