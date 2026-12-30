export default function Servicos() {
    return (
        <section className="container services" id="servicos">
            <h2 className="section-title serif-title">Nossos serviços</h2>
            <p className="section-subtitle">
                Sua empresa não precisa de mais avaliações genéricas. Precisa entender a
                experiência de quem realmente comprou, utilizou e conhece seus produtos ou serviços.
            </p>

            <div className="cards-grid">
                <article className="green-card service-card">
                    <h3 className="card-title">Pesquisa de satisfação (CSAT)</h3>
                    <div className="card-icon">
                        <svg viewBox="0 0 80 80" fill="none" stroke="#141414" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                            <rect x="16" y="14" width="48" height="54" rx="6" />
                            <path d="M28 14V10C28 8.9 28.9 8 30 8H50C51.1 8 52 8.9 52 10V14" />
                            <path d="M26 32L31 37L40 28" />
                            <line x1="46" y1="33" x2="56" y2="33" />
                            <path d="M26 48L31 53L40 44" />
                            <line x1="46" y1="49" x2="56" y2="49" />
                        </svg>
                    </div>
                    <p className="card-desc">Pesquisas após compras, entregas, atendimentos e utilização de serviços.</p>
                </article>

                <article className="green-card service-card">
                    <h3 className="card-title">Inteligência do cliente</h3>
                    <div className="card-icon">
                        <svg viewBox="0 0 80 80" fill="none" stroke="#141414" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                            <rect x="12" y="16" width="56" height="44" rx="6" />
                            <line x1="12" y1="26" x2="68" y2="26" />
                            <line x1="24" y1="50" x2="24" y2="42" />
                            <line x1="34" y1="50" x2="34" y2="34" />
                            <line x1="44" y1="50" x2="44" y2="38" />
                            <circle cx="55" cy="40" r="6" />
                            <line x1="59.5" y1="44.5" x2="64" y2="49" />
                        </svg>
                    </div>
                    <p className="card-desc">Relatórios com reclamações recorrentes, pontos positivos, problemas e oportunidades.</p>
                </article>

                <article className="green-card service-card">
                    <h3 className="card-title">Satisfação interna</h3>
                    <div className="card-icon">
                        <svg viewBox="0 0 80 80" fill="none" stroke="#141414" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                            <circle cx="28" cy="28" r="7" />
                            <path d="M16 52C16 44.3 21.4 39 28 39C34.6 39 40 44.3 40 52" />
                            <circle cx="52" cy="28" r="7" />
                            <path d="M40 52C40 44.3 45.4 39 52 39C58.6 39 64 44.3 64 52" />
                            <path d="M35 20L40 24L45 20" />
                        </svg>
                    </div>
                    <p className="card-desc">Avaliação de processos internos, departamentos, atendimento entre equipes e qualidade operacional.</p>
                </article>

                <article className="green-card service-card">
                    <h3 className="card-title">Consultoria de melhoria</h3>
                    <div className="card-icon">
                        <svg viewBox="0 0 80 80" fill="none" stroke="#141414" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                            <circle cx="38" cy="36" r="14" />
                            <path d="M38 14V18M38 54V58M16 36H20M56 36H60M22.5 20.5L25.5 23.5M50.5 48.5L53.5 51.5M53.5 20.5L50.5 23.5M25.5 48.5L22.5 51.5" />
                            <path d="M33 36L36.5 39.5L44 32" />
                        </svg>
                    </div>
                    <p className="card-desc">Identificação de problemas e recomendações para melhorar a experiência do cliente e os processos internos.</p>
                </article>

                <article className="green-card service-card">
                    <h3 className="card-title">Monitoramento da experiência do cliente (CX Monitoring)</h3>
                    <div className="card-icon">
                        <svg viewBox="0 0 80 80" fill="none" stroke="#141414" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                            <rect x="12" y="18" width="56" height="38" rx="5" />
                            <line x1="30" y1="64" x2="50" y2="64" />
                            <line x1="40" y1="56" x2="40" y2="64" />
                            <polyline points="18,42 29,42 34,28 42,48 48,35 62,35" />
                        </svg>
                    </div>
                    <p className="card-desc">Acompanhamento contínuo da experiência dos clientes, identificando mudanças na percepção sobre a empresa.</p>
                </article>

                <article className="green-card service-card">
                    <h3 className="card-title">Gestão de reclamações e recuperação de clientes (Customer Recovery)</h3>
                    <div className="card-icon">
                        <svg viewBox="0 0 80 80" fill="none" stroke="#141414" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                            <path d="M40 62C40 62 18 48 18 31C18 23.8 23.8 18 31 18C35.2 18 38.9 20 40 23C41.1 20 44.8 18 49 18C56.2 18 62 23.8 62 31C62 48 40 62 40 62Z" />
                            <path d="M33 36L38 41L48 31" />
                        </svg>
                    </div>
                    <p className="card-desc">Identificar clientes insatisfeitos, entender o motivo da insatisfação e ajudar a empresa a recuperar a confiança deles.</p>
                </article>
            </div>
        </section>
    );
}