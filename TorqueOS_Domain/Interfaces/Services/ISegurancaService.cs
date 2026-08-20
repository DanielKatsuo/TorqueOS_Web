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

        Task<(bool Sucesso, string? Mensagem)> AlterarSenhaAsync(
            int usuarioId, 
            AlterarSenhaDTO dto);

        Task<(bool Sucesso, string? Mensagem, string? Token)> SolicitarRecuperacaoSenhaAsync(
            RecuperarSenhaDTO dto, 
            string? ipAddress, 
            string? userAgent);

        Task<(bool Sucesso, string? Mensagem)> RedefinirSenhaAsync(
            RedefinirSenhaDTO dto, 
            string? ipAddress, 
            string? userAgent);
    }
}
