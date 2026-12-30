import { useEffect, useState } from 'react';
import { buscarPacotes } from '../services/api';

function formatarPreco(centavos) {
    return (centavos / 100).toLocaleString('pt-BR', {
        style: 'currency',
        currency: 'BRL',
    });
}

export default function Pacotes({ onContratar, pacoteSelecionadoId }) {
    const [pacotes, setPacotes] = useState([]);
    const [carregando, setCarregando] = useState(true);
    const [erro, setErro] = useState('');

    useEffect(() => {
        let ativo = true;

        buscarPacotes()
            .then((dados) => {
                if (ativo) setPacotes(dados);
            })
            .catch((e) => {
                if (ativo) setErro(e.message);
            })
            .finally(() => {
                if (ativo) setCarregando(false);
            });

        return () => {
            ativo = false;
        };
    }, []);

    async function tentarDeNovo() {
        setCarregando(true);
        setErro('');
        try {
            setPacotes(await buscarPacotes());
        } catch (e) {
            setErro(e.message);
        } finally {
            setCarregando(false);
        }
    }

    return (
        <section className="container packages" id="pacotes">
            <h2 className="section-title serif-title">Nossos pacotes</h2>
            <p className="section-subtitle">
                Escolha entre nossos pacotes acessíveis e personalizáveis.
            </p>

            {carregando && <p className="status-msg">Carregando pacotes…</p>}

            {erro && (
                <div className="status-msg">
                    <p>{erro}</p>
                    <button className="btn-primary" onClick={tentarDeNovo}>
                        Tentar de novo
                    </button>
                </div>
            )}

            {!carregando && !erro && (
                <div className="cards-grid">
                    {pacotes.map((pacote) => (
                        <article className={`green-card package-card ${pacote.id === pacoteSelecionadoId ? 'package-card--selected' : ''}`}
                            key={pacote.id}>
                            <h3 className="card-title">{pacote.nome}</h3>
                            <p className="package-tier">{pacote.nivel}</p>
                            <p className="package-for">{pacote.descricao}</p>
                            <p className="package-price">
                                {formatarPreco(pacote.precoMensal)}
                                <span>/mês</span>
                            </p>
                            <ul className="package-list">
                                {pacote.itens.map((item) => (
                                    <li key={item}>{item}</li>
                                ))}
                            </ul>
                            <button
                                className="btn-contratar"
                                onClick={() => onContratar(pacote)}
                            >
                                {pacote.id === pacoteSelecionadoId
                                    ? 'Selecionado'
                                    : 'Contratar'}
                            </button>
                        </article>
                    ))}
                </div>
            )}
        </section>
    );
}