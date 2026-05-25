using Apps.Template.Api.AppDomain.Base;
using Apps.Template.Api.AppDomain.Entities.RRHH;

namespace Apps.Template.Api.AppDomain.Entities.Security
{
    public class UserEntity : AuditableEntity
    {
        public int EmployeeId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Credential { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsDeveloper { get; set; }

        // prop de navegación
        public EmployeeEntity Employee { get; set; } = null!;
        public ICollection<UserModuleEntity> UserModules { get; set; } = [];
        public ICollection<UserModuleOperationEntity> UserModuleOperations { get; set; } = [];
    }
}
