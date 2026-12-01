using System.Text;
using desafio_sprint3.DTOs;
using desafio_sprint3.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace desafio_sprint3.Services
{
    // Gera o token JWT (validade de 2 horas) com Id, nome, e-mail e perfil do usuário
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public TokenDto GerarToken(Usuario usuario)
        {
            var chave = _config["Jwt:Key"]!;
            var expiraEm = DateTime.UtcNow.AddHours(2);

            var descritor = new SecurityTokenDescriptor
            {
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                Expires = expiraEm,
                Claims = new Dictionary<string, object>
                {
                    ["sub"] = usuario.Id.ToString(),
                    ["name"] = usuario.Nome,
                    ["email"] = usuario.Email,
                    ["role"] = usuario.Perfil
                },
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descritor);

            return new TokenDto
            {
                Token = token,
                ExpiraEm = expiraEm,
                Nome = usuario.Nome,
                Perfil = usuario.Perfil
            };
        }
    }
}
