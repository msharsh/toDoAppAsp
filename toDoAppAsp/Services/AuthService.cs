using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;
using toDoAppAsp.Repositories;

namespace toDoAppAsp.Services
{
    public class AuthService(IUserRepository repository, IConfiguration configuration) : IAuthService
    {
        public async Task<string> LoginAsync(User user)
        {
            var existingUser = await repository.GetByUsernameAsync(user.Username);
            if (existingUser == null || new PasswordHasher<string>().VerifyHashedPassword(null, existingUser.Password, user.Password) == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Invalid credentials");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString()),
                new Claim(ClaimTypes.Name, existingUser.Username)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task RegisterAsync(User user)
        {
            user.Password = new PasswordHasher<string>().HashPassword(null, user.Password);

            var existingUser = await repository.GetByUsernameAsync(user.Username);
            if (existingUser != null)
                throw new InvalidOperationException("User already exists");

            await repository.AddUserAsync(user);
            await repository.SaveChangesAsync();
        }
    }
}
