using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Usuarios;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Services.Services
{
    public class GestaoUsuariosService(
        IUsuariosRepository usuarioRepo,
        IPasswordHasherService passwordHasher,
        ITenantProvider tenantProvider,
        ILogger<GestaoUsuariosService> logger) : IGestaoUsuariosService
    {
        private readonly IUsuariosRepository _usuarioRepo = usuarioRepo;
        private readonly IPasswordHasherService _passwordHasher = passwordHasher;
        private readonly ITenantProvider _tenantProvider = tenantProvider;
        private readonly ILogger<GestaoUsuariosService> _logger = logger;

        public async Task<List<UsuarioListaDTO>> ListarUsuariosAsync()
        {
            var usuarios = await _usuarioRepo.ListarDaEmpresaComPermissoesAsync();
            return usuarios.Select(MapearParaDto).ToList();
        }

        public async Task<UsuarioListaDTO?> ObterPorIdAsync(int id)
        {
            var usuario = await _usuarioRepo.ObterPorIdComPermissoesAsync(id, ignorarFiltroTenant: false);
            return usuario == null ? null : MapearParaDto(usuario);
        }

        public async Task<(bool Sucesso, string? Mensagem)> CriarUsuarioAsync(CriarUsuarioEmpresaDTO dto)
        {
            try
            {
                var empresaId = _tenantProvider.ObterEmpresaIdObrigatorio();
                var emailNormalizado = dto.Email.Trim().ToLower();

                if (await _usuarioRepo.EmailJaExisteAsync(emailNormalizado))
                {
                    return (false, "Já existe um usuário cadastrado com este e-mail.");
                }

                var modulos = (dto.Modulos ?? new List<ModuloSistema>()).Distinct().ToList();
                var temAdmin = modulos.Contains(ModuloSistema.Usuarios);

                var novoUsuario = new Usuarios
                {
                    EmpresaId = empresaId,
                    Nome = dto.Nome.Trim(),
                    Email = emailNormalizado,
                    SenhaHash = _passwordHasher.HashPassword(dto.SenhaInicial),
                    Ativo = true,
                    IsDono = false,
                    Perfil = temAdmin ? "Admin" : "Operador",
                    DataCadastro = DateTime.UtcNow,
                    SecurityStamp = Guid.NewGuid().ToString("N")
                };

                await _usuarioRepo.Add(novoUsuario);
                await _usuarioRepo.AtualizarPermissoesAsync(novoUsuario.ID_Usuario, empresaId, modulos);

                return (true, "Usuário criado com sucesso!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar usuário da empresa.");
                return (false, "Não foi possível criar o usuário no momento.");
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> EditarUsuarioAsync(EditarUsuarioEmpresaDTO dto, int usuarioLogadoId)
        {
            try
            {
                var empresaId = _tenantProvider.ObterEmpresaIdObrigatorio();
                var usuario = await _usuarioRepo.ObterPorIdComPermissoesAsync(dto.Id, ignorarFiltroTenant: false);

                if (usuario == null)
                {
                    return (false, "Usuário não encontrado nesta empresa.");
                }

                if (usuario.IsDono)
                {
                    if (!dto.Ativo)
                    {
                        return (false, "O proprietário (Dono) da oficina não pode ser desativado.");
                    }

                    usuario.Nome = dto.Nome.Trim();
                    usuario.Perfil = "Admin";
                    usuario.Ativo = true;
                    usuario.DataAtualizacao = DateTime.UtcNow;
                    await _usuarioRepo.Update(usuario);
                    await _usuarioRepo.AtualizarPermissoesAsync(usuario.ID_Usuario, empresaId, ModuloSistemaHelper.Todos);

                    return (true, "Dados do proprietário atualizados (acesso total preservado).");
                }

                if (usuario.ID_Usuario == usuarioLogadoId && !dto.Ativo)
                {
                    return (false, "Você não pode desativar sua própria conta.");
                }

                var modulos = (dto.Modulos ?? new List<ModuloSistema>()).Distinct().ToList();
                if (usuario.ID_Usuario == usuarioLogadoId && !modulos.Contains(ModuloSistema.Usuarios))
                {
                    return (false, "Você não pode remover sua própria permissão do módulo de Usuários.");
                }

                usuario.Nome = dto.Nome.Trim();
                usuario.Ativo = dto.Ativo;
                usuario.Perfil = modulos.Contains(ModuloSistema.Usuarios) ? "Admin" : "Operador";
                usuario.SecurityStamp = Guid.NewGuid().ToString("N");
                usuario.DataAtualizacao = DateTime.UtcNow;

                await _usuarioRepo.Update(usuario);
                await _usuarioRepo.AtualizarPermissoesAsync(usuario.ID_Usuario, empresaId, modulos);

                return (true, "Usuário e permissões atualizados com sucesso!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao editar usuário ID {UsuarioId}.", dto.Id);
                return (false, "Não foi possível atualizar o usuário no momento.");
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> RedefinirSenhaAsync(RedefinirSenhaUsuarioEmpresaDTO dto, int usuarioLogadoId)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorIdComPermissoesAsync(dto.Id, ignorarFiltroTenant: false);
                if (usuario == null)
                {
                    return (false, "Usuário não encontrado nesta empresa.");
                }

                if (usuario.IsDono && usuario.ID_Usuario != usuarioLogadoId)
                {
                    return (false, "Apenas o próprio proprietário pode redefinir sua senha.");
                }

                var novoHash = _passwordHasher.HashPassword(dto.NovaSenha);
                await _usuarioRepo.AtualizarSenhaAsync(usuario.ID_Usuario, novoHash);

                return (true, "Senha redefinida com sucesso! As sessões anteriores do usuário foram revogadas.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao redefinir senha do usuário ID {UsuarioId}.", dto.Id);
                return (false, "Não foi possível redefinir a senha no momento.");
            }
        }

        private static UsuarioListaDTO MapearParaDto(Usuarios u) => new()
        {
            Id = u.ID_Usuario,
            Nome = u.Nome ?? string.Empty,
            Email = u.Email ?? string.Empty,
            Perfil = u.IsDono ? "Admin" : (u.Perfil ?? "Operador"),
            IsDono = u.IsDono,
            Ativo = u.Ativo,
            DataCadastro = u.DataCadastro,
            UltimoLogin = u.Ultimo_Login,
            ModulosPermitidos = u.IsDono
                ? ModuloSistemaHelper.Todos.ToList()
                : u.Permissoes.Where(p => p.PodeAcessar).Select(p => p.Modulo).Distinct().OrderBy(m => (int)m).ToList()
        };
    }
}
