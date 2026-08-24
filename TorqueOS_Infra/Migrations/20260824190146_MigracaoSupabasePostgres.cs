using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TorqueOS_Infra.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoSupabasePostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    ID_Cliente = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "text", nullable: false),
                    Contato = table.Column<string>(type: "text", nullable: false),
                    DT_Cadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Usuario = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.ID_Cliente);
                });

            migrationBuilder.CreateTable(
                name: "Peca",
                columns: table => new
                {
                    ID_Peca = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CodigoSKU = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UnidadeMedida = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "UN"),
                    QuantidadeAtual = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    QuantidadeMinima = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 1m),
                    PrecoCusto = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    PrecoVenda = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peca", x => x.ID_Peca);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    ID_Usuario = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    SenhaHash = table.Column<string>(type: "text", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    Ultimo_Login = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TentativasFalhas = table.Column<int>(type: "integer", nullable: false),
                    BloqueioAte = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TokenRecuperacao = table.Column<string>(type: "text", nullable: true),
                    TokenRecuperacaoExpiracao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Perfil = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.ID_Usuario);
                });

            migrationBuilder.CreateTable(
                name: "Veiculo",
                columns: table => new
                {
                    ID_Veiculo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ID_Cliente1 = table.Column<int>(type: "integer", nullable: true),
                    Placa = table.Column<string>(type: "text", nullable: true),
                    Marca = table.Column<string>(type: "text", nullable: true),
                    Modelo = table.Column<string>(type: "text", nullable: true),
                    Ano = table.Column<string>(type: "text", nullable: true),
                    Usuario = table.Column<string>(type: "text", nullable: true)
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
                    ID_Acesso = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ID_Usuario1 = table.Column<int>(type: "integer", nullable: true),
                    EmailTentativa = table.Column<string>(type: "text", nullable: true),
                    DataHoraAcesso = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IP_Address = table.Column<string>(type: "text", nullable: true),
                    UserAgent = table.Column<string>(type: "text", nullable: true),
                    Sucesso = table.Column<bool>(type: "boolean", nullable: false),
                    MotivoFalha = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acesso", x => x.ID_Acesso);
                    table.ForeignKey(
                        name: "FK_Acesso_Usuario_ID_Usuario1",
                        column: x => x.ID_Usuario1,
                        principalTable: "Usuario",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Servico",
                columns: table => new
                {
                    ID_Servico = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ID_Cliente1 = table.Column<int>(type: "integer", nullable: true),
                    ID_Veiculo1 = table.Column<int>(type: "integer", nullable: true),
                    Cod_Pedido = table.Column<int>(type: "integer", nullable: true),
                    Dt_Entrada = table.Column<DateOnly>(type: "date", nullable: false),
                    Dt_Saida = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: true),
                    Duracao = table.Column<TimeOnly>(type: "time without time zone", nullable: true)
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
                    ID_ItemServico = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ID_Servico1 = table.Column<int>(type: "integer", nullable: true),
                    Tipo = table.Column<string>(type: "text", nullable: true),
                    Descricao = table.Column<string>(type: "text", nullable: true),
                    DT_Item = table.Column<DateOnly>(type: "date", nullable: true),
                    Quantidade = table.Column<decimal>(type: "numeric", nullable: true),
                    Valor_Unitario = table.Column<decimal>(type: "numeric", nullable: true),
                    Valor_Total = table.Column<decimal>(type: "numeric", nullable: true),
                    ID_Peca = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemServico", x => x.ID_ItemServico);
                    table.ForeignKey(
                        name: "FK_ItemServico_Peca_ID_Peca",
                        column: x => x.ID_Peca,
                        principalTable: "Peca",
                        principalColumn: "ID_Peca",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ItemServico_Servico_ID_Servico1",
                        column: x => x.ID_Servico1,
                        principalTable: "Servico",
                        principalColumn: "ID_Servico");
                });

            migrationBuilder.CreateTable(
                name: "LancamentoFinanceiro",
                columns: table => new
                {
                    ID_Lancamento = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    DataVencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    DataPagamento = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    FormaPagamento = table.Column<int>(type: "integer", nullable: false),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ID_Servico = table.Column<int>(type: "integer", nullable: true),
                    ID_Cliente = table.Column<int>(type: "integer", nullable: true),
                    Observacoes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LancamentoFinanceiro", x => x.ID_Lancamento);
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_Cliente_ID_Cliente",
                        column: x => x.ID_Cliente,
                        principalTable: "Cliente",
                        principalColumn: "ID_Cliente",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_Servico_ID_Servico",
                        column: x => x.ID_Servico,
                        principalTable: "Servico",
                        principalColumn: "ID_Servico",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MovimentacaoEstoque",
                columns: table => new
                {
                    ID_Movimentacao = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ID_Peca = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Quantidade = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    SaldoAnterior = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    SaldoPosterior = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ID_Servico = table.Column<int>(type: "integer", nullable: true),
                    Observacao = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ID_Usuario = table.Column<int>(type: "integer", nullable: true),
                    DataMovimentacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimentacaoEstoque", x => x.ID_Movimentacao);
                    table.ForeignKey(
                        name: "FK_MovimentacaoEstoque_Peca_ID_Peca",
                        column: x => x.ID_Peca,
                        principalTable: "Peca",
                        principalColumn: "ID_Peca",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovimentacaoEstoque_Servico_ID_Servico",
                        column: x => x.ID_Servico,
                        principalTable: "Servico",
                        principalColumn: "ID_Servico",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MovimentacaoEstoque_Usuario_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuario",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Acesso_ID_Usuario1",
                table: "Acesso",
                column: "ID_Usuario1");

            migrationBuilder.CreateIndex(
                name: "IX_ItemServico_ID_Peca",
                table: "ItemServico",
                column: "ID_Peca");

            migrationBuilder.CreateIndex(
                name: "IX_ItemServico_ID_Servico1",
                table: "ItemServico",
                column: "ID_Servico1");

            migrationBuilder.CreateIndex(
                name: "IX_LancamentoFinanceiro_ID_Cliente",
                table: "LancamentoFinanceiro",
                column: "ID_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_LancamentoFinanceiro_ID_Servico",
                table: "LancamentoFinanceiro",
                column: "ID_Servico");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoEstoque_ID_Peca",
                table: "MovimentacaoEstoque",
                column: "ID_Peca");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoEstoque_ID_Servico",
                table: "MovimentacaoEstoque",
                column: "ID_Servico");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoEstoque_ID_Usuario",
                table: "MovimentacaoEstoque",
                column: "ID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Peca_CodigoSKU",
                table: "Peca",
                column: "CodigoSKU");

            migrationBuilder.CreateIndex(
                name: "IX_Servico_ID_Cliente1",
                table: "Servico",
                column: "ID_Cliente1");

            migrationBuilder.CreateIndex(
                name: "IX_Servico_ID_Veiculo1",
                table: "Servico",
                column: "ID_Veiculo1");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Email",
                table: "Usuario",
                column: "Email",
                unique: true);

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
                name: "LancamentoFinanceiro");

            migrationBuilder.DropTable(
                name: "MovimentacaoEstoque");

            migrationBuilder.DropTable(
                name: "Peca");

            migrationBuilder.DropTable(
                name: "Servico");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Veiculo");

            migrationBuilder.DropTable(
                name: "Cliente");
        }
    }
}
