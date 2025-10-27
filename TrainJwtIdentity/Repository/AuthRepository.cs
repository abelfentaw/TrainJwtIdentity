using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TrainJwtIdentity.Context;
using TrainJwtIdentity.DTO;
using TrainJwtIdentity.Model;

namespace TrainJwtIdentity.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserContext _context;
        private readonly JwtSettings _jwtSettings;
        public AuthRepository(UserContext context, JwtSettings jwtSettings)
        {
            _context = context;
            _jwtSettings = jwtSettings;
        }
        public async Task<TokenResponseDTO> Login(UserDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == request.UserName);
            if (user == null)
            {
                return null!;
            }
            var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result != PasswordVerificationResult.Success)
            {
                return null!;
            }

            return await CreateToken(user);             
        }

        private async Task<TokenResponseDTO> CreateToken(User user)
        {
            return new TokenResponseDTO
            {
                AccessToken = GenerateAccessToken(user),
                RefreshToken = await GenerateAndSaveRefreshToken(user)
            };
        }

        public async Task<string> Registration(UserDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x=>x.UserName == request.UserName);
            if(user != null)
            {
                return ("User already registered");

            }
            var passwordHasher = new PasswordHasher<User>().HashPassword(user!, request.Password);
            var newUser = new User
            {
                UserName = request.UserName,
                PasswordHash = passwordHasher
            };
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return ("User successfully registered");
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng =  RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<TokenResponseDTO> RefreshTokenAsync(RefreshTokenResponseDTO request)
        {
            var user = await ValidateRefreshToken(request.id, request.RefreshToken);
            if (user == null)
                return null!;
            return await CreateToken(user);
        }
        private async Task<User?> ValidateRefreshToken(int id, string refreshToken)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return null!;
            }
            return user;
        }
        private async Task<string> GenerateAndSaveRefreshToken(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(2);
            await _context.SaveChangesAsync();
            return refreshToken;

        }
        private string GenerateAccessToken(User user)
        {
            var claim = new[]
            { 
             new Claim(JwtRegisteredClaimNames.Name, user.UserName),
             new Claim(ClaimTypes.Role, user.Role)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                issuer:_jwtSettings.Issuer,
                audience:_jwtSettings.Audience,
                claims:claim,
                expires:DateTime.Now.AddMinutes(_jwtSettings.ExpiryToken),
                signingCredentials: creds
                );
            return (new JwtSecurityTokenHandler().WriteToken(token));
        }

    }
}
