namespace Kembiralt.Application.DTOs;

public record PacoteResponse(
    int Id,
    string Nome,
    string Nivel,
    string Descricao,
    int PrecoMensalCentavos,
    IReadOnlyList<string> Itens);