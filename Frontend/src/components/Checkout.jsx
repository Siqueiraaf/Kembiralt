import { useState } from 'react';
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
    cepCartao: '',
    numeroEndereco: '',
    parcelas: '1',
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

    if (form.formaPagamento === 'CartaoCredito') {
        const cep = form.cepCartao.replace(/\D/g, '');
        if (cep.length !== 8)
            erros.cepCartao = 'Informe o CEP do titular (8 dígitos).';
        if (form.numeroEndereco.trim().length < 1)
            erros.numeroEndereco = 'Informe o número do endereço do titular.';
    }

    return erros;
}

export default function Checkout({ pacote, onCriada, onTrocarPacote }) {
    const [form, setForm] = useState(FORM_INICIAL);
    const [erros, setErros] = useState({});
    const [enviando, setEnviando] = useState(false);
    const [etapa, setEtapa] = useState(1);
    const [erroEnvio, setErroEnvio] = useState('');
    const [chaveIdempotencia, setChaveIdempotencia] = useState(null);

    function mascarar(campo, valor) {
        if (campo === 'cnpj') {
            const v = valor.replace(/[^a-zA-Z0-9]/g, '').toUpperCase().slice(0, 14);
            return v
                .replace(/^(\w{2})(\w)/, '$1.$2')
                .replace(/^(\w{2}\.\w{3})(\w)/, '$1.$2')
                .replace(/^(\w{2}\.\w{3}\.\w{3})(\w)/, '$1/$2')
                .replace(/^(\w{2}\.\w{3}\.\w{3}\/\w{4})(\w)/, '$1-$2');
        }
        if (campo === 'telefone') {
            const v = valor.replace(/\D/g, '').slice(0, 11);
            if (v.length > 6) return `(${v.slice(0, 2)}) ${v.slice(2, -4)}-${v.slice(-4)}`;
            if (v.length > 2) return `(${v.slice(0, 2)}) ${v.slice(2)}`;
            return v;
        }
        if (campo === 'numeroCartao') {
            return valor.replace(/\D/g, '').slice(0, 19).replace(/(\d{4})(?=\d)/g, '$1 ');
        }
        if (campo === 'validadeCartao') {
            const v = valor.replace(/\D/g, '').slice(0, 4);
            return v.length > 2 ? `${v.slice(0, 2)}/${v.slice(2)}` : v;
        }
        if (campo === 'cvv') return valor.replace(/\D/g, '').slice(0, 4);
        if (campo === 'cepCartao') {
            const v = valor.replace(/\D/g, '').slice(0, 8);
            return v.length > 5 ? `${v.slice(0, 5)}-${v.slice(5)}` : v;
        }
        return valor;
    }

    function alterar(campo, valor) {
        setForm((atual) => ({ ...atual, [campo]: mascarar(campo, valor) }));
        setErros((atual) => ({ ...atual, [campo]: undefined }));
        setChaveIdempotencia(null);
    }

    function prosseguir() {
        const errosValidacao = validar(form);
        const errosEmpresa = {};
        for (const campo of ['empresa', 'nomeResponsavel', 'email', 'cnpj', 'telefone']) {
            if (errosValidacao[campo]) errosEmpresa[campo] = errosValidacao[campo];
        }
        setErros(errosEmpresa);
        if (Object.keys(errosEmpresa).length > 0) return;
        setEtapa(2);
    }

    async function enviar(evento) {
        evento.preventDefault();

        const errosValidacao = validar(form);
        setErros(errosValidacao);
        if (Object.keys(errosValidacao).length > 0) return;

        const chaveAtual = chaveIdempotencia ?? crypto.randomUUID();
        setChaveIdempotencia(chaveAtual);

        const dados = {
            pacoteId: pacote.id,
            empresa: form.empresa,
            nomeResponsavel: form.nomeResponsavel,
            email: form.email,
            cnpj: form.cnpj,
            telefone: form.telefone,
            formaPagamento: form.formaPagamento,
        };

        dados.parcelas = form.formaPagamento === 'CartaoCredito'
            ? Number(form.parcelas)
            : 1;

        if (ehCartao(form.formaPagamento)) {
            dados.cartao = {
                numero: form.numeroCartao,
                nomeTitular: form.nomeTitular,
                validade: form.validadeCartao,
                cvv: form.cvv,
                cep: form.cepCartao,
                numeroEndereco: form.numeroEndereco,
            };
        }

        setEnviando(true);
        setErroEnvio('');
        try {
            const contratacao = await criarContratacao(dados, chaveAtual);
            onCriada(contratacao);
        } catch (e) {
            setErroEnvio(e.message);
        } finally {
            setEnviando(false);
        }
    }

    const campos = [
        { nome: 'empresa', rotulo: 'Empresa', tipo: 'text', auto: 'organization', exemplo: 'Clínica Exemplo LTDA' },
        { nome: 'nomeResponsavel', rotulo: 'Nome do responsável', tipo: 'text', auto: 'name', exemplo: 'Maria Silva' },
        { nome: 'email', rotulo: 'E-mail', tipo: 'email', auto: 'email', exemplo: 'maria@clinicaexemplo.com.br' },
        { nome: 'cnpj', rotulo: 'CNPJ', tipo: 'text', auto: 'off', exemplo: '11.222.333/0001-81' },
        { nome: 'telefone', rotulo: 'Telefone / WhatsApp', tipo: 'tel', auto: 'tel', exemplo: '(21) 99999-8888' },
    ];

    const camposCartao = [
        { nome: 'numeroCartao', rotulo: 'Número do cartão', tipo: 'text', auto: 'cc-number', modo: 'numeric', exemplo: '4242 4242 4242 4242' },
        { nome: 'nomeTitular', rotulo: 'Nome impresso no cartão', tipo: 'text', auto: 'cc-name', exemplo: 'MARIA SILVA' },
        { nome: 'validadeCartao', rotulo: 'Validade (MM/AA)', tipo: 'text', auto: 'cc-exp', modo: 'numeric', exemplo: '12/30' },
        { nome: 'cvv', rotulo: 'CVV', tipo: 'text', auto: 'cc-csc', modo: 'numeric', exemplo: '123' },
    ];

    const camposEnderecoCartao = [
        { nome: 'cepCartao', rotulo: 'CEP do titular', tipo: 'text', auto: 'postal-code', modo: 'numeric', exemplo: '20040-020' },
        { nome: 'numeroEndereco', rotulo: 'Número do endereço', tipo: 'text', auto: 'off', exemplo: '100' },
    ];

    function formatarPreco(centavos) {
        return (centavos / 100).toLocaleString('pt-BR', {
            style: 'currency',
            currency: 'BRL',
        });
    }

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
                    placeholder={campo.exemplo}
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
                <div className="checkout-resumo">
                    <div>
                        <strong>{pacote.nome}</strong>
                        <span>
                            {formatarPreco(pacote.precoMensal)}/mês
                            {form.formaPagamento === 'CartaoCredito' && Number(form.parcelas) > 1
                                ? ` em ${form.parcelas}x de ${formatarPreco(Math.ceil(pacote.precoMensal / Number(form.parcelas)))} sem juros`
                                : ''}
                        </span>
                    </div>
                    <button type="button" className="btn-trocar-pacote" onClick={onTrocarPacote}>
                        Trocar pacote
                    </button>
                </div>

                <p className="checkout-etapa">Etapa {etapa} de 2</p>

                {etapa === 1 && (
                    <>
                        <h3 className="checkout-secao">1. Dados da empresa</h3>
                        {campos.map(renderizarCampo)}
                        <button type="button" className="btn-primary" onClick={prosseguir}>
                            Prosseguir para pagamento
                        </button>
                    </>
                )}

                {etapa === 2 && (
                    <>
                <h3 className="checkout-secao">2. Pagamento</h3>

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
                {form.formaPagamento === 'CartaoCredito' && camposEnderecoCartao.map(renderizarCampo)}

                {form.formaPagamento === 'CartaoCredito' && (
                    <div className="campo">
                        <label htmlFor="parcelas">Parcelas</label>
                        <select
                            id="parcelas"
                            value={form.parcelas}
                            onChange={(e) => alterar('parcelas', e.target.value)}
                        >
                            {[1, 2, 3].map((n) => (
                                <option key={n} value={n}>
                                    {n}x de {formatarPreco(Math.ceil(pacote.precoMensal / n))} sem juros
                                </option>
                            ))}
                        </select>
                    </div>
                )}

                {erroEnvio && <p className="campo-erro">{erroEnvio}</p>}

                <div className="checkout-acoes">
                    <button type="button" className="btn-cancelar" onClick={() => setEtapa(1)}>
                        Voltar
                    </button>
                    <button className="btn-primary" type="submit" disabled={enviando}>
                        {enviando ? 'Gerando pagamento…' : rotuloBotao}
                    </button>
                </div>
                    </>
                )}
            </form>
        </section>
    );
}
