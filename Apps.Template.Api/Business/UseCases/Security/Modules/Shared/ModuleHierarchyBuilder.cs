using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.Shared
{
    /// <summary>
    /// Arma el árbol de módulos que consumen el menú y la pantalla de permisos. Lo comparten
    /// GetModulesHierarchy (catálogo completo) y GetModulesHierarchyByUserLogged (solo lo del usuario).
    /// </summary>
    public static class ModuleHierarchyBuilder
    {
        /// <param name="modules">Módulos a incluir, con sus <c>ModuleOperations</c> cargadas.</param>
        /// <param name="operations">Operaciones activas del catálogo.</param>
        /// <param name="includeModule">Qué módulos se ven. Los padres de un módulo visible se agregan solos.</param>
        /// <param name="includeOperation">Qué permiso <c>MODULO.OPERACION</c> se lista en cada módulo.</param>
        public static List<GetModuleHierarchyItemOutputDTO> Build(
            IReadOnlyCollection<ModuleEntity> modules,
            IReadOnlyCollection<OperationEntity> operations,
            Func<string, bool> includeModule,
            Func<string, bool> includeOperation)
        {
            var allByCode = modules.ToDictionary(x => x.Code);
            var operationsByCode = operations.Where(x => x.IsActive).ToDictionary(x => x.Code);

            // Visibles más sus ancestros, para que el árbol no quede con huecos.
            var selected = new HashSet<string>();
            foreach (var module in modules.Where(x => includeModule(x.Code)))
            {
                string? code = module.Code;
                while (code is not null && allByCode.TryGetValue(code, out var current) && selected.Add(code))
                    code = current.ParentCode;
            }

            var lookup = modules
                .Where(x => selected.Contains(x.Code))
                .Select(x => new GetModuleHierarchyItemOutputDTO
                {
                    Id = x.Id,
                    Code = x.Code,
                    ParentCode = x.ParentCode,
                    Name = x.Name,
                    Title = x.Title,
                    Subtitle = x.Subtitle,
                    Description = x.Description,
                    Icon = x.Icon,
                    Type = x.Type,
                    Url = x.Url,
                    Order = x.Order,
                    IsActive = x.IsActive,
                    Operations = x.ModuleOperations
                        .Where(mo => mo.IsActive && !mo.IsDeleted && operationsByCode.ContainsKey(mo.OperationCode))
                        .Select(mo => PermissionRules.Compose(x.Code, mo.OperationCode))
                        .Where(includeOperation)
                        .Select(permission =>
                        {
                            var operation = operationsByCode[permission[(x.Code.Length + 1)..]];
                            return new OperationItemsDTO
                            {
                                Code = operation.Code,
                                Name = operation.Name,
                                Permissions = permission
                            };
                        })
                        .OrderBy(o => o.Name)
                        .ToList()
                })
                .ToDictionary(x => x.Code);

            foreach (var item in lookup.Values)
            {
                if (item.ParentCode is not null && lookup.TryGetValue(item.ParentCode, out var parent))
                    parent.Children.Add(item);
            }

            foreach (var item in lookup.Values)
                item.Children = [.. item.Children.OrderBy(x => x.Order).ThenBy(x => x.Title)];

            return lookup.Values
                .Where(x => x.ParentCode is null || !lookup.ContainsKey(x.ParentCode))
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Title)
                .ToList();
        }
    }
}
