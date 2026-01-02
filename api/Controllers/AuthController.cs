using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthRepository _authRepository;
        private readonly IPasswordHasher<object> _passwordHasher;

        public AuthController(AuthRepository authRepository,
                              IPasswordHasher<object> passwordHasher)
        {
            _authRepository = authRepository;
            _passwordHasher = passwordHasher;
        }

        /// Registers a new user in sys_users with a hashed password and optional roles.
        /// Returns the created user with role names (no JWT).
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "FullName, Email and Password are required."
                });
            }

            try
            {
                // Hash the password using ASP.NET Identity password hasher
                var userForHash = new object();
                var passwordHash = _passwordHasher.HashPassword(userForHash, request.Password);

                var user = await _authRepository.RegisterUserAsync(request, passwordHash);

                return Ok(new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = user
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }


        /// Logs in a user by verifying email and password against stored password hash.
        /// Returns basic user info and roles (no JWT token).
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Email and Password are required."
                });
            }

            try
            {
                var (userId, fullName, email, passwordHash, roles) =
                    await _authRepository.GetUserByEmailAsync(request.Email);

                if (userId == null || string.IsNullOrEmpty(passwordHash))
                {
                    return Unauthorized(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid email or password."
                    });
                }

                var userForHash = new object();
                var verifyResult = _passwordHasher.VerifyHashedPassword(
                    userForHash,
                    passwordHash,
                    request.Password);

                if (verifyResult == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid email or password."
                    });
                }

                var userDto = new UserDto
                {
                    UserId = userId.Value,
                    FullName = fullName,
                    Email = email,
                    Roles = roles
                };

                // No JWT, just returning the user object
                return Ok(new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = userDto
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}
