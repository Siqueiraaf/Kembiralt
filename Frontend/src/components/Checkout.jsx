import { useRef, useState } from 'react';
import { criarContratacao } from '../services/api';

const FORM_INICIAL = {
    empresa: '',
    nomeResponsavel: '',
    email: '',
    cnpj: '',
    telefone: '',
};

function validar(form) {
    const erros = {};

    if (form.empresa.trim().length < 2)
        erros.empresa = 'Informe o nome da empresa.';
    if (form.nomeResponsavel.trim().length < 2)
        erros.nomeResponsavel = 'Informe o nome do responsável.';
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email.trim()))
        erros.email = 'Informe um e-mail válido.';

    const cnpj = form.cnpj.replace(/[^a-zA-Z0-9]/g, '');
    if (cnpj.length !== 14)
        erros.cnpj = 'CNPJ deve ter 14 caracteres (números e letras).';

    const telefone = form.telefone.replace(/\D/g, '');
    if (telefone.length < 10 || telefone.length > 11)
        erros.telefone = 'Informe DDD + número (10 ou 11 dígitos).';

    return erros;
}

export default function Checkout({ pacote, onCriada }) {
    const [form, setForm] = useState(FORM_INICIAL);
    const [erros, setErros] = useState({});
    const [enviando, setEnviando] = useState(false);
    const [erroEnvio, setErroEnvio] = useState('');
    const chaveRef = useRef(null);

    function alterar(campo, valor) {
        setForm((atual) => ({ ...atual, [campo]: valor }));
        chaveRef.current = null;
    }

    async function enviar(evento) {
        evento.preventDefault();

        const errosValidacao = validar(form);
        setErros(errosValidacao);
        if (Object.keys(errosValidacao).length > 0) return;

        if (!chaveRef.current) chaveRef.current = crypto.randomUUID();

        setEnviando(true);
        setErroEnvio('');
        try {
            const contratacao = await criarContratacao(
                { pacoteId: pacote.id, ...form },
                chaveRef.current
            );
            onCriada(contratacao);
        } catch (e) {
            setErroEnvio(e.message);
        } finally {
            setEnviando(false);
        }
    }

    const campos = [
        { nome: 'empresa', rotulo: 'Empresa', tipo: 'text', auto: 'organization' },
        { nome: 'nomeResponsavel', rotulo: 'Nome do responsável', tipo: 'text', auto: 'name' },
        { nome: 'email', rotulo: 'E-mail', tipo: 'email', auto: 'email' },
        { nome: 'cnpj', rotulo: 'CNPJ', tipo: 'text', auto: 'off' },
        { nome: 'telefone', rotulo: 'Telefone / WhatsApp', tipo: 'tel', auto: 'tel' },
    ];

    return (
        <section className="container checkout" id="checkout">
            <h2 className="section-title serif-title">Contratar {pacote.nome}</h2>
            <p className="section-subtitle">
                Preencha os dados da empresa para gerar o pagamento via Pix.
            </p>

            <form className="checkout-form" onSubmit={enviar} noValidate>
                {campos.map((campo) => (
                    <div className="campo" key={campo.nome}>
                        <label htmlFor={campo.nome}>{campo.rotulo}</label>
                        <input
                            id={campo.nome}
                            type={campo.tipo}
                            autoComplete={campo.auto}
                            value={form[campo.nome]}
                            onChange={(e) => alterar(campo.nome, e.target.value)}
                            aria-invalid={Boolean(erros[campo.nome])}
                        />
                        {erros[campo.nome] && (
                            <span className="campo-erro">{erros[campo.nome]}</span>
                        )}
                    </div>
                ))}

                {erroEnvio && <p className="campo-erro">{erroEnvio}</p>}

                <button className="btn-primary" type="submit" disabled={enviando}>
                    {enviando ? 'Gerando pagamento…' : 'Gerar pagamento Pix'}
                </button>
            </form>
        </section>
    );
}