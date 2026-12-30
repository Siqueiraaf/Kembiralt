import { useEffect, useRef, useState } from 'react';
import { buscarPacotes } from '../services/api';

const MENSAGEM_INICIAL =
    'Olá! Sou o consultor virtual da Kembiralt. Vamos entender o cenário da sua empresa para descobrir como ouvir melhor seus clientes e transformar feedback em fidelização.\n\nQual é o segmento da sua empresa?';

const OPCOES_SEGMENTO = [
    'Varejo / E-commerce',
    'Serviços / Consultoria',
    'Saúde / Clínicas',
    'Alimentação / Hospitalidade',
];

const OPCOES_FIDELIZACAO = [
    { label: 'Sim, aprofundar na fidelização', value: 'Sim, quero aprofundar na pesquisa para fidelização' },
    { label: 'Começar pelo diagnóstico', value: 'Quero começar por um diagnóstico inicial' },
    { label: 'Quero gestão completa (6 meses)', value: 'Quero aprofundar com acompanhamento contínuo' },
];

const OPCOES_OBJETIVO = [
    { label: 'Descobrir motivos de insatisfação', value: 'Descobrir motivos de insatisfação e melhorar processos' },
    { label: 'Aumentar recorrência e retenção', value: 'Aumentar fidelização e retenção de clientes' },
    { label: 'Ter dashboard e acompanhamento de 6 meses', value: 'Ter dashboard completo e acompanhamento contínuo por 6 meses' },
];

const ROTULOS_ETAPA = {
    segmento: 'Etapa 1 de 3 • Segmento',
    fidelizacao: 'Etapa 2 de 3 • Fidelização',
    objetivo: 'Etapa 3 de 3 • Objetivo',
    concluido: 'Diagnóstico pronto • Dúvidas',
};

function recomendarPacote({ segmento, aprofundar, objetivo }) {
    const texto = objetivo.toLowerCase();

    const querContinuo =
        texto.includes('6 meses') || texto.includes('contínuo') ||
        texto.includes('continuo') || texto.includes('terceirizar') ||
        texto.includes('360') || texto.includes('completo');

    const querFidelizar =
        aprofundar || texto.includes('fideliz') || texto.includes('reten') ||
        texto.includes('problema') || texto.includes('reclama') ||
        texto.includes('processo');

    if (querContinuo) {
        return {
            id: 3,
            nome: 'Digi-total 360° (Completo)',
            motivo: 'Ideal para terceirizar e aprofundar a fidelização com acompanhamento contínuo: reúne tudo do Solução mais monitoramento contínuo de CX, recuperação de clientes, pesquisas avançadas, dashboard personalizado, relatórios gerenciais e acompanhamento estratégico por 6 meses.',
        };
    }

    if (querFidelizar) {
        return {
            id: 2,
            nome: 'Solução (Intermediário)',
            motivo: 'Excelente para aprofundar na pesquisa do cliente e fortalecer a fidelização: inclui tudo do Base mais pesquisas personalizadas, segmentação de feedbacks, avaliação de processos, consultoria de melhoria, monitoramento periódico e gestão de reclamações.',
        };
    }

    return {
        id: 1,
        nome: 'Base (Entrada)',
        motivo: 'Ideal para começar com diagnóstico e satisfação: inclui pesquisa CSAT, análise básica da inteligência do cliente, avaliação inicial da satisfação interna, painel simplificado e relatório de recomendações.',
    };
}

