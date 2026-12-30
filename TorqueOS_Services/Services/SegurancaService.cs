using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Seguranca;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Services.Services
{
    public class SegurancaService(
        IUsuariosRepository usuarioRepo,
        IPasswordHasherService passwordHasher,
        ILogger<SegurancaService> logger) : ISegurancaService
    {
        private readonly IUsuariosRepository _usuarioRepo = usuarioRepo;
        private readonly IPasswordHasherService _passwordHasher = passwordHasher;
        private readonly ILogger<SegurancaService> _logger = logger;

        private const string MensagemCredenciaisInvalidas = "E-mail ou senha inválidos.";
        private const string MensagemRecuperacaoNeutra = "Se o e-mail informado estiver cadastrado e ativo, as instruções de redefinição serão enviadas.";
        private const string TermoGarantiaDefault =
            "Garantia legal de 90 (noventa) dias para peças e serviços conforme o Art. 26 do CDC.\n" +
            "A garantia não cobre avarias decorrentes de mau uso, acidentes ou intervenção de terceiros.\n" +
            "Veículo inspecionado e liberado mediante teste de rodagem e conferência dos itens descritos.";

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
                    await RegistrarAuditoriaSeguraAsync(null, null, dto.Email, false, "Usuário não encontrado.", ipAddress, userAgent);
                    return (false, MensagemCredenciaisInvalidas, null);
                }

                if (!usuario.Ativo || usuario.Empresa == null || !usuario.Empresa.Ativo)
                {
                    await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, dto.Email, false, "Usuário ou empresa inativos.", ipAddress, userAgent);
                    return (false, MensagemCredenciaisInvalidas, null);
                }

                if (usuario.BloqueioAte.HasValue && usuario.BloqueioAte.Value.ToUniversalTime() > DateTime.UtcNow)
                {
                    var tempoRestante = Math.Ceiling((usuario.BloqueioAte.Value.ToUniversalTime() - DateTime.UtcNow).TotalMinutes);
                    await RegistrarAuditoriaSeguraAsync(
                        usuario.ID_Usuario,
                        usuario.EmpresaId,
                        dto.Email,
                        false,
                        $"Conta bloqueada temporariamente ({tempoRestante} min restantes).",
                        ipAddress,
                        userAgent);

                    return (false, $"Conta bloqueada temporariamente por excesso de tentativas. Tente novamente em {tempoRestante} minuto(s).", null);
                }

                var senhaCorreta = _passwordHasher.VerifyPassword(usuario.SenhaHash ?? string.Empty, dto.Senha);

                if (!senhaCorreta)
                {
                    try
                    {
                        await _usuarioRepo.RegistrarTentativaFalhaAsync(usuario.ID_Usuario);
                    }
                    catch (Exception lockoutEx)
                    {
                        _logger.LogError(lockoutEx, "Falha ao registrar tentativa de login falha (lockout) para o usuário ID {UsuarioId}.", usuario.ID_Usuario);
                    }

                    await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, dto.Email, false, "Senha incorreta.", ipAddress, userAgent);
                    return (false, MensagemCredenciaisInvalidas, null);
                }

                await _usuarioRepo.AtualizarUltimoLoginAsync(usuario.ID_Usuario);
                await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, dto.Email, true, null, ipAddress, userAgent);

                // Retenção LGPD: expurgo automático de logs de acesso com mais de 14 dias
                try
                {
                    await _usuarioRepo.ExpurgarLogsAcessoAntigosAsync(14);
                }
                catch (Exception purgeEx)
                {
                    _logger.LogWarning(purgeEx, "Falha ao executar expurgo automático de logs de acesso antigos (>14 dias).");
                }

                var securityStamp = string.IsNullOrEmpty(usuario.SecurityStamp)
                    ? await _usuarioRepo.RotacionarSecurityStampAsync(usuario.ID_Usuario)
                    : usuario.SecurityStamp;

                var modulosPermitidos = usuario.IsDono
                    ? ModuloSistemaHelper.Todos.ToList()
                    : usuario.Permissoes.Where(p => p.PodeAcessar).Select(p => p.Modulo).Distinct().ToList();

                var usuarioAutenticado = new UsuarioAutenticadoDTO
                {
                    IdUsuario = usuario.ID_Usuario,
                    EmpresaId = usuario.EmpresaId,
                    NomeEmpresa = usuario.Empresa.NomeFantasia,
                    Nome = usuario.Nome ?? "Usuário",
                    Email = usuario.Email ?? string.Empty,
                    Perfil = usuario.IsDono ? "Admin" : (usuario.Perfil ?? "Operador"),
                    IsDono = usuario.IsDono,
                    LembrarMe = dto.LembrarMe,
                    SecurityStamp = securityStamp,
                    ModulosPermitidos = modulosPermitidos
                };

                return (true, null, usuarioAutenticado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao autenticar usuário.");
                return (false, "Não foi possível processar a autenticação no momento. Tente novamente.", null);
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> CadastrarUsuarioAsync(
            CadastrarUsuarioDTO dto,
            string? ipAddress,
            string? userAgent)
        {
            var (sucesso, mensagem, _) = await CadastrarOficinaAsync(dto, ipAddress, userAgent);
            return (sucesso, mensagem);
        }

        public async Task<(bool Sucesso, string? Mensagem, UsuarioAutenticadoDTO? Usuario)> CadastrarOficinaAsync(
            CadastrarUsuarioDTO dto,
            string? ipAddress,
            string? userAgent)
        {
            try
            {
                var emailNormalizado = dto.Email.Trim().ToLower();
                var jaExiste = await _usuarioRepo.EmailJaExisteAsync(emailNormalizado);
                if (jaExiste)
                {
                    return (false, "Já existe uma conta cadastrada com este e-mail.", null);
                }

                var empresa = new Empresa
                {
                    NomeFantasia = dto.NomeFantasia.Trim(),
                    RazaoSocial = dto.NomeFantasia.Trim(),
                    CNPJ = string.IsNullOrWhiteSpace(dto.CNPJ) ? null : dto.CNPJ.Trim(),
                    Telefone = string.IsNullOrWhiteSpace(dto.TelefoneEmpresa) ? null : dto.TelefoneEmpresa.Trim(),
                    Email = emailNormalizado,
                    Endereco = string.IsNullOrWhiteSpace(dto.EnderecoEmpresa) ? null : dto.EnderecoEmpresa.Trim(),
                    Cidade = string.IsNullOrWhiteSpace(dto.CidadeEmpresa) ? null : dto.CidadeEmpresa.Trim(),
                    Estado = string.IsNullOrWhiteSpace(dto.EstadoEmpresa) ? null : dto.EstadoEmpresa.Trim().ToUpper(),
                    TermoGarantiaPadrao = TermoGarantiaDefault,
                    Ativo = true,
                    DataCriacao = DateTime.UtcNow
                };

                var securityStamp = Guid.NewGuid().ToString("N");
                var dono = new Usuarios
                {
                    Nome = dto.Nome.Trim(),
                    Email = emailNormalizado,
                    SenhaHash = _passwordHasher.HashPassword(dto.Senha),
                    Ativo = true,
                    IsDono = true,
                    Perfil = "Admin",
                    DataCadastro = DateTime.UtcNow,
                    SecurityStamp = securityStamp
                };

                var (empresaCriada, donoCriado) = await _usuarioRepo.CriarOficinaComDonoTransacionalAsync(
                    empresa,
                    dono,
                    ModuloSistemaHelper.Todos);

                await RegistrarAuditoriaSeguraAsync(
                    donoCriado.ID_Usuario,
                    empresaCriada.Id,
                    donoCriado.Email ?? emailNormalizado,
                    true,
                    "Cadastro de nova oficina e administrador (Dono) realizado.",
                    ipAddress,
                    userAgent);

                var autenticado = new UsuarioAutenticadoDTO
                {
                    IdUsuario = donoCriado.ID_Usuario,
                    EmpresaId = empresaCriada.Id,
                    NomeEmpresa = empresaCriada.NomeFantasia,
                    Nome = donoCriado.Nome ?? dto.Nome.Trim(),
                    Email = donoCriado.Email ?? emailNormalizado,
                    Perfil = "Admin",
                    IsDono = true,
                    LembrarMe = false,
                    SecurityStamp = securityStamp,
                    ModulosPermitidos = ModuloSistemaHelper.Todos.ToList()
                };

                return (true, "Oficina e conta administrativa criadas com sucesso!", autenticado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar nova oficina e usuário administrador.");
                return (false, "Não foi possível concluir o cadastro no momento.", null);
            }
        }

        public async Task<(bool Sucesso, string? Mensagem, string? NovoSecurityStamp)> AlterarSenhaAsync(
            int usuarioId,
            AlterarSenhaDTO dto,
            string? ipAddress = null,
            string? userAgent = null)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorIdComPermissoesAsync(usuarioId, ignorarFiltroTenant: true);
                if (usuario == null || !usuario.Ativo)
                {
                    return (false, "Usuário não encontrado ou inativo.", null);
                }

                var senhaAtualValida = _passwordHasher.VerifyPassword(usuario.SenhaHash ?? string.Empty, dto.SenhaAtual);
                if (!senhaAtualValida)
                {
                    await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, usuario.Email ?? string.Empty, false, "Tentativa falha de alteração de senha (senha atual incorreta).", ipAddress, userAgent);
                    return (false, "A senha atual informada está incorreta.", null);
                }

                var mesmaSenha = _passwordHasher.VerifyPassword(usuario.SenhaHash ?? string.Empty, dto.NovaSenha);
                if (mesmaSenha)
                {
                    return (false, "A nova senha não pode ser igual à senha atual.", null);
                }

                var novoHash = _passwordHasher.HashPassword(dto.NovaSenha);
                await _usuarioRepo.AtualizarSenhaAsync(usuario.ID_Usuario, novoHash);

                var atualizado = await _usuarioRepo.ObterPorIdComPermissoesAsync(usuario.ID_Usuario, ignorarFiltroTenant: true);
                await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, usuario.Email ?? string.Empty, true, "Alteração de senha concluída e sessões anteriores revogadas.", ipAddress, userAgent);

                return (true, "Senha alterada com sucesso!", atualizado?.SecurityStamp);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao alterar senha do usuário ID {UsuarioId}.", usuarioId);
                return (false, "Não foi possível alterar a senha no momento.", null);
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> SolicitarRecuperacaoSenhaAsync(
            RecuperarSenhaDTO dto,
            string? ipAddress,
            string? userAgent)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorEmailAsync(dto.Email);
                if (usuario == null || !usuario.Ativo)
                {
                    await RegistrarAuditoriaSeguraAsync(usuario?.ID_Usuario, usuario?.EmpresaId, dto.Email, false, "Solicitação de recuperação para conta inexistente ou inativa.", ipAddress, userAgent);
                    return (true, MensagemRecuperacaoNeutra);
                }

                var tokenBytes = RandomNumberGenerator.GetBytes(32);
                var tokenBruto = Convert.ToHexString(tokenBytes).ToLower();
                var tokenHash = ComputarHashSha256(tokenBruto);
                var expiracao = DateTime.UtcNow.AddMinutes(30);

                await _usuarioRepo.SalvarTokenRecuperacaoAsync(usuario.ID_Usuario, tokenHash, expiracao);

                await RegistrarAuditoriaSeguraAsync(
                    usuario.ID_Usuario,
                    usuario.EmpresaId,
                    dto.Email,
                    true,
                    "Solicitação de redefinição de senha gerada.",
                    ipAddress,
                    userAgent);

                _logger.LogInformation("Token de recuperação de senha gerado para usuário ID {UsuarioId} (expira em {Expiracao:u}).", usuario.ID_Usuario, expiracao);

                return (true, MensagemRecuperacaoNeutra);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar solicitação de recuperação de senha.");
                return (false, "Não foi possível processar sua solicitação no momento.");
            }
        }

        public async Task<(bool Sucesso, string? Mensagem)> RedefinirSenhaAsync(
            RedefinirSenhaDTO dto,
            string? ipAddress,
            string? userAgent)
        {
            try
            {
                var usuario = await _usuarioRepo.ObterPorEmailAsync(dto.Email);
                if (usuario == null || !usuario.Ativo || string.IsNullOrEmpty(usuario.TokenRecuperacao))
                {
                    await RegistrarAuditoriaSeguraAsync(usuario?.ID_Usuario, usuario?.EmpresaId, dto.Email, false, "Tentativa de redefinição com e-mail/token inválido ou conta inativa.", ipAddress, userAgent);
                    return (false, "Link de redefinição inválido ou já utilizado.");
                }

                var tokenHashFornecido = ComputarHashSha256(dto.Token?.Trim() ?? string.Empty);
                var hashArmazenadoBytes = Encoding.UTF8.GetBytes(usuario.TokenRecuperacao);
                var hashFornecidoBytes = Encoding.UTF8.GetBytes(tokenHashFornecido);

                if (hashArmazenadoBytes.Length != hashFornecidoBytes.Length ||
                    !CryptographicOperations.FixedTimeEquals(hashArmazenadoBytes, hashFornecidoBytes))
                {
                    await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, dto.Email, false, "Token de redefinição de senha inválido.", ipAddress, userAgent);
                    return (false, "Link de redefinição inválido ou já utilizado.");
                }

                if (!usuario.TokenRecuperacaoExpiracao.HasValue || usuario.TokenRecuperacaoExpiracao.Value.ToUniversalTime() < DateTime.UtcNow)
                {
                    await _usuarioRepo.LimparTokenRecuperacaoAsync(usuario.ID_Usuario);
                    await RegistrarAuditoriaSeguraAsync(usuario.ID_Usuario, usuario.EmpresaId, dto.Email, false, "Token de redefinição de senha expirado.", ipAddress, userAgent);
                    return (false, "O link de redefinição expirou. Solicite um novo link.");
                }

                var novoHash = _passwordHasher.HashPassword(dto.NovaSenha);
                await _usuarioRepo.AtualizarSenhaAsync(usuario.ID_Usuario, novoHash);

                await RegistrarAuditoriaSeguraAsync(
                    usuario.ID_Usuario,
                    usuario.EmpresaId,
                    usuario.Email ?? string.Empty,
                    true,
                    "Redefinição de senha concluída com sucesso e sessões revogadas.",
                    ipAddress,
                    userAgent);

                return (true, "Senha redefinida com sucesso! Você já pode realizar o login.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao redefinir senha.");
                return (false, "Não foi possível redefinir a senha no momento.");
            }
        }

        public async Task RegistrarLogoutAsync(
            int? usuarioId,
            string? email,
            string? ipAddress,
            string? userAgent)
        {
            int? empresaId = null;
            if (usuarioId.HasValue)
            {
                try
                {
                    var usuario = await _usuarioRepo.ObterPorIdComPermissoesAsync(usuarioId.Value, ignorarFiltroTenant: true);
                    empresaId = usuario?.EmpresaId;
                    await _usuarioRepo.RotacionarSecurityStampAsync(usuarioId.Value);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Falha ao rotacionar SecurityStamp no logout do usuário ID {UsuarioId}.", usuarioId.Value);
                }
            }

            await RegistrarAuditoriaSeguraAsync(usuarioId, empresaId, email ?? string.Empty, true, "Logout realizado.", ipAddress, userAgent);
        }

        private async Task RegistrarAuditoriaSeguraAsync(
            int? usuarioId,
            int? empresaId,
            string email,
            bool sucesso,
            string? motivo,
            string? ipAddress,
            string? userAgent)
        {
            try
            {
                await _usuarioRepo.RegistrarLogAcessoAsync(usuarioId, empresaId, email, sucesso, motivo, ipAddress, userAgent);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao registrar auditoria de acesso para o evento '{Motivo}'.", motivo ?? "Login");
            }
        }

        private static string ComputarHashSha256(string valor)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(valor));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
