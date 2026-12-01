namespace desafio_sprint3.DTOs
{
    public record ErroResponse(int Status, string Mensagem, IEnumerable<string>? Erros = null);
}