function responderDuvida(texto) {
    const q = texto.toLowerCase();

    if (q.includes('base') || q.includes('entrada')) {
        return 'Pacote Base (Entrada): foco em diagnóstico e satisfação, com pesquisa CSAT, análise básica da inteligência do cliente, avaliação inicial da satisfação interna, painel simplificado e relatório de recomendações.';
    }
    if (q.includes('solução') || q.includes('solucao') || q.includes('intermedi')) {
        return 'Pacote Solução (Intermediário): inclui tudo do Base, além de pesquisas personalizadas, inteligência e segmentação dos feedbacks, avaliação dos processos e satisfação interna, consultoria, monitoramento periódico e gestão de reclamações.';
    }
    if (q.includes('digi-total') || q.includes('360') || q.includes('completo')) {
        return 'Pacote Digi-total 360° (Completo): inclui todos os serviços do Solução, monitoramento contínuo de CX, gestão completa de reclamações e recuperação de clientes, pesquisas avançadas, análise aprofundada, consultoria estratégica, dashboard completo, relatórios gerenciais e acompanhamento por 6 meses.';
    }
    if (q.includes('fideliz') || q.includes('reten') || q.includes('recorr')) {
        return 'Para fidelizar clientes, não basta medir a nota: é preciso entender o que gera confiança, onde surgem atritos e agir rápido nas reclamações. Os pacotes Solução e Digi-total 360° aprofundam essa jornada.';
    }
    if (q.includes('contato') || q.includes('email') || q.includes('e-mail') || q.includes('orçamento') || q.includes('orcamento')) {
        return 'Fale com a Kembiralt pelo e-mail kembiralt@gmail.com ou contrate direto aqui na página, nos pacotes acima.';
    }

    return 'Posso te ajudar a comparar os pacotes Base, Solução e Digi-total 360°, detalhar nossos serviços ou reiniciar o diagnóstico da sua empresa. O que você gostaria de saber?';
}

