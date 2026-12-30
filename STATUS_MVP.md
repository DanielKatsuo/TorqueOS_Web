# TorqueOS — Diagnóstico Geral e Checklist para MVP

> **Data do levantamento:** 08/12/2026  
> **Stack atual:** ASP.NET Core MVC (.NET 10), Entity Framework Core + Npgsql (PostgreSQL / Supabase), AutoMapper, Tailwind CSS, Docker (pronto para Render).  
> **Arquitetura:** Single-tenant (1 banco por oficina), 4 projetos (`TorqueOS`, `TorqueOS_Services`, `TorqueOS_Domain`, `TorqueOS_Infra`), design system *Torque Precision Workshop*.

---

## 1. O que já funciona (ponta a ponta)

### Autenticação, Segurança e LGPD
- **Login e Logout com cookie seguro**: `HttpOnly`, `SameSite=Lax`, `Secure` em produção, opção *Lembrar-me* (7 dias vs 8h) e validação contínua de `SecurityStamp`, `Ativo` e `Perfil` a cada requisição (`TorqueOS/Program.cs`).
- **Hashing de senhas**: PBKDF2-HMAC-SHA256 com 600.000 iterações, salt 16 bytes e comparação em tempo constante (`TorqueOS_Services/Services/PasswordHasherService.cs`).
- **Proteção contra força bruta (Lockout)**: 5 tentativas inválidas bloqueiam a conta por 15 minutos.
- **Alteração de senha**: funcional de ponta a ponta, reemitindo o cookie atual e revogando todas as demais sessões ativas.
- **Proteções web**: `AutoValidateAntiforgeryTokenAttribute` global (com interceptação automática em `$.ajaxSetup` e `fetch`), `X-Frame-Options: DENY`, `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Permissions-Policy`, `CSP` e `HSTS`.
- **Auditoria e LGPD**:
  - Registro de eventos de acesso (login, falha, lockout, alteração/redefinição de senha, logout) na tabela `Acesso` com expurgo automático após 14 dias.
  - Página de Privacidade pública e autenticada (`/Home/Privacy`).
  - Exportação de dados do cliente em JSON e anonimização irreversível (restritos a `Admin`).

### Dashboard e Navegação Global
- **Dashboard operacional**: KPIs reais do banco (clientes, veículos, O.S. na fila/em andamento/concluídas no mês, faturamento liquidado vs previsto, contas a pagar, ticket médio, alertas de estoque baixo e contas a vencer, O.S. ativas no pátio e últimos cadastros).
- **Busca Global (`Ctrl+K`)**: busca unificada com debounce em clientes (nome/telefone), veículos (placa/marca/modelo, com atalhos para Prontuário e `+ O.S.`) e O.S. (número/código/placa/cliente/defeito).
- **UX / Acessibilidade**: Dark/Light mode persistido em `localStorage`, layout responsivo para mobile, modais acessíveis com *focus trap* e `Esc`, e toasts XSS-safe.

### Clientes
- **CRUD completo** (Nome e Telefone) com busca debounced e paginação.
- **Proteção de integridade**: bloqueio de exclusão quando há veículos ou O.S. vinculados, orientando anonimização LGPD.
- **Visão 360°**: exibe dados cadastrais, veículos vinculados (com atalhos para Prontuário, Editar e Abrir O.S.) e histórico de O.S.
- **Integrações**: autocomplete para outros módulos e atalho de WhatsApp no mobile.

### Veículos
- **CRUD completo** com busca (placa/marca/modelo/cliente), paginação e suporte a pré-seleção de cliente via query string.
- **Cadastro rápido de cliente inline**: modal para criar cliente sem sair da tela de veículo.
- **Prontuário do Veículo**: exibe dados do veículo, quilometragem atual, proprietário, total de O.S., investimento acumulado e linha do tempo de manutenções com atalho para PDF.

### Ordens de Serviço (O.S.) e Orçamentos
- **Abertura completa de O.S.**: seleção bidirecional Cliente ↔ Veículo, modais rápidos de Novo Cliente e Novo Veículo, relato do cliente (`DefeitoReclamado`), diagnóstico técnico (`Diagnostico`), `Quilometragem`, `Desconto`, itens de Mão de Obra e Peças (com autocomplete de estoque, preço de venda e alerta de saldo insuficiente).
- **Fluxo de status**: suporte ao status **Orçamento** e troca rápida inline na listagem, com sincronização automática com o Financeiro ao concluir/reabrir.
- **Comunicação e Impressão**:
  - Atalho de WhatsApp com mensagens pré-formatadas por status (Orçamento, Concluído, Em andamento).
  - Tela de Impressão / PDF A4 com placa padrão Mercosul, subtotais de peças e serviços, desconto, termos de garantia e campos de assinatura.

