using CrudDemo.API.Helpers;
using CrudDemo.Data.Common;
using CrudDemo.Data.DTOs;
using CrudDemo.Data.IRepositories;
using CrudDemo.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudDemo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly JwtHelper _jwt;
        public UserController(IUserService service, JwtHelper jwt)
        {
            _service = service;
            _jwt = jwt;
        }


        [Authorize]
        [HttpGet]
        public async Task<ApiResponse<List<User>>> GetAll() =>
            new() { Success = true, Data = await _service.GetAllAsync() };

        [HttpGet("{id}")]
        public async Task<ApiResponse<User?>> Get(int id) =>
            new() { Success = true, Data = await _service.GetByIdAsync(id) };

        [HttpPost("register")]
        public async Task<ApiResponse<User>> Register(RegisterDTO dto)
        {
            var user = new User { UserName = dto.UserName, Email = dto.Email };
            var data = await _service.RegisterAsync(user, dto.Password);
            return new() { Success = true, Message = "Registered", Data = data };
        }

        [HttpPost("login")]
        public async Task<ApiResponse<string>> Login(LoginDTO dto)
        {
            var user = await _service.LoginAsync(dto.Email, dto.Password);
            if (user == null)
                return new() { Success = false, Message = "Invalid credentials" };

            var token = _jwt.GenerateToken(user);

            return new()
            {
                Success = true,
                Message = "Login OK",
                Data = token
            };
        }


        [HttpPut("{id}")]
        public async Task<ApiResponse<bool>> Put(int id, User user)
        {
            user.Id = id;
            return new() { Success = await _service.UpdateAsync(user) };
        }

        [HttpDelete("{id}")]
        public async Task<ApiResponse<bool>> Delete(int id) =>
            new() { Success = await _service.DeleteAsync(id) };
    }
}
