using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Infra.Data
{
    public static class DbInitializer
    {
        public const string DemoEmail = "demo@torqueos.com.br";
        public const string DemoEmpresaNome = "TorqueOS Demo — Centro Automotivo";

        public const string TermoGarantiaPadraoTexto =
            "Garantia legal de 90 (noventa) dias para peças e serviços conforme o Art. 26 do CDC.\n" +
            "A garantia não cobre avarias decorrentes de mau uso, acidentes ou intervenção de terceiros.\n" +
            "Veículo inspecionado e liberado mediante teste de rodagem e conferência dos itens descritos.";

        public static async Task SeedAdminAsync(
            DataContext context,
            IPasswordHasherService passwordHasher,
            IConfiguration configuration,
            ILogger? logger = null)
        {
            try
            {
                await GarantirTabelaCategoriaPecaAsync(context, logger);

                var empresaPadrao = await context.Empresa
                    .OrderBy(e => e.Id)
                    .FirstOrDefaultAsync();

                if (!await context.Usuario.IgnoreQueryFilters().AnyAsync())
                {
                    var adminEmail = configuration["SeedAdmin:Email"] ?? Environment.GetEnvironmentVariable("SEED_ADMIN_EMAIL");
                    var adminPassword = configuration["SeedAdmin:Password"] ?? Environment.GetEnvironmentVariable("SEED_ADMIN_PASSWORD");

                    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                    {
                        logger?.LogWarning("Nenhum usuário encontrado e variáveis SeedAdmin:Email / SeedAdmin:Password não configuradas. Seed de administrador ignorado por segurança.");
                    }
                    else
                    {
                        var strategy = context.Database.CreateExecutionStrategy();
                        await strategy.ExecuteAsync(async () =>
                        {
                            await using var tx = await context.Database.BeginTransactionAsync();

                            if (empresaPadrao == null)
                            {
                                empresaPadrao = new Empresa
                                {
                                    NomeFantasia = configuration["SeedAdmin:EmpresaNome"] ?? "TorqueOS Centro Automotivo",
                                    RazaoSocial = configuration["SeedAdmin:EmpresaRazaoSocial"] ?? "TorqueOS Gestão Automotiva Ltda.",
                                    Email = adminEmail.Trim().ToLower(),
                                    TermoGarantiaPadrao = TermoGarantiaPadraoTexto,
                                    Ativo = true,
                                    DataCriacao = DateTime.UtcNow
                                };
                                await context.Empresa.AddAsync(empresaPadrao);
                                await context.SaveChangesAsync();
                            }

                            var admin = new Usuarios
                            {
                                EmpresaId = empresaPadrao.Id,
                                Nome = "Administrador",
                                Email = adminEmail.Trim().ToLower(),
                                SenhaHash = passwordHasher.HashPassword(adminPassword),
                                Perfil = "Admin",
                                IsDono = true,
                                Ativo = true,
                                DataCadastro = DateTime.UtcNow,
                                SecurityStamp = Guid.NewGuid().ToString("N")
                            };

                            await context.Usuario.AddAsync(admin);
                            await context.SaveChangesAsync();

                            var permissoes = ModuloSistemaHelper.Todos.Select(m => new UsuarioPermissao
                            {
                                UsuarioId = admin.ID_Usuario,
                                EmpresaId = empresaPadrao.Id,
                                Modulo = m,
                                PodeAcessar = true
                            }).ToList();

                            await context.UsuarioPermissao.AddRangeAsync(permissoes);
                            await context.SaveChangesAsync();

                            await tx.CommitAsync();
                        });

                        logger?.LogInformation("Empresa padrão e usuário administrador (Dono) inicial provisionados via configuração segura.");
                    }
                }

                if (empresaPadrao != null && !await context.Peca.IgnoreQueryFilters().AnyAsync())
                {
                    var pecasIniciais = new List<Pecas>
                    {
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "FL-012",
                            Nome = "Filtro de Óleo PH6017",
                            Categoria = "Filtros",
                            UnidadeMedida = "UN",
                            QuantidadeAtual = 2,
                            QuantidadeMinima = 5,
                            PrecoCusto = 18.50m,
                            PrecoVenda = 38.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "OL-5W30",
                            Nome = "Óleo Sintético 5W30 (1L)",
                            Categoria = "Lubrificantes",
                            UnidadeMedida = "L",
                            QuantidadeAtual = 24,
                            QuantidadeMinima = 10,
                            PrecoCusto = 28.00m,
                            PrecoVenda = 48.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "PS-204",
                            Nome = "Jogo de Pastilhas de Freio Diant.",
                            Categoria = "Freios",
                            UnidadeMedida = "JG",
                            QuantidadeAtual = 0,
                            QuantidadeMinima = 2,
                            PrecoCusto = 75.00m,
                            PrecoVenda = 145.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "FL-AR10",
                            Nome = "Filtro de Ar Motor",
                            Categoria = "Filtros",
                            UnidadeMedida = "UN",
                            QuantidadeAtual = 6,
                            QuantidadeMinima = 3,
                            PrecoCusto = 22.00m,
                            PrecoVenda = 45.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "VEL-NGK",
                            Nome = "Jogo de Velas de Ignição",
                            Categoria = "Motor",
                            UnidadeMedida = "JG",
                            QuantidadeAtual = 1,
                            QuantidadeMinima = 3,
                            PrecoCusto = 65.00m,
                            PrecoVenda = 130.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        }
                    };

                    await context.Peca.AddRangeAsync(pecasIniciais);
                    await context.SaveChangesAsync();
                }

                await GarantirAmbienteDemoAsync(context, passwordHasher, logger);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Erro ao inicializar dados iniciais do banco de dados.");
            }
        }

        private static async Task GarantirTabelaCategoriaPecaAsync(DataContext context, ILogger? logger)
        {
            if (!context.Database.IsRelational())
            {
                return;
            }

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS ""CategoriaPeca"" (
                        ""ID_Categoria"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                        ""EmpresaId"" integer NOT NULL REFERENCES ""Empresa"" (""Id"") ON DELETE RESTRICT,
                        ""Nome"" character varying(60) NOT NULL,
                        ""Ativo"" boolean NOT NULL DEFAULT TRUE,
                        ""DataCriacao"" timestamp without time zone NOT NULL DEFAULT (NOW() AT TIME ZONE 'utc')
                    );
                    CREATE INDEX IF NOT EXISTS ""IX_CategoriaPeca_EmpresaId"" ON ""CategoriaPeca"" (""EmpresaId"");
                    CREATE UNIQUE INDEX IF NOT EXISTS ""IX_CategoriaPeca_EmpresaId_Nome"" ON ""CategoriaPeca"" (""EmpresaId"", lower(""Nome""));

                    INSERT INTO ""CategoriaPeca"" (""EmpresaId"", ""Nome"", ""Ativo"", ""DataCriacao"")
                    SELECT DISTINCT p.""EmpresaId"", TRIM(p.""Categoria""), TRUE, (NOW() AT TIME ZONE 'utc')
                    FROM ""Peca"" p
                    WHERE p.""Ativo"" = TRUE
                      AND p.""Categoria"" IS NOT NULL
                      AND TRIM(p.""Categoria"") <> ''
                    ON CONFLICT DO NOTHING;

                    ALTER TABLE ""LancamentoFinanceiro""
                        ADD COLUMN IF NOT EXISTS ""ID_MovimentacaoEstoque"" integer NULL
                        REFERENCES ""MovimentacaoEstoque"" (""ID_Movimentacao"") ON DELETE SET NULL;
                    CREATE INDEX IF NOT EXISTS ""IX_LancamentoFinanceiro_ID_MovimentacaoEstoque""
                        ON ""LancamentoFinanceiro"" (""ID_MovimentacaoEstoque"");";

                await context.Database.ExecuteSqlRawAsync(sql);
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Não foi possível verificar/criar automaticamente a tabela CategoriaPeca.");
            }
        }

        public static async Task<Usuarios> GarantirAmbienteDemoAsync(
            DataContext context,
            IPasswordHasherService passwordHasher,
            ILogger? logger = null)
        {
            var usuarioExistente = await context.Usuario
                .IgnoreQueryFilters()
                .Include(u => u.Empresa)
                .Include(u => u.Permissoes)
                .FirstOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == DemoEmail);

            if (usuarioExistente != null)
            {
                if (!usuarioExistente.Ativo)
                {
                    usuarioExistente.Ativo = true;
                    await context.SaveChangesAsync();
                }
                if (usuarioExistente.Empresa != null && !usuarioExistente.Empresa.Ativo)
                {
                    usuarioExistente.Empresa.Ativo = true;
                    await context.SaveChangesAsync();
                }

                var temClientesDemo = await context.Cliente
                    .IgnoreQueryFilters()
                    .AnyAsync(c => c.EmpresaId == usuarioExistente.EmpresaId);

                if (!temClientesDemo)
                {
                    await PopularDadosFicticiosDemoAsync(context, usuarioExistente.EmpresaId, usuarioExistente.ID_Usuario);
                }

                return usuarioExistente;
            }

            Usuarios? usuarioDemo = null;
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await context.Database.BeginTransactionAsync();

                var empresaDemo = new Empresa
                {
                    NomeFantasia = DemoEmpresaNome,
                    RazaoSocial = "TorqueOS Demo Serviços Automotivos Ltda.",
                    CNPJ = "12.345.678/0001-90",
                    Telefone = "(11) 3456-7890",
                    Email = DemoEmail,
                    Endereco = "Av. Paulista, 1450 — Bela Vista",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    CEP = "01310-100",
                    TermoGarantiaPadrao = TermoGarantiaPadraoTexto,
                    Ativo = true,
                    DataCriacao = DateTime.UtcNow
                };

                await context.Empresa.AddAsync(empresaDemo);
                await context.SaveChangesAsync();

                usuarioDemo = new Usuarios
                {
                    EmpresaId = empresaDemo.Id,
                    Nome = "Visitante Demo",
                    Email = DemoEmail,
                    SenhaHash = passwordHasher.HashPassword($"Demo@{Guid.NewGuid():N}!9"),
                    Perfil = "Admin",
                    IsDono = true,
                    Ativo = true,
                    DataCadastro = DateTime.UtcNow,
                    SecurityStamp = Guid.NewGuid().ToString("N")
                };

                await context.Usuario.AddAsync(usuarioDemo);
                await context.SaveChangesAsync();

                var permissoes = ModuloSistemaHelper.Todos.Select(m => new UsuarioPermissao
                {
                    UsuarioId = usuarioDemo.ID_Usuario,
                    EmpresaId = empresaDemo.Id,
                    Modulo = m,
                    PodeAcessar = true
                }).ToList();

                await context.UsuarioPermissao.AddRangeAsync(permissoes);
                await context.SaveChangesAsync();

                await tx.CommitAsync();
            });

            await PopularDadosFicticiosDemoAsync(context, usuarioDemo!.EmpresaId, usuarioDemo.ID_Usuario);
            logger?.LogInformation("Ambiente de demonstração (Portfólio) provisionado com dados fictícios.");

            return await context.Usuario
                .IgnoreQueryFilters()
                .Include(u => u.Empresa)
                .Include(u => u.Permissoes)
                .FirstAsync(u => u.ID_Usuario == usuarioDemo.ID_Usuario);
        }

        private static async Task PopularDadosFicticiosDemoAsync(DataContext context, int empresaId, int usuarioId)
        {
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            var agora = DateTime.UtcNow;

            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await context.Database.BeginTransactionAsync();

                // 1. Categorias de Peças
                var nomesCategorias = new[] { "Filtros", "Freios", "Lubrificantes", "Suspensão", "Motor", "Elétrica", "Pneus" };
                var categorias = nomesCategorias.Select(n => new CategoriaPeca
                {
                    EmpresaId = empresaId,
                    Nome = n,
                    Ativo = true,
                    DataCriacao = agora
                }).ToList();
                await context.CategoriaPeca.AddRangeAsync(categorias);
                await context.SaveChangesAsync();

                // 2. Peças no Estoque (inclui 2 itens abaixo do mínimo para alertas no Dashboard)
                var oleo = new Pecas { EmpresaId = empresaId, CodigoSKU = "OLE-5W30", Nome = "Óleo Sintético 5W30 Mobil 1", Categoria = "Lubrificantes", UnidadeMedida = "L", QuantidadeAtual = 24, QuantidadeMinima = 10, PrecoCusto = 38.00m, PrecoVenda = 72.00m, Ativo = true, DataCriacao = agora };
                var filtroOleo = new Pecas { EmpresaId = empresaId, CodigoSKU = "FLT-PH6017", Nome = "Filtro de Óleo PH6017", Categoria = "Filtros", UnidadeMedida = "UN", QuantidadeAtual = 2, QuantidadeMinima = 5, PrecoCusto = 18.50m, PrecoVenda = 45.00m, Ativo = true, DataCriacao = agora };
                var pastilha = new Pecas { EmpresaId = empresaId, CodigoSKU = "PAS-COBREQ", Nome = "Jogo de Pastilhas de Freio Diant.", Categoria = "Freios", UnidadeMedida = "JG", QuantidadeAtual = 1, QuantidadeMinima = 4, PrecoCusto = 85.00m, PrecoVenda = 189.90m, Ativo = true, DataCriacao = agora };
                var filtroAr = new Pecas { EmpresaId = empresaId, CodigoSKU = "FLT-AR09", Nome = "Filtro de Ar do Motor", Categoria = "Filtros", UnidadeMedida = "UN", QuantidadeAtual = 12, QuantidadeMinima = 4, PrecoCusto = 24.00m, PrecoVenda = 58.00m, Ativo = true, DataCriacao = agora };
                var velas = new Pecas { EmpresaId = empresaId, CodigoSKU = "VEL-NGK4", Nome = "Jogo de Velas de Ignição NGK", Categoria = "Motor", UnidadeMedida = "JG", QuantidadeAtual = 8, QuantidadeMinima = 3, PrecoCusto = 68.00m, PrecoVenda = 145.00m, Ativo = true, DataCriacao = agora };
                var amortecedor = new Pecas { EmpresaId = empresaId, CodigoSKU = "AMO-COFAP", Nome = "Par de Amortecedores Dianteiros Cofap", Categoria = "Suspensão", UnidadeMedida = "PAR", QuantidadeAtual = 6, QuantidadeMinima = 2, PrecoCusto = 340.00m, PrecoVenda = 620.00m, Ativo = true, DataCriacao = agora };
                var bateria = new Pecas { EmpresaId = empresaId, CodigoSKU = "BAT-MOURA60", Nome = "Bateria Automotiva Moura 60Ah", Categoria = "Elétrica", UnidadeMedida = "UN", QuantidadeAtual = 5, QuantidadeMinima = 2, PrecoCusto = 310.00m, PrecoVenda = 540.00m, Ativo = true, DataCriacao = agora };
                var discoFreio = new Pecas { EmpresaId = empresaId, CodigoSKU = "DIS-FREMAX", Nome = "Par de Discos de Freio Ventilados", Categoria = "Freios", UnidadeMedida = "PAR", QuantidadeAtual = 7, QuantidadeMinima = 2, PrecoCusto = 195.00m, PrecoVenda = 380.00m, Ativo = true, DataCriacao = agora };

                var pecas = new[] { oleo, filtroOleo, pastilha, filtroAr, velas, amortecedor, bateria, discoFreio };
                await context.Peca.AddRangeAsync(pecas);
                await context.SaveChangesAsync();

                var movsIniciais = pecas.Select(p => new MovimentacoesEstoque
                {
                    EmpresaId = empresaId,
                    ID_Peca = p.ID_Peca,
                    Tipo = TipoMovimentacao.Entrada,
                    Quantidade = p.QuantidadeAtual,
                    SaldoAnterior = 0,
                    SaldoPosterior = p.QuantidadeAtual,
                    Observacao = "Carga inicial de demonstração",
                    ID_Usuario = usuarioId,
                    DataMovimentacao = agora.AddDays(-12)
                }).ToList();
                await context.MovimentacaoEstoque.AddRangeAsync(movsIniciais);
                await context.SaveChangesAsync();

                // 3. Clientes Fictícios
                var c1 = new Clientes { ID_Cliente = 0, EmpresaId = empresaId, Nome = "Carlos Eduardo Mendes", Contato = "(11) 98421-3310", DT_Cadastro = agora.AddDays(-40) };
                var c2 = new Clientes { ID_Cliente = 0, EmpresaId = empresaId, Nome = "Mariana Silva Costa", Contato = "(11) 99104-7822", DT_Cadastro = agora.AddDays(-32) };
                var c3 = new Clientes { ID_Cliente = 0, EmpresaId = empresaId, Nome = "Roberto Almeida Júnior", Contato = "(11) 97655-1209", DT_Cadastro = agora.AddDays(-25) };
                var c4 = new Clientes { ID_Cliente = 0, EmpresaId = empresaId, Nome = "Fernanda Oliveira Souza", Contato = "(11) 98230-4590", DT_Cadastro = agora.AddDays(-18) };
                var c5 = new Clientes { ID_Cliente = 0, EmpresaId = empresaId, Nome = "Lucas Ferreira Lima", Contato = "(11) 99812-6641", DT_Cadastro = agora.AddDays(-11) };
                var c6 = new Clientes { ID_Cliente = 0, EmpresaId = empresaId, Nome = "Patrícia Rocha Nogueira", Contato = "(11) 97310-8854", DT_Cadastro = agora.AddDays(-4) };

                await context.Cliente.AddRangeAsync(c1, c2, c3, c4, c5, c6);
                await context.SaveChangesAsync();

                // 4. Veículos Fictícios
                var v1 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c1, Marca = "Honda", Modelo = "Civic EXL", Ano = "2021", Placa = "ABC1D23", Quilometragem = 54200 };
                var v2 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c2, Marca = "Toyota", Modelo = "Corolla Altis", Ano = "2022", Placa = "DEF4G56", Quilometragem = 38900 };
                var v3 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c3, Marca = "Volkswagen", Modelo = "Polo TSI", Ano = "2020", Placa = "GHI7J89", Quilometragem = 67450 };
                var v4 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c4, Marca = "Jeep", Modelo = "Compass Longitude", Ano = "2023", Placa = "JKL2M34", Quilometragem = 29100 };
                var v5 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c5, Marca = "Chevrolet", Modelo = "Onix Plus", Ano = "2021", Placa = "MNO5P67", Quilometragem = 48300 };
                var v6 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c6, Marca = "Hyundai", Modelo = "HB20S Platinum", Ano = "2022", Placa = "PQR8S90", Quilometragem = 41600 };
                var v7 = new Veiculos { EmpresaId = empresaId, ID_Cliente = c1, Marca = "Fiat", Modelo = "Strada Volcano", Ano = "2023", Placa = "STU3V45", Quilometragem = 22800 };

                await context.Veiculo.AddRangeAsync(v1, v2, v3, v4, v5, v6, v7);
                await context.SaveChangesAsync();

                // 5. Ordens de Serviço (distribuídas no mês atual)
                var dtOs1 = hoje.AddDays(-Math.Min(8, hoje.Day - 1));
                var dtOs2 = hoje.AddDays(-Math.Min(5, hoje.Day - 1));
                var dtOs3 = hoje.AddDays(-Math.Min(3, hoje.Day - 1));
                var dtOs4 = hoje.AddDays(-Math.Min(1, hoje.Day - 1));

                var os1 = new Servicos
                {
                    EmpresaId = empresaId, ID_Cliente = c1, ID_Veiculo = v1, Status = StatusServico.Concluido,
                    Dt_Entrada = dtOs1, Dt_Saida = dtOs1, Cod_Pedido = 1041, Quilometragem = 54200,
                    DefeitoReclamado = "Revisão preventiva dos 50.000 km e troca de óleo.",
                    Diagnostico = "Óleo vencido e filtros saturados. Realizada revisão completa com troca de fluidos e filtros.",
                    Desconto = 20.00m
                };
                var os2 = new Servicos
                {
                    EmpresaId = empresaId, ID_Cliente = c2, ID_Veiculo = v2, Status = StatusServico.Concluido,
                    Dt_Entrada = dtOs2, Dt_Saida = dtOs2, Cod_Pedido = 1042, Quilometragem = 38900,
                    DefeitoReclamado = "Ruído metálico ao frear em baixa velocidade.",
                    Diagnostico = "Pastilhas dianteiras no limite mínimo e discos com empenamento leve. Substituído conjunto completo.",
                    Desconto = 30.00m
                };
                var os3 = new Servicos
                {
                    EmpresaId = empresaId, ID_Cliente = c5, ID_Veiculo = v5, Status = StatusServico.Concluido,
                    Dt_Entrada = dtOs3, Dt_Saida = dtOs3, Cod_Pedido = 1043, Quilometragem = 48300,
                    DefeitoReclamado = "Dificuldade na partida pela manhã.",
                    Diagnostico = "Bateria original com baixa retenção de carga (10.8V). Alternador ok (14.2V). Instalada bateria nova.",
                    Desconto = 0m
                };
                var os4 = new Servicos
                {
                    EmpresaId = empresaId, ID_Cliente = c4, ID_Veiculo = v4, Status = StatusServico.EmAndamento,
                    Dt_Entrada = dtOs4, Dt_Saida = null, Cod_Pedido = 1044, Quilometragem = 29100,
                    DefeitoReclamado = "Batida seca na suspensão dianteira ao passar em lombadas.",
                    Diagnostico = "Amortecedores dianteiros com vazamento de óleo. Troca do par e alinhamento em execução.",
                    Desconto = 0m
                };
                var os5 = new Servicos
                {
                    EmpresaId = empresaId, ID_Cliente = c3, ID_Veiculo = v3, Status = StatusServico.EmAndamento,
                    Dt_Entrada = hoje, Dt_Saida = null, Cod_Pedido = 1045, Quilometragem = 67450,
                    DefeitoReclamado = "Falha leve na aceleração e consumo elevado.",
                    Diagnostico = "Velas desgastadas e bicos injetores com carbonização. Limpeza em ultrassom e troca das velas.",
                    Desconto = 0m
                };
                var os6 = new Servicos
                {
                    EmpresaId = empresaId, ID_Cliente = c6, ID_Veiculo = v6, Status = StatusServico.NaFila,
                    Dt_Entrada = hoje, Dt_Saida = null, Cod_Pedido = 1046, Quilometragem = 41600,
                    DefeitoReclamado = "Revisão pré-viagem (freios, fluidos e suspensão).",
                    Diagnostico = "Aguardando entrada no elevador.",
                    Desconto = 0m
                };

                await context.Servico.AddRangeAsync(os1, os2, os3, os4, os5, os6);
                await context.SaveChangesAsync();

                // 6. Itens das O.S.
                var itensOs = new List<ItensServico>
                {
                    // OS 1 (Total: 288 + 45 + 58 + 220 = 611 - 20 desc = 591)
                    new() { ID_Servico = os1, Tipo = "Peça", Descricao = $"{oleo.CodigoSKU} - {oleo.Nome}", Quantidade = 4, Valor_Unitario = 72.00m, Valor_Total = 288.00m, DT_Item = dtOs1, ID_Peca = oleo.ID_Peca },
                    new() { ID_Servico = os1, Tipo = "Peça", Descricao = $"{filtroOleo.CodigoSKU} - {filtroOleo.Nome}", Quantidade = 1, Valor_Unitario = 45.00m, Valor_Total = 45.00m, DT_Item = dtOs1, ID_Peca = filtroOleo.ID_Peca },
                    new() { ID_Servico = os1, Tipo = "Peça", Descricao = $"{filtroAr.CodigoSKU} - {filtroAr.Nome}", Quantidade = 1, Valor_Unitario = 58.00m, Valor_Total = 58.00m, DT_Item = dtOs1, ID_Peca = filtroAr.ID_Peca },
                    new() { ID_Servico = os1, Tipo = "Mão de Obra", Descricao = "Revisão Preventiva Completa 50.000 km", Quantidade = 1, Valor_Unitario = 220.00m, Valor_Total = 220.00m, DT_Item = dtOs1 },

                    // OS 2 (Total: 189.90 + 380 + 240 = 809.90 - 30 desc = 779.90)
                    new() { ID_Servico = os2, Tipo = "Peça", Descricao = $"{pastilha.CodigoSKU} - {pastilha.Nome}", Quantidade = 1, Valor_Unitario = 189.90m, Valor_Total = 189.90m, DT_Item = dtOs2, ID_Peca = pastilha.ID_Peca },
                    new() { ID_Servico = os2, Tipo = "Peça", Descricao = $"{discoFreio.CodigoSKU} - {discoFreio.Nome}", Quantidade = 1, Valor_Unitario = 380.00m, Valor_Total = 380.00m, DT_Item = dtOs2, ID_Peca = discoFreio.ID_Peca },
                    new() { ID_Servico = os2, Tipo = "Mão de Obra", Descricao = "Substituição de Freios Dianteiros + Sangria", Quantidade = 1, Valor_Unitario = 240.00m, Valor_Total = 240.00m, DT_Item = dtOs2 },

                    // OS 3 (Total: 540 + 120 = 660)
                    new() { ID_Servico = os3, Tipo = "Peça", Descricao = $"{bateria.CodigoSKU} - {bateria.Nome}", Quantidade = 1, Valor_Unitario = 540.00m, Valor_Total = 540.00m, DT_Item = dtOs3, ID_Peca = bateria.ID_Peca },
                    new() { ID_Servico = os3, Tipo = "Mão de Obra", Descricao = "Diagnóstico Elétrico e Instalação de Bateria", Quantidade = 1, Valor_Unitario = 120.00m, Valor_Total = 120.00m, DT_Item = dtOs3 },

                    // OS 4 (Em andamento: 620 + 350 = 970)
                    new() { ID_Servico = os4, Tipo = "Peça", Descricao = $"{amortecedor.CodigoSKU} - {amortecedor.Nome}", Quantidade = 1, Valor_Unitario = 620.00m, Valor_Total = 620.00m, DT_Item = dtOs4, ID_Peca = amortecedor.ID_Peca },
                    new() { ID_Servico = os4, Tipo = "Mão de Obra", Descricao = "Troca de Amortecedores + Alinhamento 3D", Quantidade = 1, Valor_Unitario = 350.00m, Valor_Total = 350.00m, DT_Item = dtOs4 },

                    // OS 5 (Em andamento: 145 + 260 = 405)
                    new() { ID_Servico = os5, Tipo = "Peça", Descricao = $"{velas.CodigoSKU} - {velas.Nome}", Quantidade = 1, Valor_Unitario = 145.00m, Valor_Total = 145.00m, DT_Item = hoje, ID_Peca = velas.ID_Peca },
                    new() { ID_Servico = os5, Tipo = "Mão de Obra", Descricao = "Limpeza de Bicos Injetores + Scanner OBD-II", Quantidade = 1, Valor_Unitario = 260.00m, Valor_Total = 260.00m, DT_Item = hoje },

                    // OS 6 (Na fila: 180)
                    new() { ID_Servico = os6, Tipo = "Mão de Obra", Descricao = "Inspeção Pré-Viagem Completa", Quantidade = 1, Valor_Unitario = 180.00m, Valor_Total = 180.00m, DT_Item = hoje }
                };
                await context.ItemServico.AddRangeAsync(itensOs);
                await context.SaveChangesAsync();

                // 7. Lançamentos Financeiros (Receitas de O.S., Venda Balcão, Compras de Estoque e Despesas Operacionais)
                var lancamentos = new List<LancamentosFinanceiros>
                {
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Receita, Descricao = $"Ordem de Serviço #{os1.ID_Servico:D5}",
                        Valor = 591.00m, DataVencimento = dtOs1, DataPagamento = dtOs1, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.Pix, Categoria = "Serviços / Mão de Obra e Peças",
                        ID_Servico = os1.ID_Servico, ID_Cliente = c1.ID_Cliente, Observacoes = "Gerado automaticamente pela conclusão da O.S.", DataCadastro = agora.AddDays(-8)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Receita, Descricao = $"Ordem de Serviço #{os2.ID_Servico:D5}",
                        Valor = 779.90m, DataVencimento = dtOs2, DataPagamento = dtOs2, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.CartaoCredito, Categoria = "Serviços / Mão de Obra e Peças",
                        ID_Servico = os2.ID_Servico, ID_Cliente = c2.ID_Cliente, Observacoes = "Gerado automaticamente pela conclusão da O.S.", DataCadastro = agora.AddDays(-5)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Receita, Descricao = $"Ordem de Serviço #{os3.ID_Servico:D5}",
                        Valor = 660.00m, DataVencimento = dtOs3, DataPagamento = dtOs3, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.CartaoDebito, Categoria = "Serviços / Mão de Obra e Peças",
                        ID_Servico = os3.ID_Servico, ID_Cliente = c5.ID_Cliente, Observacoes = "Gerado automaticamente pela conclusão da O.S.", DataCadastro = agora.AddDays(-3)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Receita, Descricao = "Venda Balcão: Óleo Sintético 5W30 Mobil 1 (2 L)",
                        Valor = 144.00m, DataVencimento = dtOs4, DataPagamento = dtOs4, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.Pix, Categoria = "Venda de Peças (Balcão)",
                        ID_MovimentacaoEstoque = movsIniciais[0].ID_Movimentacao, Observacoes = "SKU: OLE-5W30 · Venda direta no balcão", DataCadastro = agora.AddDays(-1)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Receita, Descricao = "Manutenção Preventiva Frota — Parcela 2/2",
                        Valor = 980.00m, DataVencimento = hoje.AddDays(5), DataPagamento = null, Status = StatusLancamento.Pendente,
                        FormaPagamento = FormaPagamento.Boleto, Categoria = "Serviços / Mão de Obra e Peças",
                        ID_Cliente = c1.ID_Cliente, Observacoes = "Faturamento mensal de frota", DataCadastro = agora
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Despesa, Descricao = "Compra de Estoque: Reposição de Óleos e Filtros",
                        Valor = 620.00m, DataVencimento = dtOs1, DataPagamento = dtOs1, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.Transferencia, Categoria = "Compra de Peças / Estoque",
                        ID_MovimentacaoEstoque = movsIniciais[1].ID_Movimentacao, Observacoes = "NF 88421 — Distribuidora AutoPeças Brasil", DataCadastro = agora.AddDays(-8)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Despesa, Descricao = "Compra de Estoque: Conjunto de Freios e Baterias",
                        Valor = 485.00m, DataVencimento = dtOs3, DataPagamento = dtOs3, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.Pix, Categoria = "Compra de Peças / Estoque",
                        ID_MovimentacaoEstoque = movsIniciais[2].ID_Movimentacao, Observacoes = "NF 89104 — Fornecedor Sul Peças", DataCadastro = agora.AddDays(-3)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Despesa, Descricao = "Aluguel do Galpão da Oficina",
                        Valor = 1200.00m, DataVencimento = dtOs1, DataPagamento = dtOs1, Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.Boleto, Categoria = "Aluguel e Infraestrutura",
                        Observacoes = "Competência mensal", DataCadastro = agora.AddDays(-8)
                    },
                    new()
                    {
                        EmpresaId = empresaId, Tipo = TipoLancamento.Despesa, Descricao = "Energia Elétrica e Compressor",
                        Valor = 340.00m, DataVencimento = hoje.AddDays(3), DataPagamento = null, Status = StatusLancamento.Pendente,
                        FormaPagamento = FormaPagamento.Boleto, Categoria = "Utilidades (Água / Luz / Internet)",
                        Observacoes = "Vencimento previsto", DataCadastro = agora
                    }
                };
                await context.LancamentoFinanceiro.AddRangeAsync(lancamentos);
                await context.SaveChangesAsync();

                await tx.CommitAsync();
            });
        }
    }
}
