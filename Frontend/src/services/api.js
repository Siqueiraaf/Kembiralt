const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5080';

async function requisitar(caminho, opcoes = {}) {
    const resposta = await fetch(`${API_URL}${caminho}`, {
        headers: { 'Content-Type': 'application/json', ...opcoes.headers },
        ...opcoes,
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