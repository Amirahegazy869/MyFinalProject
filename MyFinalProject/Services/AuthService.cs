using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MyFinalProject.Contract;
using MyFinalProject.Data;
using MyFinalProject.Models;

namespace MyFinalProject.Services
{
    public enum AuthStatus { Ok, EmailTaken, PhoneTaken }
    public interface IAuthService
    {
        Task<(AuthStatus status, AuthResponse? auth)> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
    }
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IPatientRepository _patients;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(IUserRepository users, IPatientRepository patients, IConfiguration config)
        {
            _users = users;
            _patients = patients;
            _config = config;
        }
        public async Task<(AuthStatus status, AuthResponse? auth)> RegisterAsync(RegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var phone = request.Phone.Trim();

            if (await _users.GetByEmailAsync(email) is not null)
                return (AuthStatus.EmailTaken, null);

            if (await _patients.GetByPhoneAsync(phone) is not null)
                return (AuthStatus.PhoneTaken, null);

            var patient = new Patient
            {
                FullName = request.FullName.Trim(),
                Phone = phone,
                Email = email
            };

            var user = new User { Email = email, Role = "Patient", Patient = patient };
            user.PasswordHash = _hasher.HashPassword(user, request.Password);

            await _users.AddAsync(user);          // Add Patient and User to the database
            await _users.SaveChangesAsync();

            return (AuthStatus.Ok, CreateToken(user));
        }
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user is null)
                return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            //Console.WriteLine($"Email:{user.Email}");
            //Console.WriteLine($"Rolr:{user.Role}");
            //Console.WriteLine($"password Result:{result}");
            if (result == PasswordVerificationResult.Failed)
                return null;

            return CreateToken(user);
        }
        private AuthResponse CreateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var expires = DateTime.UtcNow.AddHours(2);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            if (user.PatientId.HasValue)
                claims.Add(new Claim("patientId", user.PatientId.Value.ToString()));

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expires,
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return new AuthResponse
            {
                Token = token,
                ExpiresAt = expires,
                Role = user.Role,
                PatientId = user.PatientId
            };

        }




    }
}
