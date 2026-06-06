using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Exam_Section_C_Question_1.DTOs;
using Exam_Section_C_Question_1.Models;

namespace Exam_Section_C_Question_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ILogger<UserManagementController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _logger = logger;
        }

        // POST: api/usermanagement/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            _logger.LogInformation("New user registered: {Email}", request.Email);
            return Ok(new { message = "User registered successfully." });
        }

        // POST: api/usermanagement/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                return Unauthorized(new { message = "Invalid credentials." });

            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            _logger.LogInformation("User logged in: {Email}", request.Email);
            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }

        // =====================================================================
        // SECTION C - QUESTION 1
        // TODO: Create the AssignRoles endpoint below.
        //
        // Requirements (25 marks):
        //  1. Security           - Admin only, JWT bearer authentication
        //  2. Endpoint Specs     - public, async, returns IActionResult; [HttpPost] + [Route]
        //  3. Input Parameters   - accept email + List<string> roles via [FromBody]
        //  4. User Validation    - find user by email; return NotFound if not found
        //  5. Role Validation    - check each role exists; return BadRequest for invalid roles
        //  6. Role Assignment    - use _userManager.AddToRolesAsync; return Ok with message
        //  7. Error Handling     - return BadRequest with IdentityResult errors; log with _logger
        // =====================================================================

        // Write your AssignRoles endpoint here:

    }
}
