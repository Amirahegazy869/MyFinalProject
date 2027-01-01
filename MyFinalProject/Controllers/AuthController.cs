using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Contract;
using MyFinalProject.Services;

namespace MyFinalProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var (status, auth) = await _auth.RegisterAsync(request);

            return status switch
            {
                AuthStatus.EmailTaken => Conflict(new { error = "Email is already registered." }),
                AuthStatus.PhoneTaken => Conflict(new { error = "Phone number is already registered." }),
                _ => StatusCode(StatusCodes.Status201Created, auth)
            };
        }
        [HttpGet("test-error")] //لتجربه الخطا في ال middleware status code =>500 
        public IActionResult TestError() => throw new Exception("Test");

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var auth = await _auth.LoginAsync(request);
            //Console.WriteLine(auth==null?"Auth is null":"Token created");
            return auth is null
                ? Unauthorized(new { error = "Invalid email or password." })
                : Ok(auth);
        }

        // This endpoint is protected and requires a valid JWT token to access.
        // It returns the authenticated user's information.
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me() => Ok(new
        {
            id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            email = User.FindFirstValue(ClaimTypes.Email),
            role = User.FindFirstValue(ClaimTypes.Role),
            patientId = User.FindFirstValue("patientId")
        });
    }
}