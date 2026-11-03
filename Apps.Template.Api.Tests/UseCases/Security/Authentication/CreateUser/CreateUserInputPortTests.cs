using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser;
using Moq;

namespace Apps.Template.Api.Tests.UseCases.Security.Authentication.CreateUser
{
    /// <summary>Cubre que el usuario se crea activo, nunca desarrollador y con la contraseña cifrada.</summary>
    public class CreateUserInputPortTests
    {
        private readonly Mock<IUserService> _userService = new();

        [Fact]
        public async Task Guarda_una_vez_activo_sin_privilegio_de_desarrollador_y_con_hash()
        {
            UserEntity? saved = null;
            _userService.Setup(s => s.CreateAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()))
                .Callback<UserEntity, CancellationToken>((u, _) => saved = u)
                .ReturnsAsync((UserEntity u, CancellationToken _) => { u.Id = 21; return u; });

            var output = await new CreateUserInputPort(_userService.Object).ExecuteAsync(
                new CreateUserInputDTO { EmployeeId = 3, Username = " jperez ", Password = "Secreta123" });

            _userService.Verify(s => s.CreateAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(saved);
            Assert.Equal("jperez", saved.Username);
            Assert.True(saved.IsActive);
            Assert.False(saved.IsDeveloper);
            Assert.NotEqual("Secreta123", saved.Credential);
            Assert.True(BCrypt.Net.BCrypt.Verify("Secreta123", saved.Credential));
            Assert.Equal(21, output.Id);
        }
    }
}
