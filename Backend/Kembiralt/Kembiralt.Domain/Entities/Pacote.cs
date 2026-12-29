namespace Kembiralt.Domain.Entities;

public class Pacote
{
    private Pacote() { }

    public Pacote(int id, string nome, string nivel, string descricao, int precoMensal, string itensTexto)
    {
        if (precoMensal <= 0)
            throw new ArgumentOutOfRangeException(nameof(precoMensal),
                "O preço do pacote deve ser maior que zero");

        Id = id;
        Nome = nome;
        Nivel = nivel;
        Descricao = descricao;
        PrecoMensal = precoMensal;
        ItensTexto = itensTexto;
        Ativo = true;
    }

    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Nivel { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public int PrecoMensal { get; private set; }
    public string ItensTexto { get; private set; } = string.Empty;
    public bool Ativo { get; private set; }
}
