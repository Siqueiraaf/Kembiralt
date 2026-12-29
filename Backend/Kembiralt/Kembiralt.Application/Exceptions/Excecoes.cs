namespace Kembiralt.Application.Exceptions;

public class ValidacaoException(string mensagem) : Exception(mensagem);
public class NaoEncontradoException(string mensagem) : Exception(mensagem);
public class ConflitoException(string mensagem) : Exception(mensagem);
