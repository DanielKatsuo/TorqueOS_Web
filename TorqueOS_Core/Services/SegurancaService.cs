using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Seguranca;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Services.Services
{
    public class SegurancaService(
        IUsuariosRepository usuarioRepo, 
        IPasswordHasherService passwordHasher) : ISegurancaService
    {
        private readonly IUsuariosRepository _usuarioRepo = usuarioRepo;
        private readonly IPasswordHasherService _passwordHasher = passwordHasher;

        public async Task<(bool Sucesso, string? Mensagem, UsuarioAutenticadoDTO? Usuario)> AutenticarAsync(
            LoginDTO dto, 
            string? ipAddress, 
            string? userAgent)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorEmailAsync(dto.Email);

                if (usuario == null)
                {
                    try
                    {
                        await _usuarioRepo.RegistrarLogAcessoAsync(
                            null, 
                            dto.Email, 
                            false, 
                            "Usuário não encontrado.", 
                            ipAddress, 
                            userAgent);
                    }
                    catch
                    {
                        // Falha de auditoria não deve impedir resposta
                    }

                    return (false, "E-mail ou senha inválidos.", null);
                }

                if (!usuario.Ativo)
                {
                    try
                    {
                        await _usuarioRepo.RegistrarLogAcessoAsync(
                            usuario.ID_Usuario, 
                            dto.Email, 
                            false, 
                            "Usuário inativo.", 
                            ipAddress, 
                            userAgent);
                    }
                    catch
                    {
                        // Falha de auditoria não deve impedir resposta
                    }

                    return (false, "Este usuário está inativo no sistema. Contate o administrador.", null);
                }

                // Verificar bloqueio temporário de conta por excesso de tentativas
                if (usuario.BloqueioAte.HasValue && usuario.BloqueioAte.Value.ToUniversalTime() > DateTime.UtcNow)
                {
                    var tempoRestante = Math.Ceiling((usuario.BloqueioAte.Value.ToUniversalTime() - DateTime.UtcNow).TotalMinutes);
                    try
                    {
                        await _usuarioRepo.RegistrarLogAcessoAsync(
                            usuario.ID_Usuario, 
                            dto.Email, 
                            false, 
                            $"Conta bloqueada temporariamente ({tempoRestante} min restantes).", 
                            ipAddress, 
                            userAgent);
                    }
                    catch
                    {
                        // Falha de auditoria não deve impedir resposta
                    }

                    return (false, $"Conta bloqueada por excesso de tentativas. Tente novamente em {tempoRestante} minuto(s).", null);
                }

                // Validar senha
                var senhaCorreta = _passwordHasher.VerifyPassword(usuario.SenhaHash ?? string.Empty, dto.Senha);

                if (!senhaCorreta)
                {
                    try
                    {
                        await _usuarioRepo.RegistrarTentativaFalhaAsync(usuario.ID_Usuario);
                        await _usuarioRepo.RegistrarLogAcessoAsync(
                            usuario.ID_Usuario, 
                            dto.Email, 
                            false, 
                            "Senha incorreta.", 
                            ipAddress, 
                            userAgent);
                    }
                    catch
                    {
                        // Falha ao persistir métricas de auditoria não deve vazar erro interno ao usuário
                    }

                    return (false, "E-mail ou senha inválidos.", null);
                }

                // Autenticação com sucesso
                await _usuarioRepo.AtualizarUltimoLoginAsync(usuario.ID_Usuario);
                await _usuarioRepo.RegistrarLogAcessoAsync(
                    usuario.ID_Usuario, 
                    dto.Email, 
                    true, 
                    null, 
                    ipAddress, 
                    userAgent);

                var usuarioAutenticado = new UsuarioAutenticadoDTO
                {
                    IdUsuario = usuario.ID_Usuario,
                    Nome = usuario.Nome ?? "Usuário",
                    Email = usuario.Email ?? string.Empty,
                    Perfil = usuario.Perfil ?? "Operador",
                    LembrarMe = dto.LembrarMe
                };

                return (true, null, usuarioAutenticado);
            }
            catch (Exception ex)
            {
                return (false, $"Erro interno ao autenticar: {ex.Message}", null);
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> CadastrarUsuarioAsync(
            CadastrarUsuarioDTO dto, 
            string? ipAddress, 
            string? userAgent)
        {
            try
            {
                var jaExiste = await _usuarioRepo.EmailJaExisteAsync(dto.Email);
                if (jaExiste)
                {
                    return (false, "Já existe um usuário cadastrado com este e-mail.");
                }

                var senhaHash = _passwordHasher.HashPassword(dto.Senha);

                var novoUsuario = new Usuarios
                {
                    Nome = dto.Nome.Trim(),
                    Email = dto.Email.Trim().ToLower(),
                    SenhaHash = senhaHash,
                    Ativo = true,
                    DataCadastro = DateTime.UtcNow,
                    Perfil = "Operador"
                };

                await _usuarioRepo.Add(novoUsuario);

                await _usuarioRepo.RegistrarLogAcessoAsync(
                    novoUsuario.ID_Usuario, 
                    novoUsuario.Email, 
                    true, 
                    "Cadastro de nova conta realizado.", 
                    ipAddress, 
                    userAgent);

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Erro ao cadastrar usuário: {ex.Message}");
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> AlterarSenhaAsync(
            int usuarioId, 
            AlterarSenhaDTO dto)
        {
            try
            {
                var usuario = await _usuarioRepo.GetById(usuarioId);
                if (usuario == null)
                {
                    return (false, "Usuário não encontrado.");
                }

                // Verificar senha atual
                var senhaAtualValida = _passwordHasher.VerifyPassword(usuario.SenhaHash ?? string.Empty, dto.SenhaAtual);
                if (!senhaAtualValida)
                {
                    return (false, "A senha atual informada está incorreta.");
                }

                // Garantir que a nova senha é diferente da atual
                var mesmaSenha = _passwordHasher.VerifyPassword(usuario.SenhaHash ?? string.Empty, dto.NovaSenha);
                if (mesmaSenha)
                {
                    return (false, "A nova senha não pode ser igual à senha atual.");
                }

                // Gerar novo hash e salvar
                var novoHash = _passwordHasher.HashPassword(dto.NovaSenha);
                await _usuarioRepo.AtualizarSenhaAsync(usuario.ID_Usuario, novoHash);

                return (true, "Senha alterada com sucesso!");
            }
            catch (Exception ex)
            {
                return (false, $"Erro ao alterar senha: {ex.Message}");
            }
        }

        public async Task<(bool Sucesso, string? Mensagem, string? Token)> SolicitarRecuperacaoSenhaAsync(
            RecuperarSenhaDTO dto, 
            string? ipAddress, 
            string? userAgent)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorEmailAsync(dto.Email);
                if (usuario == null || !usuario.Ativo)
                {
                    // Retorno neutro para evitar enumeração de contas
                    return (true, "Se o e-mail informado estiver cadastrado, as instruções de redefinição serão geradas.", null);
                }

                // Gerar token seguro de 32 bytes URL-safe
                var tokenBytes = RandomNumberGenerator.GetBytes(32);
                var token = Convert.ToHexString(tokenBytes).ToLower();
                var expiracao = DateTime.UtcNow.AddMinutes(30);

                await _usuarioRepo.SalvarTokenRecuperacaoAsync(usuario.ID_Usuario, token, expiracao);

                await _usuarioRepo.RegistrarLogAcessoAsync(
                    usuario.ID_Usuario, 
                    dto.Email, 
                    true, 
                    "Solicitação de redefinição de senha gerada.", 
                    ipAddress, 
                    userAgent);

                return (true, "Instruções de redefinição de senha geradas com sucesso.", token);
            }
            catch (Exception ex)
            {
                return (false, $"Erro ao processar solicitação: {ex.Message}", null);
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> RedefinirSenhaAsync(
            RedefinirSenhaDTO dto, 
            string? ipAddress, 
            string? userAgent)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorTokenRecuperacaoAsync(dto.Token);
                if (usuario == null || usuario.Email?.ToLower() != dto.Email.Trim().ToLower())
                {
                    return (false, "Link de redefinição inválido ou já utilizado.");
                }

                if (!usuario.TokenRecuperacaoExpiracao.HasValue || usuario.TokenRecuperacaoExpiracao.Value.ToUniversalTime() < DateTime.UtcNow)
                {
                    await _usuarioRepo.LimparTokenRecuperacaoAsync(usuario.ID_Usuario);
                    return (false, "O link de redefinição expirou. Solicite um novo link.");
                }

                var novoHash = _passwordHasher.HashPassword(dto.NovaSenha);
                await _usuarioRepo.AtualizarSenhaAsync(usuario.ID_Usuario, novoHash);

                await _usuarioRepo.RegistrarLogAcessoAsync(
                    usuario.ID_Usuario, 
                    usuario.Email ?? string.Empty, 
                    true, 
                    "Redefinição de senha concluída com sucesso.", 
                    ipAddress, 
                    userAgent);

                return (true, "Senha redefinida com sucesso! Você já pode realizar o login.");
            }
            catch (Exception ex)
            {
                return (false, $"Erro ao redefinir senha: {ex.Message}");
            }
        }
    }
}
