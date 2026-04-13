using Food_Backend.API.Helpers;
using Food_Backend.DTOs.Auth;
using Food_Backend.Helpers;
using Food_Backend.Interfaces;
using Food_Backend.Models;

namespace BhojanBandhu.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly INGOProfileRepository _ngoProfileRepo;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepo,
            INGOProfileRepository ngoProfileRepo,
            IConfiguration config,
            ILogger<AuthService> logger
        )
        {
            _userRepo = userRepo;
            _ngoProfileRepo = ngoProfileRepo;
            _config = config;
            _logger = logger;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException("Request body is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException("Password is required.");
            }

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            _logger.LogInformation("Register attempt for email: {Email}", normalizedEmail);

            var existing = await _userRepo.GetByEmailAsync(normalizedEmail);
            if (existing != null)
            {
                throw new InvalidOperationException("Email already registered.");
            }

            if (!Enum.TryParse<UserRole>(dto.Role, true, out var parsedRole))
            {
                throw new ArgumentException(
                    "Invalid role. Allowed roles: Donor, NGO, Volunteer, Admin."
                );
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = normalizedEmail,
                Role = parsedRole,
                PasswordHash = PasswordHasher.Hash(dto.Password)
            };

            await _userRepo.AddAsync(user);
            _logger.LogInformation("User registered successfully. Email: {Email}, Role: {Role}", user.Email, user.Role);

            // Auto-create NGO profile so NGO users can immediately accept food.
            if (parsedRole == UserRole.NGO)
            {
                var profile = new NGOProfile
                {
                    UserId = user.Id,
                    CapacityPerDayKg = 500,
                    CurrentLoadKg = 0,
                    Latitude = user.Latitude,
                    Longitude = user.Longitude,
                    ServiceRadiusKm = 25
                };
                await _ngoProfileRepo.AddAsync(profile);
                _logger.LogInformation("Default NGO profile created for user id: {UserId}", user.Id);
            }

            return new AuthResponseDto
            {
                Token = JwtHelper.GenerateToken(user.Id, user.Email, user.Role.ToString(), _config["JwtKey"]!),
                Role = user.Role.ToString(),
                UserId = user.Id
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException("Request body is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException("Password is required.");
            }

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            _logger.LogInformation("Login attempt for email: {Email}", normalizedEmail);

            var user = await _userRepo.GetByEmailAsync(normalizedEmail);

            if (user == null)
            {
                _logger.LogWarning("Login failed. User not found. Email: {Email}", normalizedEmail);
                throw new KeyNotFoundException("User not found.");
            }

            var passwordMatched = PasswordHasher.Verify(dto.Password, user.PasswordHash);
            _logger.LogInformation("Password verification for {Email}: {IsMatched}", normalizedEmail, passwordMatched);

            if (!passwordMatched)
            {
                throw new UnauthorizedAccessException("Invalid password.");
            }

            return new AuthResponseDto
            {
                Token = JwtHelper.GenerateToken(
                    user.Id,
                    user.Email,
                    user.Role.ToString(),
                    _config["JwtKey"]!
                ),
                Role = user.Role.ToString(),
                UserId = user.Id
            };
        }


    }
}
