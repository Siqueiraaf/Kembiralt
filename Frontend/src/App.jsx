import { useEffect, useState } from 'react';
import Header from './components/Header';
import Hero from './components/Hero';
import Servicos from './components/Servicos';
import Footer from './components/Footer';
import Pacotes from './components/Pacotes';
import Checkout from './components/Checkout';
import PagamentoPix from './components/PagamentoPix';
import Chatbot from './components/Chatbot';

export default function App() {
    const [tema, setTema] = useState(
        () => localStorage.getItem('kembiralt-tema') || 'light'
    );
    const [pacoteSelecionado, setPacoteSelecionado] = useState(null);
    const [checkoutAberto, setCheckoutAberto] = useState(false);
    const [contratacao, setContratacao] = useState(null);

    // Clicar no card só destaca: o cliente navega livre entre os pacotes.
    function selecionarPacote(pacote) {
        setPacoteSelecionado(pacote);
    }

    // Só o botão Contratar (ou o chatbot) abre o formulário.
    function contratarPacote(pacote) {
        setPacoteSelecionado(pacote);
        setContratacao(null);
        setCheckoutAberto(true);
        setTimeout(() => {
            document.getElementById('checkout')?.scrollIntoView({ behavior: 'smooth' });
        }, 50);
    }

    function trocarPacote() {
        setCheckoutAberto(false);
        setTimeout(() => {
            document.getElementById('pacotes')?.scrollIntoView({ behavior: 'smooth' });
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
                    onSelecionar={selecionarPacote}
                    onContratar={contratarPacote}
                    pacoteSelecionadoId={pacoteSelecionado?.id}
                />

                {checkoutAberto && pacoteSelecionado && !contratacao && (
                    <Checkout
                        pacote={pacoteSelecionado}
                        onCriada={setContratacao}
                        onTrocarPacote={trocarPacote}
                    />
                )}

                {contratacao && (
                    <PagamentoPix contratacaoInicial={contratacao} onAtualizar={setContratacao} />
                )}

            </main>
            <Footer />
            <Chatbot onContratar={contratarPacote} />
        </>
    );
}
