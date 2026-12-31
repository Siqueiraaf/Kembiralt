using Kembiralt.Domain.Enums;

namespace Kembiralt.Domain.Entities;

public class Pagamento
{
    private Pagamento() { }

    public Pagamento(
        Guid contratacaoId,
        string gateway,
        bool simulado,
        FormaPagamento forma,
        string? ultimosDigitosCartao = null,
        int parcelas = 1,
        int valorParcelaCentavos = 0)
    {
        Id = Guid.NewGuid();
        ContratacaoId = contratacaoId;
        Gateway = gateway;
        Simulado = simulado;
        Forma = forma;
        UltimosDigitosCartao = ultimosDigitosCartao;
        Parcelas = parcelas;
        ValorParcelaCentavos = valorParcelaCentavos;
        Status = StatusPagamento.Processando;
        CriadoEmUtc = DateTime.UtcNow;
        AtualizadoEmUtc = CriadoEmUtc;
    }

    public Guid Id { get; private set; }
    public Guid ContratacaoId { get; private set; }
    public string Gateway { get; private set; } = string.Empty;
    public bool Simulado { get; private set; }
    public StatusPagamento Status { get; private set; }
    public string? GatewayTransacaoId { get; private set; }
    public string? QrCode { get; private set; }
    public string? PayUrl { get; private set; }
    public FormaPagamento Forma { get; private set; }
    public string? UltimosDigitosCartao { get; private set; }
    public int Parcelas { get; private set; } = 1;
    public int ValorParcelaCentavos { get; private set; }
    public string? LinhaDigitavel { get; private set; }
    public DateTime? VencimentoUtc { get; private set; }
    public DateTime CriadoEmUtc { get; private set; }
    public DateTime AtualizadoEmUtc { get; private set; }

    public void RegistrarInicio(
        string? gatewayTransacaoId,
        string? qrCode,
        string? payUrl,
        string? linhaDigitavel = null,
        DateTime? vencimentoUtc = null)
    {
        GarantirProcessando();
        GatewayTransacaoId = gatewayTransacaoId;
        QrCode = qrCode;
        PayUrl = payUrl;
        LinhaDigitavel = linhaDigitavel;
        VencimentoUtc = vencimentoUtc;
        AtualizadoEmUtc = DateTime.UtcNow;
    }

    public void Aprovar() => AlterarStatus(StatusPagamento.Aprovado);
    public void Recusar() => AlterarStatus(StatusPagamento.Recusado);
    public void Cancelar() => AlterarStatus(StatusPagamento.Cancelado);
    public void Falhar() => AlterarStatus(StatusPagamento.Falhou);

    private void AlterarStatus(StatusPagamento novoStatus)
    {
        GarantirProcessando();
        Status = novoStatus;
        AtualizadoEmUtc = DateTime.UtcNow;
    }

    private void GarantirProcessando()
    {
        if (Status != StatusPagamento.Processando)
            throw new InvalidOperationException(
                $"Pagamento em status {Status} não aceita novas alterações.");
    }
}
