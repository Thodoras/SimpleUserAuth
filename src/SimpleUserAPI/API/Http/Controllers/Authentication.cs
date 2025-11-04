using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleUserAPI.API.Http.DTOs;
using SimpleUserAPI.Application.Authentication;

namespace SimpleUserAPI.API.Http.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController: ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationController(
            IAuthenticationService authenticationService,
            ILogger<AuthenticationController> logger
        )
        {
            _authenticationService = authenticationService;
            _logger = logger;
        }
        
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest request)
        {
            try
            {
                var user = request.ToDomain();
                await _authenticationService.SignUpAsync(user);
                return Created();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "A user with this email already exists.: {Email}", request.Email);
                return Conflict("A user with this email already exists.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sign up failed for user with email: {Email}", request.Email);
                return StatusCode(500, "An error occurred during signup.");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = await _authenticationService.LoginAsync(request.ToDomain());
                var response = new LoginResponse(user);
                return Ok(response);

            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Login attempt for non-existing user with email: {Email}", request.Email);
                return Unauthorized("Invalid credentials.");
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Invalid login attempt for user with email: {Email}", request.Email);
                return Unauthorized("Invalid credentials.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for user with email: {Email}", request.Email);
                return StatusCode(500, "An error occurred during login.");
            }
        }
    }
}