using Apps.Template.Api.Business.Rules.Security;

namespace Apps.Template.Api.Tests.Rules.Security
{
    /// <summary>Cubre la decisión de permisos: OR entre requeridos y ADMIN.FULL_ACCESS que pasa siempre.</summary>
    public class PermissionRulesTests
    {
        private static HashSet<string> Granted(params string[] permissions) => new(permissions, StringComparer.OrdinalIgnoreCase);

        [Fact]
        public void Con_uno_de_los_requeridos_concede()
        {
            Assert.True(PermissionRules.IsGranted(Granted("USERS", "USERS.CREATE"), ["MODULES.CREATE", "USERS.CREATE"]));
        }

        [Fact]
        public void Sin_ninguno_de_los_requeridos_niega()
        {
            Assert.False(PermissionRules.IsGranted(Granted("USERS", "USERS.CREATE"), ["USERS.EDIT"]));
        }

        [Fact]
        public void Una_operacion_no_es_global_entre_pantallas()
        {
            Assert.False(PermissionRules.IsGranted(Granted("USERS.CREATE"), ["MODULES.CREATE"]));
        }

        [Fact]
        public void Full_access_concede_aunque_no_se_liste()
        {
            Assert.True(PermissionRules.IsGranted(Granted("ADMIN.FULL_ACCESS"), ["EMPLOYEES.CREATE"]));
            Assert.True(PermissionRules.HasFullAccess(Granted("admin.full_access")));
        }

        [Fact]
        public void Sin_permisos_niega()
        {
            Assert.False(PermissionRules.IsGranted(Granted(), ["USERS"]));
        }

        [Theory]
        [InlineData(" users ", "USERS")]
        [InlineData("user_permissions", "USER_PERMISSIONS")]
        [InlineData(null, "")]
        public void Normaliza_codigos(string? input, string expected)
        {
            Assert.Equal(expected, PermissionRules.NormalizeCode(input));
        }

        [Fact]
        public void Normalizar_una_lista_quita_vacios_y_repetidos()
        {
            Assert.Equal(["CREATE", "EDIT"], PermissionRules.NormalizeCodes(["create", " ", "EDIT", "Create ", null]));
        }

        [Fact]
        public void Compone_el_permiso_con_punto()
        {
            Assert.Equal("USERS.CREATE", PermissionRules.Compose("USERS", "CREATE"));
        }
    }
}
