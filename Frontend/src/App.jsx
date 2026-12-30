import { useEffect, useState } from 'react';
import Header from './components/Header';
import Hero from './components/Hero';
import Servicos from './components/Servicos';
import Footer from './components/Footer';
import Pacotes from './components/Pacotes';
import Checkout from './components/Checkout';

export default function App() {
    const [tema, setTema] = useState(
        () => localStorage.getItem('kembiralt-tema') || 'light'
    );
    const [pacoteSelecionado, setPacoteSelecionado] = useState(null);
    const [contratacao, setContratacao] = useState(null);

    function selecionarPacote(pacote) {
        setPacoteSelecionado(pacote);
        setContratacao(null);
        setTimeout(() => {
            document.getElementById('checkout')?.scrollIntoView({ behavior: 'smooth' });
        }, 50);
    }

    useEffect(() => {
        document.documentElement.setAttribute('data-theme', tema);
        localStorage.setItem('kembiralt-tema', tema);
    }, [tema]);

    return (
        <>
            <Header
                tema={tema}
                onAlternarTema={() => setTema(tema === 'dark' ? 'light' : 'dark')}
            />

            <main>
                <Hero />
                <Servicos />
                <Pacotes
                    onContratar={selecionarPacote}
                    pacoteSelecionadoId={pacoteSelecionado?.id}
                />
                {pacoteSelecionado && !contratacao && (
                    <Checkout pacote={pacoteSelecionado} onCriada={setContratacao} />
                )}
                {contratacao && (
                    <section className="container">
                        <p className="status-msg">
                            Contratação {contratacao.id} criada — status {contratacao.status},
                            valor {(contratacao.valorCentavos / 100).toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' })}.
                        </p>
                    </section>
                )}
            </main>
            <Footer />
        </>
    );
}