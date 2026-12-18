using LibraryManagementSystem.Domain.Entities.Security;
using LibraryManagementSystem.Domain.Shared.Abstractions;
using System;
using System.Collections.Generic;


namespace LibraryManagement.Domain.Entities.Security
{
    public class Permission : BaseEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