export default function Chatbot({ onContratar }) {
    const [aberto, setAberto] = useState(false);
    const [etapa, setEtapa] = useState('segmento');
    const [mensagens, setMensagens] = useState([
        { autor: 'bot', texto: MENSAGEM_INICIAL },
    ]);
    const [respostas, setRespostas] = useState({});
    const [recomendado, setRecomendado] = useState(null);
    const [entrada, setEntrada] = useState('');
    const mensagensRef = useRef(null);

    useEffect(() => {
        const el = mensagensRef.current;
        if (el) el.scrollTop = el.scrollHeight;
    }, [mensagens, aberto]);

    function adicionar(autor, texto) {
        setMensagens((atual) => [...atual, { autor, texto }]);
    }

    function reiniciar() {
        setEtapa('segmento');
        setRespostas({});
        setRecomendado(null);
        setMensagens([{ autor: 'bot', texto: MENSAGEM_INICIAL }]);
    }

    function responder(textoBruto) {
        const texto = textoBruto.trim();
        if (!texto) return;

        adicionar('user', texto);
        setEntrada('');

        setTimeout(() => {
            if (etapa === 'segmento') {
                setRespostas((r) => ({ ...r, segmento: texto }));
                setEtapa('fidelizacao');
                adicionar('bot',
                    `Perfeito, atuar no segmento de ${texto} traz desafios próprios na jornada do cliente.\n\nVocê quer aprofundar na pesquisa do cliente com foco em FIDELIZAÇÃO (entender o que faz o cliente voltar, reduzir perdas e recuperar insatisfeitos)?`);
                return;
            }

            if (etapa === 'fidelizacao') {
                const lower = texto.toLowerCase();
                const aprofundar =
                    lower.includes('sim') || lower.includes('fideliz') ||
                    lower.includes('aprofund') || lower.includes('continu') ||
                    lower.includes('6 meses') || lower.includes('completo');

                setRespostas((r) => ({ ...r, aprofundar }));
                setEtapa('objetivo');
                adicionar('bot',
                    (aprofundar
                        ? 'Ótima escolha! Aprofundar na fidelização ajuda a enxergar o que gera recompra e o que afasta clientes.'
                        : 'Entendido! Podemos estruturar uma leitura clara do que seus clientes pensam hoje.') +
                    '\n\nPara eu entender melhor o seu momento: o que você precisa resolver ou priorizar agora?');
                return;
            }

            if (etapa === 'objetivo') {
                const pacote = recomendarPacote({ ...respostas, objetivo: texto });
                setRecomendado(pacote);
                setEtapa('concluido');
                adicionar('bot',
                    `Entendi! Para uma empresa do segmento de ${respostas.segmento || 'seu segmento'}, com objetivo de "${texto}":\n\nPacote recomendado: ${pacote.nome}\n${pacote.motivo}\n\nVocê pode contratar direto pelo botão abaixo ou me perguntar mais sobre os pacotes.`);
                return;
            }

            adicionar('bot', responderDuvida(texto));
        }, 260);
    }

    async function contratarRecomendado() {
        try {
            const pacotes = await buscarPacotes();
            const pacote = pacotes.find((p) => p.id === recomendado.id);
            if (!pacote) throw new Error('Pacote não encontrado.');
            setAberto(false);
            onContratar(pacote);
        } catch {
            adicionar('bot', 'Não consegui falar com o servidor agora. Tente contratar pelos pacotes na página.');
        }
    }

    const opcoes =
        etapa === 'segmento'
            ? OPCOES_SEGMENTO.map((s) => ({ label: s, value: s }))
            : etapa === 'fidelizacao'
                ? OPCOES_FIDELIZACAO
                : etapa === 'objetivo'
                    ? OPCOES_OBJETIVO
                    : [
                        { label: 'Comparar pacotes', value: 'Quais são as diferenças entre Base, Solução e Digi-total 360°?' },
                        { label: 'Falar com a equipe', value: 'Como falar com a equipe ou pedir orçamento?' },
                    ];

    return (
        <div className="chatbot-wrapper">
            <button
                type="button"
                className="chatbot-fab"
                aria-label="Abrir chat com a Kembiralt"
                aria-expanded={aberto}
                title="Fale com a Kembiralt"
                onClick={() => setAberto((v) => !v)}
            >
                <span className="speech-bubble speech-bubble--sm chatbot-fab-bubble">
                    <span>Kem<span className="logo-highlight">bi</span>ralt</span>
                </span>
            </button>

            {aberto && (
                <aside className="chatbot-window" aria-label="Assistente consultivo Kembiralt">
                    <div className="chatbot-header">
                        <div className="chatbot-header-info">
                            <div className="speech-bubble speech-bubble--sm">
                                <span>Kem<span className="logo-highlight">bi</span>ralt</span>
                            </div>
                            <div>
                                <p className="chatbot-title">Consultor Kembiralt</p>
                                <span className="chatbot-status">{ROTULOS_ETAPA[etapa]}</span>
                            </div>
                        </div>
                        <div className="chatbot-header-actions">
                            <button type="button" className="chatbot-restart" title="Reiniciar conversa" aria-label="Reiniciar conversa" onClick={reiniciar}>↺</button>
                            <button type="button" className="chatbot-close" aria-label="Fechar chat" onClick={() => setAberto(false)}>&times;</button>
                        </div>
                    </div>

                    <div className="chatbot-messages" ref={mensagensRef}>
                        {mensagens.map((m, i) => (
                            <div key={i} className={`chat-msg chat-msg--${m.autor}`} style={{ whiteSpace: 'pre-line' }}>
                                {m.texto}
                            </div>
                        ))}
                    </div>

                    {etapa === 'concluido' && recomendado && (
                        <div className="chatbot-quick-replies">
                            <button type="button" className="quick-reply-btn" onClick={contratarRecomendado}>
                                Contratar pacote recomendado
                            </button>
                        </div>
                    )}

                    <div className="chatbot-quick-replies">
                        {opcoes.map((opcao) => (
                            <button key={opcao.label} type="button" className="quick-reply-btn" onClick={() => responder(opcao.value)}>
                                {opcao.label}
                            </button>
                        ))}
                        {etapa === 'concluido' && (
                            <button type="button" className="quick-reply-btn" onClick={reiniciar}>
                                Refazer diagnóstico
                            </button>
                        )}
                    </div>

                    <form
                        className="chatbot-form"
                        onSubmit={(e) => {
                            e.preventDefault();
                            responder(entrada);
                        }}
                    >
                        <input
                            type="text"
                            className="chatbot-input"
                            placeholder="Digite sua resposta..."
                            autoComplete="off"
                            value={entrada}
                            onChange={(e) => setEntrada(e.target.value)}
                        />
                        <button type="submit" className="chatbot-send">Enviar</button>
                    </form>
                </aside>
            )}
        </div>
    );
}