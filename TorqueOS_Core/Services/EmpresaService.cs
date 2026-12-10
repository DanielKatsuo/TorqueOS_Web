using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Empresa;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Services.Services
{
    public class EmpresaService(
        IEmpresaRepository empresaRepo,
        ITenantProvider tenantProvider,
        ILogger<EmpresaService> logger) : IEmpresaService
    {
        private readonly IEmpresaRepository _empresaRepo = empresaRepo;
        private readonly ITenantProvider _tenantProvider = tenantProvider;
        private readonly ILogger<EmpresaService> _logger = logger;

        public async Task<EmpresaPerfilDTO?> ObterEmpresaAtualAsync()
        {
            var empresaId = _tenantProvider.EmpresaId;
            if (!empresaId.HasValue || empresaId.Value <= 0) return null;

            var empresa = await _empresaRepo.ObterPorIdAsync(empresaId.Value);
            if (empresa == null) return null;

            return new EmpresaPerfilDTO
            {
                Id = empresa.Id,
                NomeFantasia = empresa.NomeFantasia,
                RazaoSocial = empresa.RazaoSocial,
                CNPJ = empresa.CNPJ,
                Telefone = empresa.Telefone,
                Email = empresa.Email,
                Endereco = empresa.Endereco,
                Cidade = empresa.Cidade,
                Estado = empresa.Estado,
                CEP = empresa.CEP,
                LogoUrl = empresa.LogoUrl,
                TermoGarantiaPadrao = empresa.TermoGarantiaPadrao,
                Ativo = empresa.Ativo,
                DataCriacao = empresa.DataCriacao
            };
        }

        public async Task<(bool Sucesso, string? Mensagem)> AtualizarPerfilAsync(EmpresaPerfilDTO dto)
        {
            try
            {
                var empresaId = _tenantProvider.ObterEmpresaIdObrigatorio();
                var empresa = await _empresaRepo.ObterPorIdAsync(empresaId);
                if (empresa == null)
                {
                    return (false, "Empresa não encontrada.");
                }

                empresa.NomeFantasia = dto.NomeFantasia.Trim();
                empresa.RazaoSocial = string.IsNullOrWhiteSpace(dto.RazaoSocial) ? null : dto.RazaoSocial.Trim();
                empresa.CNPJ = string.IsNullOrWhiteSpace(dto.CNPJ) ? null : dto.CNPJ.Trim();
                empresa.Telefone = string.IsNullOrWhiteSpace(dto.Telefone) ? null : dto.Telefone.Trim();
                empresa.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim().ToLower();
                empresa.Endereco = string.IsNullOrWhiteSpace(dto.Endereco) ? null : dto.Endereco.Trim();
                empresa.Cidade = string.IsNullOrWhiteSpace(dto.Cidade) ? null : dto.Cidade.Trim();
                empresa.Estado = string.IsNullOrWhiteSpace(dto.Estado) ? null : dto.Estado.Trim().ToUpper();
                empresa.CEP = string.IsNullOrWhiteSpace(dto.CEP) ? null : dto.CEP.Trim();
                empresa.TermoGarantiaPadrao = string.IsNullOrWhiteSpace(dto.TermoGarantiaPadrao) ? null : dto.TermoGarantiaPadrao.Trim();

                if (dto.LogoUrl != null)
                {
                    empresa.LogoUrl = string.IsNullOrWhiteSpace(dto.LogoUrl) ? null : dto.LogoUrl.Trim();
                }

                await _empresaRepo.AtualizarAsync(empresa);
                return (true, "Perfil da empresa atualizado com sucesso!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar perfil da empresa.");
                return (false, "Não foi possível atualizar os dados da empresa no momento.");
            }
        }
    }
}
