using Kembiralt.Domain.Enums;

namespace Kembiralt.Domain.Entities;

public class Contratacao
{
    private Contratacao() { }

    public Contratacao(int pacoteId, int valorCentavos,
        string empresa, string nomeResponsavel, string email,
        string cnpj, string telefone, string chaveIdempotencia)
    {
        if (valorCentavos <= 0)
            throw new ArgumentOutOfRangeException(nameof(valorCentavos),
                "O valor da contratação deve ser maior que zero.");


        Id = Guid.NewGuid();
        PacoteId = pacoteId;
        ValorCentavos = valorCentavos;
        Empresa = empresa;
        NomeResponsavel = nomeResponsavel;
        Email = email;
        Cnpj = cnpj;
        Telefone = telefone;
        ChaveIdempotencia = chaveIdempotencia;
        Status = StatusContratacao.AguardandoPagamento;
        CriadaEmUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public int PacoteId { get; private set; }
    public Pacote? Pacote { get; private set; }
    public int ValorCentavos { get; private set; }
    public string Empresa { get; private set; } = string.Empty;
    public string NomeResponsavel { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public string Telefone { get; private set; } = string.Empty;
    public StatusContratacao Status { get; private set; }
    public string ChaveIdempotencia { get; private set; } = string.Empty;
    public DateTime CriadaEmUtc { get; private set; }
    public Pagamento? Pagamento { get; private set; }

    public void MarcarComoPaga() => AlterarStatus(StatusContratacao.Paga);
    public void Cancelar() => AlterarStatus(StatusContratacao.Cancelada);
    public void MarcarComoFalha() => AlterarStatus(StatusContratacao.Falhou);

    private void AlterarStatus(StatusContratacao novoStatus)
    {
        if (Status != StatusContratacao.AguardandoPagamento)
            throw new InvalidOperationException(
                $"Contratação em status {Status} não pode mudar para {novoStatus}.");

        Status = novoStatus;
    }
}