### Estoque / Peças
- **Catálogo e Dashboard**: KPIs (total de peças, abaixo do mínimo, valor em custo e potencial de venda), busca por Nome/SKU, filtro por categoria e filtro de estoque baixo.
- **CRUD e Movimentações**: cadastro com cálculo de margem de lucro em tempo real, edição em modal, desativação lógica, movimentações (Entrada com atualização opcional de preço de custo, Saída avulsa e Ajuste de inventário) e histórico detalhado vinculado à O.S. e ao usuário.
- **Autocomplete**: integrado às telas de O.S.

### Financeiro (restrito a `Admin`)
- **Visão mensal**: seletor de mês/ano com KPIs de Saldo em Caixa (liquidado), A Receber, A Pagar e Títulos Atrasados.
- **DRE mensal**: Receita Bruta, Custo de Peças/Insumos, Margem de Contribuição, Despesas Operacionais, Resultado Líquido e composição percentual por categoria.
- **Operações**: novo lançamento (Receita/Despesa com autocomplete de cliente), dar baixa (liquidação com data e forma de pagamento) e exclusão.

### Infraestrutura e Deploy
- `Dockerfile` multi-stage (.NET 10), compatibilidade com porta dinâmica (`PORT` do Render), `ForwardedHeaders`, endpoint `/health` e seed seguro de usuário Admin via variáveis de ambiente (`SEED_ADMIN_EMAIL` / `SEED_ADMIN_PASSWORD`).

---

## 2. O que NÃO funciona ou possui bugs críticos hoje

### A. Bloqueadores técnicos / Bugs críticos
1. **Migrations defasadas em relação ao modelo (6 colunas ausentes)**:
   - A única migration existente (`TorqueOS_Infra/Migrations/20260824190146_MigracaoSupabasePostgres.cs`) não contém:
     - `Usuario.SecurityStamp`
     - `Veiculo.Quilometragem`
     - `Servico.Quilometragem`
     - `Servico.DefeitoReclamado`
     - `Servico.Diagnostico`
     - `Servico.Desconto`
   - **Impacto**: `Program.cs` consulta `Usuario.SecurityStamp` em todas as requisições autenticadas; um banco criado via migration quebra imediatamente com erro Postgres `42703`.
2. **Conflito de Transação com `EnableRetryOnFailure`**:
   - `TorqueOS_Infra/Extensions/DependencyInjection.cs` habilita `EnableRetryOnFailure(...)`, mas `TorqueOS/Controllers/ServicosController.cs` chama `BeginTransactionAsync()` diretamente (`Cadastrar`, `ExcluirServico`, `SalvarAlteracaoServico`) sem envolver em `_context.Database.CreateExecutionStrategy().ExecuteAsync(...)`.
   - **Impacto**: lança `InvalidOperationException` no EF Core + Npgsql em runtime.
3. **Autocomplete de peças quebrado na edição de O.S.**:
   - Em `TorqueOS/Views/Servicos/Editar.cshtml`, a função `escapeHtmlEdit(...)` é chamada no autocomplete mas foi declarada dentro do escopo de `renderItens()`, gerando `ReferenceError: escapeHtmlEdit is not defined`.
4. **Editar lançamento financeiro apaga o cliente vinculado**:
   - `TorqueOS/Views/Financeiro/Partials/_ModalEditarLancamento.cshtml` não envia `ID_Cliente`, e `FinanceiroService.AtualizarLancamento` sobrescreve `lancamento.ID_Cliente = null`.
5. **Recuperação de senha (`EsqueciSenha`) inoperante**:
   - `SegurancaService.SolicitarRecuperacaoSenhaAsync` gera o token e grava o hash no banco, mas **não possui `IEmailSender`/SMTP** — o token bruto é descartado sem ser entregue ao usuário.
