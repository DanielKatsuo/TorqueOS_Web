using System;
using System.Collections.Generic;
using System.Linq;

namespace TorqueOS_Domain.Entities
{
    public enum ModuloSistema
    {
        Dashboard = 1,
        Clientes = 2,
        Veiculos = 3,
        OrdensServico = 4,
        Estoque = 5,
        Financeiro = 6,
        Usuarios = 7,
        PerfilEmpresa = 8
    }

    public static class ModuloSistemaHelper
    {
        public const string PolicyPrefix = "Modulo:";

        public static string PolicyName(ModuloSistema modulo) => $"{PolicyPrefix}{modulo}";

        public static IReadOnlyList<ModuloSistema> Todos { get; } = Enum.GetValues<ModuloSistema>();

        public static string ObterNomeExibicao(ModuloSistema modulo) => modulo switch
        {
            ModuloSistema.Dashboard => "Dashboard",
            ModuloSistema.Clientes => "Clientes",
            ModuloSistema.Veiculos => "Veículos",
            ModuloSistema.OrdensServico => "Ordens de Serviço",
            ModuloSistema.Estoque => "Estoque / Peças",
            ModuloSistema.Financeiro => "Financeiro",
            ModuloSistema.Usuarios => "Usuários e Permissões",
            ModuloSistema.PerfilEmpresa => "Perfil da Empresa",
            _ => modulo.ToString()
        };

        public static string ObterDescricao(ModuloSistema modulo) => modulo switch
        {
            ModuloSistema.Dashboard => "Painel operacional, indicadores e fluxo do pátio",
            ModuloSistema.Clientes => "Cadastro, consulta e histórico de clientes",
            ModuloSistema.Veiculos => "Cadastro de veículos e prontuário automotivo",
            ModuloSistema.OrdensServico => "Abertura, edição, orçamento e PDF de O.S.",
            ModuloSistema.Estoque => "Catálogo de peças e movimentações de estoque",
            ModuloSistema.Financeiro => "Contas a pagar/receber, baixas e DRE",
            ModuloSistema.Usuarios => "Gerenciamento de colaboradores e acessos",
            ModuloSistema.PerfilEmpresa => "Dados da oficina, logo e termo de garantia",
            _ => string.Empty
        };

        public static string ObterIcone(ModuloSistema modulo) => modulo switch
        {
            ModuloSistema.Dashboard => "dashboard",
            ModuloSistema.Clientes => "group",
            ModuloSistema.Veiculos => "directions_car",
            ModuloSistema.OrdensServico => "build",
            ModuloSistema.Estoque => "inventory_2",
            ModuloSistema.Financeiro => "account_balance_wallet",
            ModuloSistema.Usuarios => "manage_accounts",
            ModuloSistema.PerfilEmpresa => "storefront",
            _ => "extension"
        };
    }
}
