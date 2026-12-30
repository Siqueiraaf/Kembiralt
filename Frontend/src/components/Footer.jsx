export default function Footer() {
    return (
        <footer className="container footer">
            <p className="footer-tagline">Do registro à opinião real do cliente.</p>

            <div className="footer-brand">
                <div className="speech-bubble speech-bubble--md">
                    <span>Kem<span className="logo-highlight">bi</span>ralt</span>
                </div>
            </div>

            <div className="contact-pill">
                <a href="mailto:kembiralt@gmail.com" className="contact-item">
                    kembiralt@gmail.com
                </a>
            </div>

            <div className="work-with-us">
                <span className="work-label">Trabalhe conosco</span>
                <a href="mailto:rh.kembiralt@gmail.com" className="work-email">
                    rh.kembiralt@gmail.com
                </a>
            </div>
        </footer>
    );
}