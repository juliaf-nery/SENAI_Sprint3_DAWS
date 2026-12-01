namespace desafio_sprint3.Exceptions
{
    // Cada uma carrega o status HTTP correspondente
    public abstract class AppException : Exception
    {
        public int StatusCode { get; }

        protected AppException(string mensagem, int statusCode) : base(mensagem)
        {
            StatusCode = statusCode;
        }
    }

    // Regra de negócio violada ou dado inválido (400)
    public class BusinessException : AppException
    {
        public BusinessException(string mensagem) : base(mensagem, StatusCodes.Status400BadRequest) { }
    }

    // Credenciais inválidas ou token ausente (401)
    public class NaoAutorizadoException : AppException
    {
        public NaoAutorizadoException(string mensagem) : base(mensagem, StatusCodes.Status401Unauthorized) { }
    }

    // Recurso não encontrado (404)
    public class NotFoundException : AppException
    {
        public NotFoundException(string mensagem) : base(mensagem, StatusCodes.Status404NotFound) { }
    }

    // Conflito com o estado atual dos dados, ex.: e-mail duplicado (409)
    public class ConflictException : AppException
    {
        public ConflictException(string mensagem) : base(mensagem, StatusCodes.Status409Conflict) { }
    }
}
