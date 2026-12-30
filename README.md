# TorqueOS — Gestão Automotiva Inteligente

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=flat-square)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Supabase-336791?style=flat-square&logo=postgresql&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-10-512BD4?style=flat-square)
![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-Azure%20Ascent-06B6D4?style=flat-square&logo=tailwindcss&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Multi--stage-2496ED?style=flat-square&logo=docker&logoColor=white)

Sistema web **SaaS multi-tenant** para gestão completa de oficinas mecânicas e centros automotivos — unindo **Ordens de Serviço**, **Controle de Estoque**, **Financeiro com DRE**, **Prontuário de Veículos**, **Clientes** e **Gestão de Equipe/Permissões** em uma interface responsiva com modo claro e escuro.

> **Demonstração ao vivo:** [**torqueos-web.onrender.com**](https://torqueos-web.onrender.com/)  
> Na tela de login, clique em **"Acessar Conta Demo (Portfólio)"** para entrar com um clique em um ambiente isolado já populado com dados fictícios realistas (oficina, clientes, veículos, O.S., estoque com alertas e lançamentos financeiros/DRE). *(No plano gratuito do Render, o primeiro acesso após inatividade pode levar alguns segundos para acordar o servidor.)*

---

## Principais Funcionalidades

### Operação e Pátio
- **Dashboard Analítico:** acompanhamento em tempo real do fluxo do pátio (em manutenção, na fila, concluídas no mês), ticket médio, faturamento mensal, composição de receita (serviços vs. peças), alertas de estoque baixo, contas a pagar e busca global (`Ctrl + K`).
- **Ordens de Serviço (O.S.):** fluxo completo (`Orçamento` → `Na Fila` → `Em Manutenção` → `Finalizado` / `Cancelado`), cadastro rápido de cliente e veículo sem sair da tela, seleção de peças do estoque via autocomplete imediato ou modal de catálogo filtrável por categoria, desconto especial, impressão/PDF profissional e compartilhamento via WhatsApp.
- **Clientes e Frota:** cadastro de proprietários e veículos com busca instantânea, **Prontuário do Veículo** com histórico de serviços/quilometragem e exportação/anonimização de dados em conformidade com a **LGPD**.

### Estoque Integrado ao Financeiro
- **Catálogo e Categorias Dinâmicas:** controle por SKU, categorias customizáveis por oficina, estoque mínimo com alertas automáticos, margem de lucro calculada em tempo real e extrato completo de movimentações.
- **Integração Automática Estoque ↔ O.S. ↔ Financeiro:**
  - Peças incluídas na O.S. realizam **baixa automática** no estoque (e estorno ao editar/excluir).
  - **Entrada / Compra no Estoque** gera automaticamente **Despesa** no Financeiro (`Compra de Peças / Estoque`), refletindo direto na linha de *Custos de Peças e Insumos* do DRE.
  - **Venda Direta / Balcão** dá baixa no estoque e lança **Receita** (`Venda de Peças (Balcão)`) no Financeiro.
  - **O.S. Finalizada** lança e sincroniza automaticamente a **Receita** no Financeiro.

### Financeiro & DRE
- **Contas a Pagar e a Receber:** filtros por mês/ano, tipo e status (`Liquidado`, `Pendente`, `Atrasado`, `Cancelado`), baixa rápida, rastreabilidade direta para a O.S. ou movimentação de estoque de origem.
- **DRE Gerencial Mensal:** cálculo automático de *Receita Bruta*, *Custos de Peças e Insumos*, *Margem de Contribuição*, *Despesas Operacionais* e *Resultado Líquido*, com composição percentual por categoria.

### Segurança, Multi-Tenancy & UX
- **Isolamento Multi-Tenant:** todas as entidades operacionais implementam `ITenantEntity` com `Global Query Filters` no EF Core e validação automática de `EmpresaId` no `SaveChanges`.
- **Autenticação e Autorização:** cookies `HttpOnly` + `SameSite=Lax`, validação de `SecurityStamp`, hashing **PBKDF2-HMAC-SHA256**, políticas granulares por módulo (`Modulo:Dashboard`, `Modulo:Estoque`, etc.), CSRF/Antiforgery global e cabeçalhos de segurança (`CSP`, `X-Frame-Options`, `X-Content-Type-Options`).
- **Experiência de Uso:** menu lateral expansível no hover, temas claro (*Azure Ascent*) e escuro (*Abyssal Navy*), loading automático em botões de ação, skeleton loaders em tabelas/modais assíncronos e design responsivo mobile-first.

---

## Arquitetura do Projeto

O projeto segue separação de responsabilidades em camadas:

```mermaid
flowchart TB
    Web["TorqueOS (Web / ASP.NET Core MVC)<br/>Controllers, Views Razor, ViewModels, Auth & Middlewares"]
    Services["TorqueOS_Services<br/>Regras de Negócio, Integrações e Mapeamentos"]
    Infra["TorqueOS_Infra<br/>DataContext (EF Core + Npgsql), Repositories, Migrations & DbInitializer"]
    Domain["TorqueOS_Domain<br/>Entidades, DTOs, Interfaces e Helpers"]
    Tests["TorqueOS_Tests<br/>Testes Unitários (xUnit + Moq)"]

    Web --> Services
    Web --> Infra
    Services --> Domain
    Infra --> Domain
    Tests --> Web
    Tests --> Services
    Tests --> Domain
```

### Estrutura de Pastas

```text
TorqueOS_Web/
├── TorqueOS/                 # Camada Web (ASP.NET Core MVC, Views, CSS/JS, Program.cs)
├── TorqueOS_Services/        # Camada de Serviços e regras de negócio
├── TorqueOS_Domain/          # Entidades, DTOs, Interfaces e Helpers
├── TorqueOS_Infra/           # EF Core DataContext, Repositories, Migrations e Seed (incl. Demo)
├── TorqueOS_Tests/           # Suíte de testes unitários
├── .github/workflows/        # GitHub Actions (health-check periódico /health/db)
├── Dockerfile                # Build multi-stage .NET 10 otimizado para produção (Render/Linux)
└── TorqueOS.slnx             # Solution file
```

---

## Stack Tecnológica

- **Backend:** C# / .NET 10, ASP.NET Core MVC, Entity Framework Core 10, AutoMapper
- **Banco de Dados:** PostgreSQL (Npgsql com `EnableRetryOnFailure` e transações atômicas via `CreateExecutionStrategy`)
- **Frontend:** Razor Views, Tailwind CSS, Material Symbols, JavaScript modular (`site.js`)
- **Infraestrutura & DevOps:** Docker (multi-stage, usuário não-root), Render, Supabase Postgres, GitHub Actions (`/health/db`)
- **Testes:** xUnit, Moq

---

## Como Executar Localmente

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Banco de dados **PostgreSQL** (local ou Supabase)

### Passo a passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/DanielKatsuo/TorqueOS_Web.git
   cd TorqueOS_Web
   ```

2. **Configure a string de conexão** em `TorqueOS/appsettings.Development.json` (ou via User Secrets):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=torqueos;Username=postgres;Password=sua_senha;"
     }
   }
   ```

3. **Execute a aplicação:**
   ```bash
   dotnet run --project TorqueOS/TorqueOS.csproj
   ```
   > Na inicialização, a aplicação executa automaticamente `Database.MigrateAsync()` e provisiona o ambiente **Demo** com dados fictícios.

4. **Execute os testes unitários:**
   ```bash
   dotnet test TorqueOS.slnx
   ```

---

## Deploy com Docker / Render

O repositório inclui um [Dockerfile](Dockerfile) multi-stage pronto para produção (com cultura `pt-BR` e suporte à variável dinâmica `PORT` do Render).

### Variáveis de Ambiente em Produção

| Variável | Descrição | Obrigatória |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | Connection string do PostgreSQL / Supabase | Sim |
| `AllowedHosts` | Domínio permitido (ex.: `*.onrender.com`) | Sim |
| `App__BaseUrl` | URL pública da aplicação (ex.: `https://seu-app.onrender.com`) | Sim |
| `HEALTH_CHECK_TOKEN` | Token para proteger o endpoint `GET /health/db` via header `X-Health-Token` | Opcional |
| `SEED_ADMIN_EMAIL` / `SEED_ADMIN_PASSWORD` | Credenciais para provisionar um usuário administrador inicial | Opcional |

### Endpoints de Monitoramento
- `GET /health` — verificação rápida de disponibilidade da aplicação (Health Check do Render).
- `GET /health/db` — verificação de conectividade real com o PostgreSQL (`SELECT 1`), integrada ao workflow [.github/workflows/health-check.yml](.github/workflows/health-check.yml).

---

## Licença

Projeto desenvolvido por **Daniel Katsuo** para fins de portfólio e demonstração técnica.
