using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TorqueOS_Infra.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    ID_Cliente = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: true),
                    Contato = table.Column<string>(type: "TEXT", nullable: true),
                    DT_Cadastro = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Usuario = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => new { x.ID_Cliente, x.Nome, x.Contato });
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    ID_Usuario = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    Senha = table.Column<string>(type: "TEXT", nullable: true),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: true),
                    Ultimo_Login = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.ID_Usuario);
                });

            migrationBuilder.CreateTable(
                name: "Veiculo",
                columns: table => new
                {
                    ID_Veiculo = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ID_Cliente1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Placa = table.Column<string>(type: "TEXT", nullable: true),
                    Marca = table.Column<string>(type: "TEXT", nullable: true),
                    Modelo = table.Column<string>(type: "TEXT", nullable: true),
                    Ano = table.Column<string>(type: "TEXT", nullable: true),
                    Usuario = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veiculo", x => x.ID_Veiculo);
                    table.ForeignKey(
                        name: "FK_Veiculo_Cliente_ID_Cliente1",
                        column: x => x.ID_Cliente1,
                        principalTable: "Cliente",
                        principalColumn: "ID_Cliente");
                });

            migrationBuilder.CreateTable(
                name: "Acesso",
                columns: table => new
                {
                    ID_Acesso = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ID_Usuario1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Dt_Acesso = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Hr_Acesso = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    IP_Address = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acesso", x => x.ID_Acesso);
                    table.ForeignKey(
                        name: "FK_Acesso_Usuario_ID_Usuario1",
                        column: x => x.ID_Usuario1,
                        principalTable: "Usuario",
                        principalColumn: "ID_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "Servico",
                columns: table => new
                {
                    ID_Servico = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ID_Cliente1 = table.Column<int>(type: "INTEGER", nullable: true),
                    ID_Veiculo1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Cod_Pedido = table.Column<int>(type: "INTEGER", nullable: true),
                    Dt_Entrada = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Dt_Saida = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: true),
                    Duracao = table.Column<TimeOnly>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servico", x => x.ID_Servico);
                    table.ForeignKey(
                        name: "FK_Servico_Cliente_ID_Cliente1",
                        column: x => x.ID_Cliente1,
                        principalTable: "Cliente",
                        principalColumn: "ID_Cliente");
                    table.ForeignKey(
                        name: "FK_Servico_Veiculo_ID_Veiculo1",
                        column: x => x.ID_Veiculo1,
                        principalTable: "Veiculo",
                        principalColumn: "ID_Veiculo");
                });

            migrationBuilder.CreateTable(
                name: "ItemServico",
                columns: table => new
                {
                    ID_ItemServico = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ID_Servico1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Tipo = table.Column<string>(type: "TEXT", nullable: true),
                    Descricao = table.Column<string>(type: "TEXT", nullable: true),
                    DT_Item = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Quantidade = table.Column<decimal>(type: "TEXT", nullable: true),
                    Valor_Unitario = table.Column<decimal>(type: "TEXT", nullable: true),
                    Valor_Total = table.Column<decimal>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemServico", x => x.ID_ItemServico);
                    table.ForeignKey(
                        name: "FK_ItemServico_Servico_ID_Servico1",
                        column: x => x.ID_Servico1,
                        principalTable: "Servico",
                        principalColumn: "ID_Servico");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Acesso_ID_Usuario1",
                table: "Acesso",
                column: "ID_Usuario1");

            migrationBuilder.CreateIndex(
                name: "IX_ItemServico_ID_Servico1",
                table: "ItemServico",
                column: "ID_Servico1");

            migrationBuilder.CreateIndex(
                name: "IX_Servico_ID_Cliente1",
                table: "Servico",
                column: "ID_Cliente1");

            migrationBuilder.CreateIndex(
                name: "IX_Servico_ID_Veiculo1",
                table: "Servico",
                column: "ID_Veiculo1");

            migrationBuilder.CreateIndex(
                name: "IX_Veiculo_ID_Cliente1",
                table: "Veiculo",
                column: "ID_Cliente1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Acesso");

            migrationBuilder.DropTable(
                name: "ItemServico");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Servico");

            migrationBuilder.DropTable(
                name: "Veiculo");

            migrationBuilder.DropTable(
                name: "Cliente");
        }
    }
}
