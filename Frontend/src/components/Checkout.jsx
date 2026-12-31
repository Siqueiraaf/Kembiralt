import { useRef, useState } from 'react';
import { criarContratacao } from '../services/api';

const FORM_INICIAL = {
    empresa: '',
    nomeResponsavel: '',
    email: '',
    cnpj: '',
    telefone: '',
    formaPagamento: 'Pix',
    numeroCartao: '',
    nomeTitular: '',
    validadeCartao: '',
    cvv: '',
};

const FORMAS = [
    { valor: 'Pix', rotulo: 'Pix' },
    { valor: 'CartaoCredito', rotulo: 'Cartão de crédito' },
    { valor: 'CartaoDebito', rotulo: 'Cartão de débito' },
    { valor: 'Boleto', rotulo: 'Boleto' },
];

function ehCartao(formaPagamento) {
    return formaPagamento === 'CartaoCredito' || formaPagamento === 'CartaoDebito';
}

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

    if (ehCartao(form.formaPagamento)) {
        const numero = form.numeroCartao.replace(/\D/g, '');
        if (numero.length < 13 || numero.length > 19)
            erros.numeroCartao = 'Informe o número do cartão.';
        if (form.nomeTitular.trim().length < 2)
            erros.nomeTitular = 'Informe o nome impresso no cartão.';
        if (!/^(0[1-9]|1[0-2])\/\d{2}$/.test(form.validadeCartao.trim()))
            erros.validadeCartao = 'Validade no formato MM/AA.';
        const cvv = form.cvv.replace(/\D/g, '');
        if (cvv.length < 3 || cvv.length > 4)
            erros.cvv = 'CVV com 3 ou 4 dígitos.';
    }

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

        const dados = {
            pacoteId: pacote.id,
            empresa: form.empresa,
            nomeResponsavel: form.nomeResponsavel,
            email: form.email,
            cnpj: form.cnpj,
            telefone: form.telefone,
            formaPagamento: form.formaPagamento,
        };

        if (ehCartao(form.formaPagamento)) {
            dados.cartao = {
                numero: form.numeroCartao,
                nomeTitular: form.nomeTitular,
                validade: form.validadeCartao,
                cvv: form.cvv,
            };
        }

        setEnviando(true);
        setErroEnvio('');
        try {
            const contratacao = await criarContratacao(dados, chaveRef.current);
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

    const camposCartao = [
        { nome: 'numeroCartao', rotulo: 'Número do cartão', tipo: 'text', auto: 'cc-number', modo: 'numeric' },
        { nome: 'nomeTitular', rotulo: 'Nome impresso no cartão', tipo: 'text', auto: 'cc-name' },
        { nome: 'validadeCartao', rotulo: 'Validade (MM/AA)', tipo: 'text', auto: 'cc-exp', modo: 'numeric' },
        { nome: 'cvv', rotulo: 'CVV', tipo: 'text', auto: 'cc-csc', modo: 'numeric' },
    ];

    const rotuloBotao = {
        Pix: 'Gerar pagamento Pix',
        Boleto: 'Gerar boleto',
        CartaoCredito: 'Pagar com cartão de crédito',
        CartaoDebito: 'Pagar com cartão de débito',
    }[form.formaPagamento];

    function renderizarCampo(campo) {
        return (
            <div className="campo" key={campo.nome}>
                <label htmlFor={campo.nome}>{campo.rotulo}</label>
                <input
                    id={campo.nome}
                    type={campo.tipo}
                    autoComplete={campo.auto}
                    inputMode={campo.modo}
                    value={form[campo.nome]}
                    onChange={(e) => alterar(campo.nome, e.target.value)}
                    aria-invalid={Boolean(erros[campo.nome])}
                />
                {erros[campo.nome] && (
                    <span className="campo-erro">{erros[campo.nome]}</span>
                )}
            </div>
        );
    }

    return (
        <section className="container checkout" id="checkout">
            <h2 className="section-title serif-title">Contratar {pacote.nome}</h2>
            <p className="section-subtitle">
                Preencha os dados da empresa e escolha como pagar.
            </p>

            <form className="checkout-form" onSubmit={enviar} noValidate>
                {campos.map(renderizarCampo)}

                <fieldset className="campo formas-pagamento">
                    <legend>Forma de pagamento</legend>
                    <div className="formas-opcoes">
                        {FORMAS.map((forma) => (
                            <label className="forma-opcao" key={forma.valor}>
                                <input
                                    type="radio"
                                    name="formaPagamento"
                                    value={forma.valor}
                                    checked={form.formaPagamento === forma.valor}
                                    onChange={(e) => alterar('formaPagamento', e.target.value)}
                                />
                                {forma.rotulo}
                            </label>
                        ))}
                    </div>
                </fieldset>

                {ehCartao(form.formaPagamento) && camposCartao.map(renderizarCampo)}

                {erroEnvio && <p className="campo-erro">{erroEnvio}</p>}

                <button className="btn-primary" type="submit" disabled={enviando}>
                    {enviando ? 'Gerando pagamento…' : rotuloBotao}
                </button>
            </form>
        </section>
    );
}
