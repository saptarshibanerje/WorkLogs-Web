using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkLogs.Core.DTOs;
using WorkLogs.Core.Entities;
using WorkLogs.Core.Interfaces;
using WorkLogs.Core.Helpers;

namespace WorkLogs.API.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public UsersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get all users
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<UserListDto>>>> GetAll(
            [FromQuery] bool activeOnly = true,
            [FromQuery] string department = null)
        {
            try
            {
                var query = await _unitOfWork.Users
                    .FindAsync(u => true);

                var users = query.AsEnumerable();

                if (activeOnly)
                    users = users.Where(u => u.IsActive);

                if (!string.IsNullOrWhiteSpace(department))
                    users = users.Where(u => u.Department == department);

                var dtos = users
                    .OrderBy(u => u.Name)
                    .Select(u => new UserListDto
                    {
                        Id = u.Id,
                        Username = u.Username,
                        Email = u.Email,
                        Name = u.Name,
                        Title = u.Title,
                        Department = u.Department,
                        IsActive = u.IsActive
                    })
                    .ToList();

                return Ok(ApiResponse<List<UserListDto>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<UserListDto>>.ErrorResponse($"Error retrieving users: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get a specific user by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetById(int id)
        {
            try
            {
                var users = await _unitOfWork.Users
                    .FindAsync(u => u.Id == id);

                var user = users.FirstOrDefault();
                if (user == null)
                    return NotFound(ApiResponse<UserDto>.ErrorResponse("User not found"));

                // Load manager separately if needed
                User manager = null;
                if (user.ManagerId.HasValue)
                {
                    manager = await _unitOfWork.Users.GetByIdAsync(user.ManagerId.Value);
                }

                var dto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Name = user.Name,
                    Title = user.Title,
                    Department = user.Department,
                    MobileNumber = user.MobileNumber,
                    IntercomNumber = user.IntercomNumber,
                    ManagerId = user.ManagerId,
                    ManagerName = manager?.Name,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                return Ok(ApiResponse<UserDto>.SuccessResponse(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<UserDto>.ErrorResponse($"Error retrieving user: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get current user (placeholder - should be based on authentication)
        /// </summary>
        [HttpGet("me")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
        {
            // TODO: Get from authentication context
            return await GetById(1);
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] CreateUserDto dto)
        {
            try
            {
                // Check if username or email already exists
                var existing = await _unitOfWork.Users
                    .FindAsync(u => u.Username == dto.Username || u.Email == dto.Email);

                if (existing.Any())
                    return Conflict(ApiResponse<object>.ErrorResponse("Username or email already exists"));

                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    PasswordHash = PasswordHasher.HashPassword(dto.Password),
                    Name = dto.Name,
                    Title = dto.Title,
                    Department = dto.Department,
                    MobileNumber = dto.MobileNumber,
                    IntercomNumber = dto.IntercomNumber,
                    ManagerId = dto.ManagerId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = user.Id },
                    ApiResponse<object>.SuccessResponse(new { id = user.Id }, "User created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error creating user: {ex.Message}"));
            }
        }

        /// <summary>
        /// Update a user
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] UpdateUserDto dto)
        {
            try
            {
                var users = await _unitOfWork.Users
                    .FindAsync(u => u.Id == id);

                var user = users.FirstOrDefault();
                if (user == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("User not found"));

                if (!string.IsNullOrWhiteSpace(dto.Name))
                    user.Name = dto.Name;

                if (dto.Title != null)
                    user.Title = dto.Title;

                if (dto.Department != null)
                    user.Department = dto.Department;

                if (dto.MobileNumber != null)
                    user.MobileNumber = dto.MobileNumber;

                if (dto.IntercomNumber != null)
                    user.IntercomNumber = dto.IntercomNumber;

                if (dto.ManagerId.HasValue)
                    user.ManagerId = dto.ManagerId.Value == 0 ? null : dto.ManagerId;

                if (dto.IsActive.HasValue)
                    user.IsActive = dto.IsActive.Value;

                user.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "User updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error updating user: {ex.Message}"));
            }
        }

        /// <summary>
        /// Delete a user (soft delete - set IsActive to false)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("User not found"));

                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResponse(null, "User deactivated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse($"Error deactivating user: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get user's subordinates
        /// </summary>
        [HttpGet("{id}/subordinates")]
        public async Task<ActionResult<ApiResponse<List<UserListDto>>>> GetSubordinates(int id)
        {
            try
            {
                var subordinates = await _unitOfWork.Users
                    .FindAsync(u => u.ManagerId == id && u.IsActive);

                var dtos = subordinates
                    .OrderBy(u => u.Name)
                    .Select(u => new UserListDto
                    {
                        Id = u.Id,
                        Username = u.Username,
                        Email = u.Email,
                        Name = u.Name,
                        Title = u.Title,
                        Department = u.Department,
                        IsActive = u.IsActive
                    })
                    .ToList();

                return Ok(ApiResponse<List<UserListDto>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<UserListDto>>.ErrorResponse($"Error retrieving subordinates: {ex.Message}"));
            }
        }

        /// <summary>
        /// Get all departments
        /// </summary>
        [HttpGet("departments")]
        public async Task<ActionResult<ApiResponse<List<string>>>> GetDepartments()
        {
            try
            {
                var users = await _unitOfWork.Users
                    .FindAsync(u => u.IsActive && !string.IsNullOrWhiteSpace(u.Department));

                var departments = users
                    .Select(u => u.Department)
                    .Distinct()
                    .OrderBy(d => d)
                    .ToList();

                return Ok(ApiResponse<List<string>>.SuccessResponse(departments));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<string>>.ErrorResponse($"Error retrieving departments: {ex.Message}"));
            }
        }
    }
}
