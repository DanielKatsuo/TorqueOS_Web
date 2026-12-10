using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TorqueOS_Infra.Migrations
{
    /// <inheritdoc />
    public partial class MultiTenancyEmpresaEPermissoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Peca_CodigoSKU",
                table: "Peca");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "Veiculo",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"ALTER TABLE ""Veiculo"" ADD COLUMN IF NOT EXISTS ""Quilometragem"" integer;");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Ultimo_Login",
                table: "Usuario",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "TokenRecuperacaoExpiracao",
                table: "Usuario",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCadastro",
                table: "Usuario",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Usuario",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "BloqueioAte",
                table: "Usuario",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "Usuario",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsDono",
                table: "Usuario",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"ALTER TABLE ""Usuario"" ADD COLUMN IF NOT EXISTS ""SecurityStamp"" text;");

            migrationBuilder.Sql(@"ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""DefeitoReclamado"" character varying(1000);");

            migrationBuilder.Sql(@"ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""Desconto"" numeric(18,2) DEFAULT 0.0;");

            migrationBuilder.Sql(@"ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""Diagnostico"" character varying(1000);");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "Servico",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""Quilometragem"" integer;");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCriacao",
                table: "Peca",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "Peca",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataMovimentacao",
                table: "MovimentacaoEstoque",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "MovimentacaoEstoque",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCadastro",
                table: "LancamentoFinanceiro",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "LancamentoFinanceiro",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_Cadastro",
                table: "Cliente",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "Cliente",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataHoraAcesso",
                table: "Acesso",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "Acesso",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Empresa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomeFantasia = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    RazaoSocial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CNPJ = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Telefone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Endereco = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Estado = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CEP = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    LogoUrl = table.Column<string>(type: "text", nullable: true),
                    TermoGarantiaPadrao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    DataCriacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioPermissao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Modulo = table.Column<int>(type: "integer", nullable: false),
                    PodeAcessar = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioPermissao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioPermissao_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuarioPermissao_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Veiculo_EmpresaId",
                table: "Veiculo",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_EmpresaId",
                table: "Usuario",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Servico_EmpresaId",
                table: "Servico",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Peca_EmpresaId",
                table: "Peca",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Peca_EmpresaId_CodigoSKU",
                table: "Peca",
                columns: new[] { "EmpresaId", "CodigoSKU" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoEstoque_EmpresaId",
                table: "MovimentacaoEstoque",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_LancamentoFinanceiro_EmpresaId",
                table: "LancamentoFinanceiro",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_EmpresaId",
                table: "Cliente",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Acesso_EmpresaId",
                table: "Acesso",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Empresa_CNPJ",
                table: "Empresa",
                column: "CNPJ");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioPermissao_EmpresaId",
                table: "UsuarioPermissao",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioPermissao_UsuarioId_Modulo",
                table: "UsuarioPermissao",
                columns: new[] { "UsuarioId", "Modulo" },
                unique: true);

            migrationBuilder.Sql(@"
DO $$
DECLARE
    v_empresa_id integer;
BEGIN
    IF EXISTS (SELECT 1 FROM ""Usuario"")
       OR EXISTS (SELECT 1 FROM ""Cliente"")
       OR EXISTS (SELECT 1 FROM ""Veiculo"")
       OR EXISTS (SELECT 1 FROM ""Servico"")
       OR EXISTS (SELECT 1 FROM ""Peca"")
       OR EXISTS (SELECT 1 FROM ""MovimentacaoEstoque"")
       OR EXISTS (SELECT 1 FROM ""LancamentoFinanceiro"")
       OR EXISTS (SELECT 1 FROM ""Acesso"")
    THEN
        SELECT ""Id"" INTO v_empresa_id FROM ""Empresa"" ORDER BY ""Id"" LIMIT 1;
        IF v_empresa_id IS NULL THEN
            INSERT INTO ""Empresa"" (""NomeFantasia"", ""RazaoSocial"", ""Ativo"", ""DataCriacao"", ""TermoGarantiaPadrao"")
            VALUES (
                'TorqueOS Centro Automotivo',
                'TorqueOS Gestão Automotiva Ltda.',
                TRUE,
                NOW(),
                E'Garantia legal de 90 (noventa) dias para peças e serviços conforme o Art. 26 do CDC.\nA garantia não cobre avarias decorrentes de mau uso, acidentes ou intervenção de terceiros.\nVeículo inspecionado e liberado mediante teste de rodagem e conferência dos itens descritos.'
            )
            RETURNING ""Id"" INTO v_empresa_id;
        END IF;

        UPDATE ""Usuario"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""Usuario"" SET ""IsDono"" = TRUE WHERE ""Perfil"" = 'Admin';
        UPDATE ""Usuario"" SET ""SecurityStamp"" = md5(random()::text || clock_timestamp()::text) WHERE ""SecurityStamp"" IS NULL OR ""SecurityStamp"" = '';
        UPDATE ""Cliente"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""Veiculo"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""Servico"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""Peca"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""MovimentacaoEstoque"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""LancamentoFinanceiro"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;
        UPDATE ""Acesso"" SET ""EmpresaId"" = v_empresa_id WHERE ""EmpresaId"" = 0;

        INSERT INTO ""UsuarioPermissao"" (""UsuarioId"", ""EmpresaId"", ""Modulo"", ""PodeAcessar"")
        SELECT u.""ID_Usuario"", u.""EmpresaId"", m.modulo, TRUE
        FROM ""Usuario"" u
        CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8)) AS m(modulo)
        WHERE u.""IsDono"" = TRUE
        ON CONFLICT (""UsuarioId"", ""Modulo"") DO NOTHING;
    END IF;
