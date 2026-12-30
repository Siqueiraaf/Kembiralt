const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5080';

async function requisitar(caminho, opcoes = {}) {
    const { headers, ...resto } = opcoes;

    const resposta = await fetch(`${API_URL}${caminho}`, {
        ...resto,
        headers: { 'Content-Type': 'application/json', ...headers },
    });

    const dados = await resposta.json().catch(() => null);

    if (!resposta.ok) {
        throw new Error(dados?.erro || 'Não foi possível falar com o servidor.');
    }

    return dados;
}

export function buscarPacotes() {
    return requisitar('/api/pacotes');
}

export function criarContratacao(dados, chaveIdempotencia) {
    return requisitar('/api/contratacoes', {
        method: 'POST',
        headers: { 'Idempotency-Key': chaveIdempotencia },
        body: JSON.stringify(dados),
    });
}

export function obterContratacao(id) {
    return requisitar(`/api/contratacoes/${id}`);
}

export function cancelarContratacao(id) {
    return requisitar(`/api/contratacoes/${id}/cancelar`, { method: 'POST' });
}

export function simularPagamento(id, resultado) {
    return requisitar(`/api/contratacoes/${id}/simular-pagamento`, {
        method: 'POST',
        body: JSON.stringify({ resultado }),
    });
}