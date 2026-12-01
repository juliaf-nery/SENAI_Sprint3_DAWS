using desafio_sprint3.DTOs;
using desafio_sprint3.Exceptions;
using desafio_sprint3.Models;
using desafio_sprint3.Repositories;

namespace desafio_sprint3.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly ITokenService _tokens;

        public UsuarioService(IUsuarioRepository usuarios, ITokenService tokens)
        {
            _usuarios = usuarios;
            _tokens = tokens;
        }

        // Sempre cria perfil "Cliente" (Admin só pelo banco)
        public async Task<TokenDto> RegistrarAsync(RegistroDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _usuarios.EmailExisteAsync(email))
                throw new ConflictException("Já existe um usuário cadastrado com esse e-mail.");

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = email,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                Perfil = Perfis.Cliente
            };

            await _usuarios.AdicionarAsync(usuario);
            return _tokens.GerarToken(usuario);
        }

        public async Task<TokenDto> LoginAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var usuario = await _usuarios.ObterPorEmailAsync(email);

            // Mesma mensagem para e-mail inexistente e senha errada
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
                throw new NaoAutorizadoException("E-mail ou senha inválidos.");

            return _tokens.GerarToken(usuario);
        }
    }
}
