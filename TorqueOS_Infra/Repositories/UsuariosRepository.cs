using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class UsuariosRepository(DataContext context) : BaseRepository<Usuarios>(context), IUsuariosRepository
    {
        private readonly DataContext _context = context;

        public async Task<Usuarios?> ObterPorEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email)) return null;
                var emailTratado = email.Trim().ToLower();
                return await _context.Usuario
                    .FirstOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == emailTratado);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar usuário por e-mail: {ex.Message}", ex);
            }
        }

        public async Task<Usuarios?> ObterPorTokenRecuperacaoAsync(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token)) return null;
                return await _context.Usuario
                    .FirstOrDefaultAsync(u => u.TokenRecuperacao == token);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar usuário por token: {ex.Message}", ex);
            }
        }

        public async Task<bool> EmailJaExisteAsync(string email, int? ignorarId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email)) return false;
                var emailTratado = email.Trim().ToLower();
                var query = _context.Usuario.AsNoTracking().Where(u => u.Email != null && u.Email.ToLower() == emailTratado);
                if (ignorarId.HasValue)
                {
                    query = query.Where(u => u.ID_Usuario != ignorarId.Value);
                }
                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao verificar duplicidade de e-mail: {ex.Message}", ex);
            }
        }

        public async Task RegistrarTentativaFalhaAsync(int usuarioId)
        {
            try
            {
                var usuario = await _context.Usuario.FindAsync(usuarioId);
                if (usuario != null)
                {
                    usuario.TentativasFalhas++;
                    // Se atingir 5 tentativas, bloqueia por 15 minutos
                    if (usuario.TentativasFalhas >= 5)
                    {
                        usuario.BloqueioAte = DateTime.UtcNow.AddMinutes(15);
                    }
                    usuario.DataAtualizacao = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao registrar tentativa falha: {ex.Message}", ex);
            }
        }

        public async Task ResetarTentativasAsync(int usuarioId)
        {
            try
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
            catch (Exception ex)
            {
                throw new Exception($"Erro ao resetar tentativas: {ex.Message}", ex);
            }
        }

        public async Task AtualizarUltimoLoginAsync(int usuarioId)
        {
            try
            {
                var usuario = await _context.Usuario.FindAsync(usuarioId);
                if (usuario != null)
                {
                    usuario.Ultimo_Login = DateTime.UtcNow;
                    usuario.TentativasFalhas = 0;
                    usuario.BloqueioAte = null;
                    usuario.DataAtualizacao = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar último login: {ex.Message}", ex);
            }
        }

        public async Task AtualizarSenhaAsync(int usuarioId, string novaSenhaHash)
        {
            try
            {
                var usuario = await _context.Usuario.FindAsync(usuarioId);
                if (usuario != null)
                {
                    usuario.SenhaHash = novaSenhaHash;
                    usuario.TokenRecuperacao = null;
                    usuario.TokenRecuperacaoExpiracao = null;
                    usuario.TentativasFalhas = 0;
                    usuario.BloqueioAte = null;
                    usuario.DataAtualizacao = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar senha: {ex.Message}", ex);
            }
        }

        public async Task SalvarTokenRecuperacaoAsync(int usuarioId, string token, DateTime expiracao)
        {
            try
            {
                var usuario = await _context.Usuario.FindAsync(usuarioId);
                if (usuario != null)
                {
                    usuario.TokenRecuperacao = token;
                    usuario.TokenRecuperacaoExpiracao = expiracao;
                    usuario.DataAtualizacao = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao salvar token de recuperação: {ex.Message}", ex);
            }
        }

        public async Task LimparTokenRecuperacaoAsync(int usuarioId)
        {
            try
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
            catch (Exception ex)
            {
                throw new Exception($"Erro ao limpar token de recuperação: {ex.Message}", ex);
            }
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
                    EmailTentativa = emailTentativa,
                    Sucesso = sucesso,
                    MotivoFalha = motivoFalha,
                    IP_Address = ipAddress,
                    UserAgent = userAgent,
                    DataHoraAcesso = DateTime.UtcNow
                };

                await _context.Acesso.AddAsync(acesso);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Falha de log não deve quebrar a execução principal, mas pode ser suprimida ou logada
            }
        }
    }
}
