using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchyByUserLogged;
using Apps.Template.Api.Security.CurrentUser;
using Apps.Template.Api.Security.Permissions;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Modules.GetModuleHierarchyByUserLogged
{
    /// <summary>
    /// Cubre que el menú muestre exactamente lo que la autorización concede: pantallas y operaciones
    /// efectivas, los padres de lo visible, y todo para ADMIN.FULL_ACCESS.
    /// </summary>
    public class GetModulesHierarchyByUserLoggedInputPortTests
    {
        private readonly Mock<IModuleService> _moduleService = new();
        private readonly Mock<IOperationService> _operationService = new();
        private readonly Mock<IPermissionService> _permissionService = new();
        private readonly Mock<ICurrentUserService> _currentUser = new();

        public GetModulesHierarchyByUserLoggedInputPortTests()
        {
            _currentUser.SetupGet(s => s.UserId).Returns(5);

            // SECURITY (padre) → USERS, MODULES. Cada hija con CREATE y EDIT en el catálogo.
            _moduleService.Setup(s => s.GetAllWithOperationsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
            [
                Module("SECURITY", null, 1),
                Module("USERS", "SECURITY", 1, "CREATE", "EDIT"),
                Module("MODULES", "SECURITY", 2, "CREATE", "EDIT")
            ]);
            _operationService.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
            [
                new OperationEntity { Code = "CREATE", Name = "Crear", IsActive = true },
                new OperationEntity { Code = "EDIT", Name = "Editar", IsActive = true }
            ]);
        }

        private static ModuleEntity Module(string code, string? parent, int order, params string[] operations) => new()
        {
            Code = code,
            ParentCode = parent,
            Title = code,
            Order = order,
            IsActive = true,
            ModuleOperations = [.. operations.Select(o => new ModuleOperationEntity { ModuleCode = code, OperationCode = o, IsActive = true })]
        };

        private void Grant(params string[] permissions)
            => _permissionService.Setup(s => s.GetGrantedPermissionsAsync(5, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase));

        private Task<GetModulesHierarchyOutputDTO> Execute() =>
            new GetModulesHierarchyByUserLoggedInputPort(_moduleService.Object, _operationService.Object, _permissionService.Object, _currentUser.Object)
                .ExecuteAsync(new EmptyInputDTO<GetModulesHierarchyOutputDTO>());

        [Fact]
        public async Task Muestra_solo_lo_concedido_con_sus_padres()
        {
            Grant("USERS", "USERS.CREATE");

            var output = await Execute();

            var root = Assert.Single(output.Modules);
            Assert.Equal("SECURITY", root.Code);
            var users = Assert.Single(root.Children);
            Assert.Equal("USERS", users.Code);
            Assert.Equal(["USERS.CREATE"], users.Operations.Select(o => o.Permissions));
        }

        [Fact]
        public async Task Sin_permisos_el_menu_queda_vacio()
        {
            Grant();

            Assert.Empty((await Execute()).Modules);
        }

        [Fact]
        public async Task Full_access_ve_todo_ordenado()
        {
            Grant("ADMIN.FULL_ACCESS");

            var output = await Execute();

            var root = Assert.Single(output.Modules);
            Assert.Equal(["USERS", "MODULES"], root.Children.Select(c => c.Code));
            Assert.All(root.Children, c => Assert.Equal(2, c.Operations.Count));
        }
    }
}
