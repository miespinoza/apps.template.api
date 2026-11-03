using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apps.Template.Api.Migrations
{
    /// <summary>
    /// Saca los datos semilla del modelo (<c>HasData</c>) sin tocar la base. Los datos se siembran con
    /// SQL idempotente (skill migraciones): los Ids fijos de HasData chocan con filas creadas a mano.
    /// EF generó DeleteData/InsertData para las filas que ya sembraron Initial, InitialSecurity y
    /// SecuritySeedInitial; se quitaron a propósito porque esas filas se conservan. Up y Down vacíos:
    /// solo cambia el snapshot del modelo.
    /// </summary>
    public partial class RemoveHasDataSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Sin cambios en la base: las filas sembradas antes se conservan.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Sin cambios en la base: el Up no tocó datos.
        }
    }
}
