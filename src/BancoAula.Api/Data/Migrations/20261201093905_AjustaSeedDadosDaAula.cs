using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoAula.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjustaSeedDadosDaAula : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cidade", "Nome" },
                values: new object[] { "Campo Grande", "Centro" });

            migrationBuilder.UpdateData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cidade", "Nome" },
                values: new object[] { "Campo Grande", "Moreninhas" });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cidade", "Cpf", "Email", "Nome" },
                values: new object[] { "Campo Grande", "11111111111", null, "João da Silva" });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cidade", "Cpf", "Email", "Nome" },
                values: new object[] { "Campo Grande", "22222222222", null, "Maria Oliveira" });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Cidade",
                value: "Campo Grande");

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Cidade",
                value: "Campo Grande");

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 5,
                column: "Cidade",
                value: "Campo Grande");

            migrationBuilder.UpdateData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 5,
                column: "AgenciaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 6,
                column: "AgenciaId",
                value: 2);

            // a agência 3 só pode sair depois que as contas 5 e 6 mudaram de agência (chave estrangeira)
            migrationBuilder.DeleteData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cidade", "Nome" },
                values: new object[] { "Florianópolis", "Agência Centro" });

            migrationBuilder.UpdateData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cidade", "Nome" },
                values: new object[] { "Florianópolis", "Agência Trindade" });

            migrationBuilder.InsertData(
                table: "Agencias",
                columns: new[] { "Id", "Cidade", "Nome" },
                values: new object[] { 3, "Joinville", "Agência América" });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cidade", "Cpf", "Email", "Nome" },
                values: new object[] { "Florianópolis", "12345678901", "ana.souza@email.com", "Ana Paula Souza" });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cidade", "Cpf", "Email", "Nome" },
                values: new object[] { "São José", "23456789012", "bruno.lima@email.com", "Bruno Henrique Lima" });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Cidade",
                value: "Florianópolis");

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Cidade",
                value: "Joinville");

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 5,
                column: "Cidade",
                value: "Joinville");

            migrationBuilder.UpdateData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 5,
                column: "AgenciaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Contas",
                keyColumn: "Id",
                keyValue: 6,
                column: "AgenciaId",
                value: 3);
        }
    }
}
