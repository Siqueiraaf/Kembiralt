export default function Hero() {
    return (
        <section className="container hero">
            <div className="hero-content">
                <h1 className="serif-title">
                    Descubra o que seus clientes realmente pensam.
                </h1>
                <p className="hero-subtitle">
                    Não basta saber sua nota. É preciso entender o motivo.<br />
                    Feedback real. Clientes reais. Decisões melhores.
                </p>
                <a href="#pacotes" className="btn-primary">Saiba mais</a>
            </div>

            <div className="hero-brand">
                <div className="speech-bubble speech-bubble--lg">
                    <span>Kem<span className="logo-highlight">bi</span>ralt</span>
                </div>
                <div className="brand-shadow"></div>
            </div>
        </section>
    );
}