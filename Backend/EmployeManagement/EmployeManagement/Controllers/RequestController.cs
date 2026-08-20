using EmployeManagement.DTOs;
using EmployeManagement.Models;
using EmployeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly IRequestService requestService;
        private readonly IConfiguration _configuration;
        public RequestController(IRequestService _requestService, IConfiguration configuration  )
        {
            requestService = _requestService;
            _configuration = configuration;
        }

        [HttpGet("GetAllServices")]
        public async Task<IActionResult> GetAllServices()
        {
            var ressult = await requestService.GetAllServiceRequests();
            return Ok(ressult);
        }

        [HttpPost("CreateService")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> CreateService(ServiceRequestDto request)
        {
            var result = await requestService.CreateRequest(request);
            return Ok(result);  
        }

        [HttpPut("UpdateService")]
        public async Task<IActionResult> UpdateService(ServiceRequestDto request)
        {
            var result = await requestService.UpdateRequest(request);
            return Ok(result);
        }

        [HttpDelete("DeleteService/{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var result = await requestService.DeleteRequest(id);
            return Ok(result);
        }

        [HttpPatch("AssignService/{requestId}/{assigntoId}")]
        public async Task<IActionResult> AssignService(int assigntoId, int requestId)
        {
            var result = await requestService.AssignRequest(requestId, assigntoId);
            return Ok(result);
        }

        [HttpGet("Catusers")]
        public async Task<IActionResult> GetCatUsers()
        {
            var result = await requestService.GetCatUsers();
            if(result == null)
            {
                return BadRequest("No data");
            }
            return Ok(result);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(Login login)
        {
            var user = await requestService.Login(login);
            if (user == null)
            {
                return Unauthorized();
            }

            var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),

            new Claim(ClaimTypes.Name, user.Name),

            new Claim(ClaimTypes.Email, user.Email),

            new Claim(ClaimTypes.Role, user.Role)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new LoginResponse
            {
                Token = tokenString,
                UserId = user.Id,
                Name = user.Name,
                Role = user.Role
            });
        }
    }
}
