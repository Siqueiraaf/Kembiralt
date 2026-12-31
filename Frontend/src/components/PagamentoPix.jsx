import { useEffect, useState } from 'react';
import { QRCodeSVG } from 'qrcode.react';
import {
    cancelarContratacao,
    obterContratacao,
    simularPagamento,
} from '../services/api';

const STATUS_FINAIS = ['Paga', 'Cancelada', 'Falhou'];

const TITULOS = {
    Pix: 'Pagamento via Pix',
    Boleto: 'Pagamento via boleto',
    CartaoCredito: 'Pagamento com cartão de crédito',
    CartaoDebito: 'Pagamento com cartão de débito',
};

function formatarValor(centavos) {
    return (centavos / 100).toLocaleString('pt-BR', {
        style: 'currency',
        currency: 'BRL',
    });
}

function formatarData(iso) {
    return new Date(iso).toLocaleDateString('pt-BR', { timeZone: 'UTC' });
}

export default function PagamentoPix({ contratacaoInicial, onAtualizar }) {
    const [contratacao, setContratacao] = useState(contratacaoInicial);
    const [erro, setErro] = useState('');
    const [agindo, setAgindo] = useState(false);
    const [copiado, setCopiado] = useState(false);

    const finalizada = STATUS_FINAIS.includes(contratacao.status);
    const forma = contratacao.formaPagamento ?? 'Pix';
    const codigoCopiavel = forma === 'Boleto' ? contratacao.linhaDigitavel : contratacao.qrCode;
    const ehCartao = forma === 'CartaoCredito' || forma === 'CartaoDebito';

    useEffect(() => {
        if (finalizada) return undefined;

        const intervalo = setInterval(async () => {
            try {
                const atual = await obterContratacao(contratacao.id);
                setContratacao(atual);
                onAtualizar(atual);
            } catch {
                // mantém a tela e tenta de novo no próximo ciclo
            }
        }, 5000);

        return () => clearInterval(intervalo);
    }, [contratacao.id, finalizada, onAtualizar]);

    async function executar(acao) {
        setAgindo(true);
        setErro('');
        try {
            const atual = await acao();
            setContratacao(atual);
            onAtualizar(atual);
        } catch (e) {
            setErro(e.message);
        } finally {
            setAgindo(false);
        }
    }

    async function copiarCodigo() {
        await navigator.clipboard.writeText(codigoCopiavel);
        setCopiado(true);
    }

    return (
        <section className="container checkout" id="pagamento">
            <h2 className="section-title serif-title">{TITULOS[forma]}</h2>
            <p className="section-subtitle">
                Pacote {contratacao.pacoteNome} — {formatarValor(contratacao.valorCentavos)}/mês
            </p>

            <div className="pix-box">
                {contratacao.status === 'AguardandoPagamento' && (
                    <>
                        <p className="pix-status">⏳ Aguardando pagamento…</p>
                        {contratacao.pagamentoSimulado && (
                            <p className="pix-aviso">
                                Ambiente de teste: pagamento simulado, nenhum valor real é cobrado.
                            </p>
                        )}

                        {ehCartao ? (
                            <p className="pix-status">
                                Cartão final {contratacao.ultimosDigitosCartao}
                                {forma === 'CartaoCredito' && contratacao.parcelas > 1
                                    ? ` em ${contratacao.parcelas}x de ${formatarValor(contratacao.valorParcelaCentavos)} sem juros`
                                    : ''}
                                {' '}— aguardando confirmação.
                            </p>
                        ) : (
                            <>
                                {forma === 'Pix' && contratacao.qrCode && (
                                    <div className="pix-qrcode">
                                        <QRCodeSVG value={contratacao.qrCode} size={256} marginSize={4} />
                                    </div>
                                )}
                                <code className="pix-codigo">{codigoCopiavel}</code>
                                {forma === 'Boleto' && contratacao.vencimentoUtc && (
                                    <p className="pix-aviso">
                                        Vencimento: {formatarData(contratacao.vencimentoUtc)}
                                    </p>
                                )}
                                <button className="btn-primary" type="button" onClick={copiarCodigo}>
                                    {copiado
                                        ? 'Copiado ✓'
                                        : forma === 'Boleto'
                                            ? 'Copiar linha digitável'
                                            : 'Copiar código Pix'}
                                </button>
                            </>
                        )}

                        {contratacao.payUrl && (
                            <a className="pix-link" href={contratacao.payUrl} target="_blank" rel="noreferrer">
                                Abrir página de pagamento
                            </a>
                        )}
                    </>
                )}

                {contratacao.status === 'Paga' && (
                    <p className="pix-status">✅ Pagamento aprovado! Contratação ativa.</p>
                )}
                {contratacao.status === 'Cancelada' && (
                    <p className="pix-status">🚫 Contratação cancelada.</p>
                )}
                {contratacao.status === 'Falhou' && (
                    <p className="pix-status">❌ O pagamento falhou. Tente contratar novamente.</p>
                )}

                {erro && <p className="campo-erro">{erro}</p>}

                {!finalizada && (
                    <div className="pix-acoes">
                        {contratacao.pagamentoSimulado && (
                            <>
                                <button
                                    className="btn-contratar"
                                    type="button"
                                    disabled={agindo}
                                    onClick={() => executar(() => simularPagamento(contratacao.id, 'Aprovado'))}
                                >
                                    Simular aprovação
                                </button>
                                <button
                                    className="btn-contratar"
                                    type="button"
                                    disabled={agindo}
                                    onClick={() => executar(() => simularPagamento(contratacao.id, 'Recusado'))}
                                >
                                    Simular recusa
                                </button>
                            </>
                        )}
                        <button
                            className="btn-cancelar"
                            type="button"
                            disabled={agindo}
                            onClick={() => executar(() => cancelarContratacao(contratacao.id))}
                        >
                            Cancelar contratação
                        </button>
                    </div>
                )}
            </div>
        </section>
    );
}
