import { useEffect, useState } from 'react';
import {
    cancelarContratacao,
    obterContratacao,
    simularPagamento,
} from '../services/api';

const STATUS_FINAIS = ['Paga', 'Cancelada', 'Falhou'];

function formatarValor(centavos) {
    return (centavos / 100).toLocaleString('pt-BR', {
        style: 'currency',
        currency: 'BRL',
    });
}

export default function PagamentoPix({ contratacaoInicial, onAtualizar }) {
    const [contratacao, setContratacao] = useState(contratacaoInicial);
    const [erro, setErro] = useState('');
    const [agindo, setAgindo] = useState(false);
    const [copiado, setCopiado] = useState(false);

    const finalizada = STATUS_FINAIS.includes(contratacao.status);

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
        await navigator.clipboard.writeText(contratacao.qrCode);
        setCopiado(true);
    }

    return (
        <section className="container checkout" id="pagamento">
            <h2 className="section-title serif-title">Pagamento via Pix</h2>
            <p className="section-subtitle">
                Pacote {contratacao.pacoteNome} — {formatarValor(contratacao.valorCentavos)}/mês
            </p>

            <div className="pix-box">
                {contratacao.status === 'AguardandoPagamento' && (
                    <>
                        <p className="pix-status">⏳ Aguardando pagamento…</p>
                        {contratacao.pagamentoSimulado && (
                            <p className="pix-aviso">
                                Ambiente de teste: código simulado, nenhum valor real é cobrado.
                            </p>
                        )}
                        <code className="pix-codigo">{contratacao.qrCode}</code>
                        <button className="btn-primary" type="button" onClick={copiarCodigo}>
                            {copiado ? 'Código copiado ✓' : 'Copiar código Pix'}
                        </button>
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