6. **Seed de peças fictícias em produção**:
   - `TorqueOS_Infra/Data/DbInitializer.cs` insere 5 peças fictícias hardcoded sempre que a tabela `Peca` está vazia, sem restringir ao ambiente `Development`.
7. **Vulnerabilidades conhecidas no NuGet (`NU1903`)**:
   - `AutoMapper 16.1.1` apresenta 2 vulnerabilidades de severidade alta (`GHSA-6vhm-j9h7-f9gh` e `GHSA-gpwp-5797-mjff`).

### B. Falhas de regra de negócio e integridade
- **Orçamento já debita estoque**: criar uma O.S. com status `Orçamento` ou `Cancelado` reduz o saldo das peças imediatamente.
- **Cancelamento de O.S. não estorna estoque**: `ServicosController.AtualizarStatus` atualiza o financeiro, mas não devolve as peças ao estoque ao mudar para `Cancelado` (estorno só ocorre em `ExcluirServico` e `SalvarAlteracaoServico`).
- **Histórico de estoque poluído na edição de O.S.**: `SalvarAlteracaoServico` estorna todas as peças antigas e debita todas as novas a cada salvamento, mesmo para itens inalterados.
- **Movimentação de estoque sem transação/concorrência**: `PecasService.MovimentarEstoque` executa 2 `SaveChangesAsync` sem transação interna e sem *concurrency token*, sujeito a *lost update* e divergência entre saldo e histórico.
- **Financeiro soma lançamentos cancelados**: os KPIs e a DRE em `FinanceiroController.Index` não filtram `Status == StatusLancamento.Cancelado`; além disso, `FinanceiroService.AtualizarLancamento` reativa um lançamento cancelado ao editá-lo.
- **Duplicidade de cliente engolida**: `ClientesService.AdicionarClientes` relança `Exception` genérica, impedindo `ClientesController` de exibir a mensagem amigável de duplicidade.
- **Validações ausentes**: não há validação de placa duplicada em Veículos; `Cod_Pedido` na O.S. é aleatório de 4 dígitos sem checagem de colisão.
- **Bug latente em LGPD de usuários**: `UsuariosRepository.AnonimizarUsuarioAsync` (ainda não utilizado) atribui `SenhaHash = null`, violando a constraint `NOT NULL` do banco.
- **Exposição de detalhes internos de erro**: `VeiculosController` e `ServicosController` retornam `ex.Message` diretamente na resposta HTTP em alguns endpoints.

### C. Falhas de UI / UX e inconsistências
- **RBAC desalinhado na interface**: usuários com perfil `Operador` veem o link do **Financeiro** e botões de **Excluir / Editar / Movimentar** restritos a `Admin`, recebendo erro 403 ou erro de parse JSON ao clicar.
- **Botão travando em `Clientes/Editar.cshtml`**: existe um `onsubmit` legado que desabilita `#btnSubmit` antes da validação; se o formulário for inválido, o botão permanece travado em *"Processando..."*.
- **Barras da DRE quebradas em `pt-BR`**: `Views/Financeiro/Partials/_PartialDRE.cshtml` gera `style="width: 45,5%"` sem `CultureInfo.InvariantCulture`, invalidando o CSS.
- **Dropdowns customizados desincronizados**: ao abrir modais de edição no Estoque e Financeiro, o JS altera `.value` sem disparar `change`, mantendo o rótulo visual anterior.
- **Seletor "Linhas por página" desconectado**: presente nas tabelas de Clientes, Veículos e Serviços, mas sem listener JS e com `tamanhoPagina = 10` fixo nos controllers.
- **Ajuste de inventário não permite zerar saldo**: `_ModalMovimentacao.cshtml` impõe `min="0.01"`.
- **Quantidade fracionada bloqueada na UI de O.S. e truncada no PDF**: inputs usam `step="1"` / `parseInt` (impedindo frações como `1,5 L`), e `GerarPdf.cshtml` formata com `N0`.
- **KPIs do Estoque exigem `F5`**: após cadastrar, editar, movimentar ou excluir peça, apenas a tabela recarrega.
- **Página `Error404` não plugada no pipeline**: `Program.cs` não configura `UseStatusCodePagesWithReExecute("/Home/Error404")`.
- **Elementos estáticos/incompletos no Dashboard e O.S.**: curva SVG de faturamento no Dashboard é decorativa/estática; donut exibe fallback fake (`62%/38%`) quando sem receita; tela de edição de O.S. não permite alterar status; `Clientes/Visualizar` consulta lançamentos financeiros no backend mas não os renderiza; `ViewBag.Clientes` no Financeiro e `ViewBag.Clientes`/`ViewBag.Veiculos` em Serviços carregam listas inteiras sem uso.

