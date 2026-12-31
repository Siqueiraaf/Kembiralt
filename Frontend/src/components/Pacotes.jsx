import { useEffect, useState } from 'react';
import { buscarPacotes } from '../services/api';

function formatarPreco(centavos) {
    return (centavos / 100).toLocaleString('pt-BR', {
        style: 'currency',
        currency: 'BRL',
    });
}

export default function Pacotes({ onSelecionar, onContratar, pacoteSelecionadoId }) {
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
                Clique em um pacote para comparar. Quando decidir, clique em
                Contratar para preencher seus dados.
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
                        <article
                            className={`green-card package-card ${pacote.id === pacoteSelecionadoId ? 'package-card--selected' : ''}`}
                            key={pacote.id}
                            onClick={() => onSelecionar(pacote)}
                            onKeyDown={(e) => {
                                if (e.key === 'Enter' || e.key === ' ') {
                                    e.preventDefault();
                                    onSelecionar(pacote);
                                }
                            }}
                            tabIndex={0}
                            role="button"
                            aria-pressed={pacote.id === pacoteSelecionadoId}
                            aria-label={`Selecionar pacote ${pacote.nome}`}
                        >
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
                                onClick={(e) => {
                                    e.stopPropagation();
                                    onContratar(pacote);
                                }}
                            >
                                Contratar
                            </button>
                        </article>
                    ))}
                </div>
            )}
        </section>
    );
}
