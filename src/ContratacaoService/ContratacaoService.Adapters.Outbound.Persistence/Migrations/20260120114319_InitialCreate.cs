using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContratacaoService.Adapters.Outbound.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "contratacoes");

            migrationBuilder.CreateTable(
                name: "contratacoes",
                schema: "contratacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PropostaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContratadaEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contratacoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "propostas_status_cache",
                schema: "contratacoes",
                columns: table => new
                {
                    PropostaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_propostas_status_cache", x => x.PropostaId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_contratacoes_PropostaId",
                schema: "contratacoes",
                table: "contratacoes",
                column: "PropostaId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contratacoes",
                schema: "contratacoes");

            migrationBuilder.DropTable(
                name: "propostas_status_cache",
                schema: "contratacoes");
        }
    }
}
