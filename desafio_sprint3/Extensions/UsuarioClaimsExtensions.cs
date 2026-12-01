using System.Security.Claims;
using desafio_sprint3.Exceptions;
using desafio_sprint3.Models;

namespace desafio_sprint3.Extensions
{
    public static class UsuarioClaimsExtensions
    {
        // Lê o Id do usuário logado
        public static int ObterUsuarioId(this ClaimsPrincipal usuario)
        {
            var valor = usuario.FindFirst("sub")?.Value;
            if (!int.TryParse(valor, out var id))
                throw new NaoAutorizadoException("Token inválido.");
            return id;
        }

        public static bool EhAdmin(this ClaimsPrincipal usuario) => usuario.IsInRole(Perfis.Admin);
    }
}