END $$;
");

            migrationBuilder.AddForeignKey(
                name: "FK_Acesso_Empresa_EmpresaId",
                table: "Acesso",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cliente_Empresa_EmpresaId",
                table: "Cliente",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LancamentoFinanceiro_Empresa_EmpresaId",
                table: "LancamentoFinanceiro",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MovimentacaoEstoque_Empresa_EmpresaId",
                table: "MovimentacaoEstoque",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Peca_Empresa_EmpresaId",
                table: "Peca",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Servico_Empresa_EmpresaId",
                table: "Servico",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuario_Empresa_EmpresaId",
                table: "Usuario",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Veiculo_Empresa_EmpresaId",
                table: "Veiculo",
                column: "EmpresaId",
                principalTable: "Empresa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Acesso_Empresa_EmpresaId",
                table: "Acesso");

            migrationBuilder.DropForeignKey(
                name: "FK_Cliente_Empresa_EmpresaId",
                table: "Cliente");

            migrationBuilder.DropForeignKey(
                name: "FK_LancamentoFinanceiro_Empresa_EmpresaId",
                table: "LancamentoFinanceiro");

            migrationBuilder.DropForeignKey(
                name: "FK_MovimentacaoEstoque_Empresa_EmpresaId",
                table: "MovimentacaoEstoque");

            migrationBuilder.DropForeignKey(
                name: "FK_Peca_Empresa_EmpresaId",
                table: "Peca");

            migrationBuilder.DropForeignKey(
                name: "FK_Servico_Empresa_EmpresaId",
                table: "Servico");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuario_Empresa_EmpresaId",
                table: "Usuario");

            migrationBuilder.DropForeignKey(
                name: "FK_Veiculo_Empresa_EmpresaId",
                table: "Veiculo");

            migrationBuilder.DropTable(
                name: "UsuarioPermissao");

            migrationBuilder.DropTable(
                name: "Empresa");

            migrationBuilder.DropIndex(
                name: "IX_Veiculo_EmpresaId",
                table: "Veiculo");

            migrationBuilder.DropIndex(
                name: "IX_Usuario_EmpresaId",
                table: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Servico_EmpresaId",
                table: "Servico");

            migrationBuilder.DropIndex(
                name: "IX_Peca_EmpresaId",
                table: "Peca");

            migrationBuilder.DropIndex(
                name: "IX_Peca_EmpresaId_CodigoSKU",
                table: "Peca");

            migrationBuilder.DropIndex(
                name: "IX_MovimentacaoEstoque_EmpresaId",
                table: "MovimentacaoEstoque");

            migrationBuilder.DropIndex(
                name: "IX_LancamentoFinanceiro_EmpresaId",
                table: "LancamentoFinanceiro");

            migrationBuilder.DropIndex(
                name: "IX_Cliente_EmpresaId",
                table: "Cliente");

            migrationBuilder.DropIndex(
                name: "IX_Acesso_EmpresaId",
                table: "Acesso");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Veiculo");

            migrationBuilder.DropColumn(
                name: "Quilometragem",
                table: "Veiculo");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "IsDono",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "SecurityStamp",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "DefeitoReclamado",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "Desconto",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "Diagnostico",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "Quilometragem",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Peca");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "MovimentacaoEstoque");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "LancamentoFinanceiro");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Cliente");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Acesso");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Ultimo_Login",
                table: "Usuario",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "TokenRecuperacaoExpiracao",
                table: "Usuario",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCadastro",
                table: "Usuario",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Usuario",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "BloqueioAte",
                table: "Usuario",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCriacao",
                table: "Peca",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataMovimentacao",
                table: "MovimentacaoEstoque",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCadastro",
                table: "LancamentoFinanceiro",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_Cadastro",
                table: "Cliente",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataHoraAcesso",
                table: "Acesso",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.CreateIndex(
                name: "IX_Peca_CodigoSKU",
                table: "Peca",
                column: "CodigoSKU");
        }
    }
}
