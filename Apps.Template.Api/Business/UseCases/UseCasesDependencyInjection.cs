using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;
using Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser;
using Apps.Template.Api.Business.UseCases.Security.Authentication.Login;
using Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleByCode;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchyByUserLogged;
using Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule;
using Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser;
using Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations;
using Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation;

namespace Apps.Template.Api.Business.UseCases
{
    public static class UseCasesDependencyInjection
    {
        public static IServiceCollection AddUseCasesDependencies(
        this IServiceCollection services)
        {
            // Aquí agregas las dependencias de los interactors, Los services no deben agregarse aqui ni en los metodos AddDependency
            CreateEmployeeInteractor.AddDependency(services);
            LoginInteractor.AddDependency(services);
            CreateUserInteractor.AddDependency(services);

            SaveModuleInteractor.AddDependency(services);
            SaveOperationInteractor.AddDependency(services);
            GetAllModulesInteractor.AddDependency(services);
            GetAllOperationsInteractor.AddDependency(services);
            GetModuleByCodeInteractor.AddDependency(services);
            GetModulesHierarchyInteractor.AddDependency(services);
            GetModulesHierarchyByUserLoggedInteractor.AddDependency(services);
            AssignModuleToUserInteractor.AddDependency(services);
            AssignOperationToUserInteractor.AddDependency(services);


            return services;
        }
    }
}
