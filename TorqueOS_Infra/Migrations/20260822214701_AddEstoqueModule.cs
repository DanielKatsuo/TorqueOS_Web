using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TorqueOS_Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddEstoqueModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""Peca"" (
                    ""ID_Peca"" INTEGER NOT NULL CONSTRAINT ""PK_Peca"" PRIMARY KEY AUTOINCREMENT,
                    ""CodigoSKU"" TEXT NOT NULL,
                    ""Nome"" TEXT NOT NULL,
                    ""Categoria"" TEXT NOT NULL,
                    ""UnidadeMedida"" TEXT NOT NULL DEFAULT 'UN',
                    ""QuantidadeAtual"" decimal(18,2) NOT NULL DEFAULT 0.0,
                    ""QuantidadeMinima"" decimal(18,2) NOT NULL DEFAULT 1.0,
                    ""PrecoCusto"" decimal(18,2) NOT NULL DEFAULT 0.0,
                    ""PrecoVenda"" decimal(18,2) NOT NULL DEFAULT 0.0,
                    ""Ativo"" INTEGER NOT NULL DEFAULT 1,
                    ""DataCriacao"" TEXT NOT NULL
                );

                CREATE INDEX IF NOT EXISTS ""IX_Peca_CodigoSKU"" ON ""Peca"" (""CodigoSKU"");

                CREATE TABLE IF NOT EXISTS ""MovimentacaoEstoque"" (
                    ""ID_Movimentacao"" INTEGER NOT NULL CONSTRAINT ""PK_MovimentacaoEstoque"" PRIMARY KEY AUTOINCREMENT,
                    ""ID_Peca"" INTEGER NOT NULL,
                    ""Tipo"" INTEGER NOT NULL,
                    ""Quantidade"" decimal(18,2) NOT NULL,
                    ""SaldoAnterior"" decimal(18,2) NOT NULL,
                    ""SaldoPosterior"" decimal(18,2) NOT NULL,
                    ""ID_Servico"" INTEGER NULL,
                    ""Observacao"" TEXT NULL,
                    ""ID_Usuario"" INTEGER NULL,
                    ""DataMovimentacao"" TEXT NOT NULL,
                    CONSTRAINT ""FK_MovimentacaoEstoque_Peca_ID_Peca"" FOREIGN KEY (""ID_Peca"") REFERENCES ""Peca"" (""ID_Peca"") ON DELETE CASCADE,
                    CONSTRAINT ""FK_MovimentacaoEstoque_Servico_ID_Servico"" FOREIGN KEY (""ID_Servico"") REFERENCES ""Servico"" (""ID_Servico"") ON DELETE SET NULL,
                    CONSTRAINT ""FK_MovimentacaoEstoque_Usuario_ID_Usuario"" FOREIGN KEY (""ID_Usuario"") REFERENCES ""Usuario"" (""ID_Usuario"") ON DELETE SET NULL
                );

                CREATE INDEX IF NOT EXISTS ""IX_MovimentacaoEstoque_ID_Peca"" ON ""MovimentacaoEstoque"" (""ID_Peca"");
                CREATE INDEX IF NOT EXISTS ""IX_MovimentacaoEstoque_ID_Servico"" ON ""MovimentacaoEstoque"" (""ID_Servico"");
                CREATE INDEX IF NOT EXISTS ""IX_MovimentacaoEstoque_ID_Usuario"" ON ""MovimentacaoEstoque"" (""ID_Usuario"");
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovimentacaoEstoque");

            migrationBuilder.DropTable(
                name: "Peca");
        }
    }
}
