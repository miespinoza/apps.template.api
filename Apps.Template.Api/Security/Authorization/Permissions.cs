namespace Apps.Template.Api.Security.Authorization
{
    public static class Permissions
    {
        public static class Admin
        {
            public const string FullAccess = "ADMIN.FULL_ACCESS";
        }
        public static class Users
        {
            public const string View = "USERS.VIEW";
            public const string Create = "USERS.CREATE";
            public const string Update = "USERS.UPDATE";
            public const string Delete = "USERS.DELETE";
        }

        public static class Employees
        {
            public const string View = "EMPLOYEES.VIEW";
            public const string Create = "EMPLOYEES.CREATE";
            public const string Update = "EMPLOYEES.UPDATE";
            public const string Delete = "EMPLOYEES.DELETE";
        }

        public static class Vacations
        {
            public const string View = "VACATIONS.VIEW";
            public const string Create = "VACATIONS.CREATE";
            public const string Approve = "VACATIONS.APPROVE";
            public const string Reject = "VACATIONS.REJECT";
        }

        public static class Modules
        {
            public const string Create = "MODULES.CREATE";
            public const string Update = "MODULES.UPDATE";
        }
        public static class Operations
        {
            public const string Create = "OPERATIONS.CREATE";
            public const string Update = "OPERATIONS.UPDATE";
        }

        public static class UserPermissions
        {
            public const string AssignModule = "USER_PERMISSIONS.ASSIGN_MODULE";
            public const string AssignOperation = "USER_PERMISSIONS.ASSIGN_OPERATION";
        }
    }
}
