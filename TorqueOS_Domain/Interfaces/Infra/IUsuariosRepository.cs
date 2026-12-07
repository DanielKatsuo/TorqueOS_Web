using System;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Infra
{
    public interface IUsuariosRepository : IBaseRepository<Usuarios>
    {
        Task<Usuarios?> ObterPorEmailAsync(string email);
        Task<Usuarios?> ObterPorTokenRecuperacaoAsync(string token);
        Task<bool> EmailJaExisteAsync(string email, int? ignorarId = null);
        Task RegistrarTentativaFalhaAsync(int usuarioId);
        Task ResetarTentativasAsync(int usuarioId);
        Task AtualizarUltimoLoginAsync(int usuarioId);
        Task AtualizarSenhaAsync(int usuarioId, string novaSenhaHash);
        Task SalvarTokenRecuperacaoAsync(int usuarioId, string token, DateTime expiracao);
        Task LimparTokenRecuperacaoAsync(int usuarioId);
        Task<string> RotacionarSecurityStampAsync(int usuarioId);
        Task<int> ExpurgarLogsAcessoAntigosAsync(int diasRetencao = 14);
        Task AnonimizarUsuarioAsync(int usuarioId);
        Task RegistrarLogAcessoAsync(int? usuarioId, string emailTentativa, bool sucesso, string? motivoFalha, string? ipAddress, string? userAgent);
    }
}
