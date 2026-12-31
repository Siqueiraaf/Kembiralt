namespace Kembiralt.Application.DTOs;

public record PacoteResponseDto(
    int Id,
    string Nome,
    string Nivel,
    string Descricao,
    int PrecoMensal,
    IReadOnlyList<string> Itens);