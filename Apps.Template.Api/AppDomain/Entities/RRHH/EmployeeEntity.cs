using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.RRHH
{
    public class EmployeeEntity : AuditableEntity
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