---

## 3. O que falta para iniciar o MVP em ambientes controlados

### P0 — Obrigatório antes da primeira oficina piloto
- [ ] **Gerar e aplicar a Migration pendente** com as 6 colunas ausentes (`SecurityStamp`, `Quilometragem`, `DefeitoReclamado`, `Diagnostico`, `Desconto`) e testar o provisionamento de um banco limpo do zero.
- [ ] **Corrigir o conflito de transação + `EnableRetryOnFailure`** em `ServicosController.cs` usando `CreateExecutionStrategy().ExecuteAsync(...)`.
- [ ] **Corrigir bugs críticos de operação**:
  - [ ] Escopo de `escapeHtmlEdit` em `Views/Servicos/Editar.cshtml`.
  - [ ] Preservar `ID_Cliente` ao editar lançamento em `Financeiro`.
  - [ ] Remover `onsubmit` duplicado em `Views/Clientes/Editar.cshtml`.
  - [ ] Usar `CultureInfo.InvariantCulture` nas barras da DRE e disparar `change` nos dropdowns customizados de Estoque/Financeiro.
  - [ ] Permitir `min="0"` no ajuste de estoque e quantidades decimais na O.S. e PDF (`N2`).
- [ ] **Corrigir regras de estoque e financeiro**:
  - [ ] Não debitar estoque quando status da O.S. for `Orçamento` (debitar ao aprovar/iniciar) e estornar ao `Cancelar`.
  - [ ] Excluir lançamentos `Cancelados` dos KPIs e DRE do Financeiro.
  - [ ] Envolver movimentação de estoque em transação e validar concorrência.
- [ ] **Remover seed de peças fake em produção** (`DbInitializer.cs` restrito a `Development`).
- [ ] **Atualizar `AutoMapper`** para versão sem vulnerabilidades `NU1903`.
- [ ] **Configurações da Oficina (dados reais no PDF)**: substituir textos hardcoded em `Views/Servicos/GerarPdf.cshtml` por cadastro básico da oficina (Nome Fantasia, CNPJ, Endereço, Telefone, Logo e Termo de Garantia).
- [ ] **Gestão mínima de Usuários e Perfis**: tela de Admin para listar, criar, desativar usuários (`Admin`/`Operador`) e redefinir senha de operadores (já que `EsqueciSenha` não envia e-mail).
- [ ] **Alinhar RBAC na UI**: ocultar menu Financeiro e ações exclusivas de `Admin` para usuários `Operador`.

### P1 — Muito desejável logo no início do piloto
- [ ] **Envio real de e-mail (SMTP / Resend / Brevo)** implementando `IEmailSender` para ativar `EsqueciSenha` / `RedefinirSenha`.
- [ ] **Filtros práticos no dia a dia**: filtro por status e período na lista de O.S., busca/filtro no Financeiro e campo de quilometragem no cadastro/edição de Veículos.
- [ ] **Campos complementares em Clientes**: CPF/CNPJ, e-mail e observações (para orçamentos/recibos mais completos).
- [ ] **Testes automatizados mínimos**: atualmente há **0 testes**; criar cobertura básica para os fluxos críticos (O.S. ↔ Estoque ↔ Financeiro e Autenticação).
- [ ] **Build local do Tailwind CSS**: remover dependência do Tailwind Play CDN (`cdn.tailwindcss.com`) em produção para melhor performance e estabilidade em oficinas com internet instável.
- [ ] **Observabilidade e Backup**: padronizar tratamento de erros sem expor `ex.Message`, configurar logging estruturado e formalizar rotina de backup no Supabase.

### Fora do escopo do MVP controlado (V2)
- **Multi-tenancy real** (`TenantId` + isolamento por oficina) — no MVP controlado, operar com 1 instância/banco por oficina já atende com segurança.
- Emissão fiscal (NF-e / NFS-e).
- Parcelamento, despesas recorrentes e estorno direto de baixa no Financeiro.
- Geração automática de conta a pagar ao lançar entrada de compra no Estoque.
- Geração de PDF server-side para anexo direto no WhatsApp.
