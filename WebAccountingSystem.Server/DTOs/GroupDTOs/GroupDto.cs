using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace AccountingSystem.DTOs
{
    public class GroupDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string GroupName { get; set; } = null!;
        public ICollection<EmployeeDto> Employees { get; set; } = new HashSet<EmployeeDto>();
        public ICollection<GroupRoleDto> GroupRoles { get; set; } = new HashSet<GroupRoleDto>();

        public string RolesText =>
            string.Join("، ",
                GroupRoles
                    .Where(gr => gr.Role != null)
                    .Select(gr => gr.Role.RoleName)
                    .Distinct());
    }

}
