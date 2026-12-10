using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Seguranca;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface ISegurancaService
    {
        Task<(bool Sucesso, string? Mensagem, UsuarioAutenticadoDTO? Usuario)> AutenticarAsync(
            LoginDTO dto, 
            string? ipAddress, 
            string? userAgent);

        Task<(bool Sucesso, string? Mensagem)> CadastrarUsuarioAsync(
            CadastrarUsuarioDTO dto,
            string? ipAddress,
            string? userAgent);

        Task<(bool Sucesso, string? Mensagem, UsuarioAutenticadoDTO? Usuario)> CadastrarOficinaAsync(
            CadastrarUsuarioDTO dto,
            string? ipAddress,
            string? userAgent);

        Task<(bool Sucesso, string? Mensagem, string? NovoSecurityStamp)> AlterarSenhaAsync(
            int usuarioId,
            AlterarSenhaDTO dto,
            string? ipAddress = null,
            string? userAgent = null);

        Task<(bool Sucesso, string? Mensagem)> SolicitarRecuperacaoSenhaAsync(
            RecuperarSenhaDTO dto, 
            string? ipAddress, 
            string? userAgent);

        Task<(bool Sucesso, string? Mensagem)> RedefinirSenhaAsync(
            RedefinirSenhaDTO dto, 
            string? ipAddress, 
            string? userAgent);

        Task RegistrarLogoutAsync(
            int? usuarioId,
            string? email,
            string? ipAddress,
            string? userAgent);
    }
}
