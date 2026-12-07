using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class UsuariosRepository(DataContext context, ILogger<UsuariosRepository> logger)
        : BaseRepository<Usuarios>(context), IUsuariosRepository
    {
        private readonly DataContext _context = context;
        private readonly ILogger<UsuariosRepository> _logger = logger;

        public async Task<Usuarios?> ObterPorEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            var emailTratado = email.Trim().ToLower();
            return await _context.Usuario
                .FirstOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == emailTratado);
        }

        public async Task<Usuarios?> ObterPorTokenRecuperacaoAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            return await _context.Usuario
                .FirstOrDefaultAsync(u => u.TokenRecuperacao == token);
        }

        public async Task<bool> EmailJaExisteAsync(string email, int? ignorarId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var emailTratado = email.Trim().ToLower();
            var query = _context.Usuario.AsNoTracking()
                .Where(u => u.Email != null && u.Email.ToLower() == emailTratado);
            if (ignorarId.HasValue)
            {
                query = query.Where(u => u.ID_Usuario != ignorarId.Value);
            }
            return await query.AnyAsync();
        }

        public async Task RegistrarTentativaFalhaAsync(int usuarioId)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.TentativasFalhas++;
                if (usuario.TentativasFalhas >= 5)
                {
                    usuario.BloqueioAte = DateTime.UtcNow.AddMinutes(15);
                }
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ResetarTentativasAsync(int usuarioId)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.TentativasFalhas = 0;
                usuario.BloqueioAte = null;
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task AtualizarUltimoLoginAsync(int usuarioId)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.Ultimo_Login = DateTime.UtcNow;
                usuario.TentativasFalhas = 0;
                usuario.BloqueioAte = null;
                if (string.IsNullOrEmpty(usuario.SecurityStamp))
                {
                    usuario.SecurityStamp = Guid.NewGuid().ToString("N");
                }
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task AtualizarSenhaAsync(int usuarioId, string novaSenhaHash)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.SenhaHash = novaSenhaHash;
                usuario.TokenRecuperacao = null;
                usuario.TokenRecuperacaoExpiracao = null;
                usuario.TentativasFalhas = 0;
                usuario.BloqueioAte = null;
                usuario.SecurityStamp = Guid.NewGuid().ToString("N");
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<string> RotacionarSecurityStampAsync(int usuarioId)
        {
            var novoStamp = Guid.NewGuid().ToString("N");
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.SecurityStamp = novoStamp;
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
            return novoStamp;
        }

        public async Task SalvarTokenRecuperacaoAsync(int usuarioId, string tokenHash, DateTime expiracao)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.TokenRecuperacao = tokenHash;
                usuario.TokenRecuperacaoExpiracao = expiracao;
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task LimparTokenRecuperacaoAsync(int usuarioId)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.TokenRecuperacao = null;
                usuario.TokenRecuperacaoExpiracao = null;
                usuario.DataAtualizacao = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> ExpurgarLogsAcessoAntigosAsync(int diasRetencao = 14)
        {
            var limite = DateTime.UtcNow.AddDays(-Math.Max(1, diasRetencao));
            var antigos = await _context.Acesso
                .Where(a => a.DataHoraAcesso < limite)
                .ToListAsync();

            if (antigos.Count == 0) return 0;

            _context.Acesso.RemoveRange(antigos);
            await _context.SaveChangesAsync();
            return antigos.Count;
        }

        public async Task AnonimizarUsuarioAsync(int usuarioId)
        {
            var usuario = await _context.Usuario.FindAsync(usuarioId);
            if (usuario == null) return;

            usuario.Nome = $"Usuário Anonimizado #{usuario.ID_Usuario}";
            usuario.Email = $"anonimizado-{usuario.ID_Usuario}@removido.local";
            usuario.SenhaHash = null;
            usuario.Ativo = false;
            usuario.TokenRecuperacao = null;
            usuario.TokenRecuperacaoExpiracao = null;
            usuario.SecurityStamp = Guid.NewGuid().ToString("N");
            usuario.DataAtualizacao = DateTime.UtcNow;

            var logs = await _context.Acesso
                .Where(a => a.ID_Usuario != null && a.ID_Usuario.ID_Usuario == usuarioId)
                .ToListAsync();

            foreach (var log in logs)
            {
                log.EmailTentativa = "anonimizado@removido.local";
                log.IP_Address = null;
                log.UserAgent = null;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RegistrarLogAcessoAsync(
            int? usuarioId,
            string emailTentativa,
            bool sucesso,
            string? motivoFalha,
            string? ipAddress,
            string? userAgent)
        {
            try
            {
                Usuarios? usuario = null;
                if (usuarioId.HasValue)
                {
                    usuario = await _context.Usuario.FindAsync(usuarioId.Value);
                }

                var acesso = new Acessos
                {
                    ID_Usuario = usuario,
                    EmailTentativa = Truncate(emailTentativa, 200) ?? string.Empty,
                    Sucesso = sucesso,
                    MotivoFalha = Truncate(motivoFalha, 500),
                    IP_Address = Truncate(ipAddress, 64),
                    UserAgent = Truncate(userAgent, 512),
                    DataHoraAcesso = DateTime.UtcNow
                };

                await _context.Acesso.AddAsync(acesso);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao persistir registro de auditoria na tabela Acesso para o evento '{Motivo}'.", motivoFalha ?? "Login");
            }
        }

        private static string? Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength) return value;
            return value[..maxLength];
        }
    }
}
