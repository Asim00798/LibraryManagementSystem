
namespace LibraryManagementSystem.Application.Security.Dtos
{
    /// <summary>
    /// DTO for assigning or removing permissions
    /// </summary>
    public class AssignPermissionRequestDto
    {
        public string RoleName { get; set; } = string.Empty;
        public string PermissionName { get; set; } = string.Empty;
    }
}
