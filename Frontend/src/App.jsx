import { useEffect, useState } from 'react';
import Header from './components/Header';
import Hero from './components/Hero';
import Servicos from './components/Servicos';
import Footer from './components/Footer';
import Pacotes from './components/Pacotes';

export default function App() {
    const [tema, setTema] = useState(
        () => localStorage.getItem('kembiralt-tema') || 'light'
    );
    const [pacoteSelecionado, setPacoteSelecionado] = useState(null);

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
                    onContratar={setPacoteSelecionado}
                    pacoteSelecionadoId={pacoteSelecionado?.id}
                />
            </main>
            <Footer />
        </>
    );
}