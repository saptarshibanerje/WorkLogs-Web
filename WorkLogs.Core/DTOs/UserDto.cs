using System;

namespace WorkLogs.Core.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string MobileNumber { get; set; }
        public string IntercomNumber { get; set; }
        public int? ManagerId { get; set; }
        public string ManagerName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class CreateUserDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string MobileNumber { get; set; }
        public string IntercomNumber { get; set; }
        public int? ManagerId { get; set; }
    }

    public class UpdateUserDto
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string MobileNumber { get; set; }
        public string IntercomNumber { get; set; }
        public int? ManagerId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class UserListDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public bool IsActive { get; set; }
    }
}
