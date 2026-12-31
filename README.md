# Kembiralt — Plataforma de serviços de experiência do cliente

Aplicação full stack para contratação de pacotes de serviços de experiência
do cliente (CX), com checkout em duas etapas e pagamento via Pix, cartão
de crédito (em até 3x sem juros), cartão de débito ou boleto. O usuário
conhece os serviços, compara os pacotes, pode usar um chatbot consultivo
para receber uma recomendação e contrata informando os dados da empresa.

Projeto de portfólio de Rafael Siqueira, desenvolvedor full stack com
foco em .NET e React.

## Telas

![Cards dos pacotes](docs/screenshots/pacotes.png)

![Checkout em duas etapas](docs/screenshots/checkout.png)

![Pix com QR code](docs/screenshots/pix-qrcode.png)

## Tecnologias

- **Frontend:** React + Vite (JavaScript), CSS próprio, tema claro/escuro
- **Backend:** ASP.NET Core (.NET 10), arquitetura em camadas
  (Api / Application / Domain / Infrastructure)
- **Banco de dados:** SQLite com Entity Framework Core
- **Documentação da API:** Swagger/OpenAPI
- **Pagamento:** Pix, crédito em até 3x sem juros, débito e boleto atrás
  de uma interface de gateway, com adapter Asaas (sandbox) e
  simulação identificada como padrão (ver seção Pagamento)
- **Logs:** Serilog em JSON, com log de requisições e eventos de negócio
  sem dados sensíveis
- **Containers:** Docker e Docker Compose (API + frontend com nginx)

## Como rodar

### Com Docker (recomendado)

Pré-requisito: Docker Desktop instalado. Na raiz do repositório:

```bash
docker compose up --build
```

- Frontend: `http://localhost:5173`
- API e Swagger: `http://localhost:5080/swagger`

O banco SQLite fica num volume do Docker (`kembiralt-data`), então os
dados sobrevivem a `docker compose down`. O gateway roda em modo
simulação (`PAYMENT_GATEWAY=mock`), sem custo e sem pagamento real.
Pra parar: Ctrl+C e `docker compose down`.

### Sem Docker

Pré-requisitos: .NET 10 SDK e Node.js 20+.

#### Backend

Na raiz do repositório:

```bash
dotnet run --project Backend/Kembiralt/Kembiralt.Api
```

A API sobe em `http://localhost:5080` e a documentação interativa fica em
`http://localhost:5080/swagger`. O banco SQLite é criado automaticamente
na primeira execução, já com os três pacotes cadastrados.

#### Frontend

Em outro terminal:

```bash
cd Frontend
npm install
npm run dev
```

A aplicação abre em `http://localhost:5173`.

## Fluxo de contratação

1. A página lista os pacotes vindos de `GET /api/pacotes`. Clicar num
   card apenas o destaca para comparação; só o botão **Contratar** abre
   o formulário (o chatbot também abre, com o pacote recomendado).
2. Checkout em duas etapas: **1. Dados da empresa** (empresa,
   responsável, e-mail, CNPJ e telefone, com máscaras e validação antes
   de prosseguir) e **2. Pagamento** (forma de pagamento, dados do
   cartão quando for crédito/débito e parcelas no crédito).
3. O frontend envia apenas o `pacoteId`, os dados da empresa, a forma de
   pagamento e as parcelas, com um header `Idempotency-Key`.
   **Nenhum preço é enviado pelo cliente.**
4. O backend valida os dados (incluindo CNPJ numérico e alfanumérico e
   cartão pelo algoritmo de Luhn), busca o preço no banco, calcula o
   valor da parcela, grava a contratação e o pagamento e chama o gateway.
5. A tela de status mostra as instruções da forma escolhida (código Pix,
   linha digitável do boleto com vencimento ou cartão final) e consulta
   o status a cada 5 segundos até um estado final: paga, cancelada ou
   falhou.

Regras importantes:

- **Preço mora no backend:** os valores dos pacotes ficam no banco, em
  centavos. O frontend só exibe o que a API retorna.
- **Idempotência:** repetir a mesma requisição com a mesma
  `Idempotency-Key` retorna a contratação existente, sem duplicar.
- **Estados finais protegidos:** uma contratação paga não pode ser
  cancelada nem alterada; a tentativa retorna `409 Conflict`.
- **Cartão sem dados sensíveis:** número completo e CVV nunca são
  gravados, retornados ou logados; só os 4 últimos dígitos.
- **Parcelamento validado no backend:** 1 a 3 parcelas sem juros, só no
  cartão de crédito; pedir parcelamento em outra forma retorna `400`.
- **Controllers finos:** sem try/catch nos controllers; regras e erros de
  negócio ficam na camada de aplicação, com um middleware global
  traduzindo exceções para `400`, `404` e `409`.

## API

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/pacotes` | Lista os pacotes com preço do banco |
| POST | `/api/contratacoes` | Cria a contratação e inicia o pagamento na forma escolhida (header `Idempotency-Key` obrigatório) |
| GET | `/api/contratacoes/{id}` | Consulta contratação e status do pagamento |
| POST | `/api/contratacoes/{id}/cancelar` | Cancela uma contratação aguardando pagamento |
| POST | `/api/contratacoes/{id}/simular-pagamento` | Simula aprovação/recusa (somente em modo simulação) |

## Pagamento

O pagamento fica atrás da interface `IGatewayPagamento`, com duas
implementações:

- **`MockGatewayPagamento` (padrão):** simulação claramente identificada
  das quatro formas: código `SIMULADO-PIX-{id}`, linha digitável
  `SIMULADO-BOLETO-{id}` com vencimento em 3 dias e transação simulada
  de cartão. A tela avisa que é ambiente de teste e os botões de simular
  aprovação/recusa permitem exercitar os estados finais.
- **`AsaasGatewayPagamento`:** adapter para a API do Asaas, selecionado
  por variável de ambiente. Ele cria o cliente e a cobrança no gateway:
  Pix com QR Code dinâmico (`payload` de
  `GET /payments/{id}/pixQrCode`), boleto com linha digitável e cartão
  de crédito em até 3x (`installmentCount` + `totalValue`), com o cartão
  aprovado na hora já marcando a contratação como paga. Cartão de débito
  não é aceito diretamente pela API do Asaas, então com esse gateway ele
  retorna erro claro, em vez de fingir suporte; no mock, débito continua
  funcionando para demonstração.

**Limitação atual:** o adapter foi implementado contra a documentação da
sandbox do Asaas, mas ainda não foi exercitado com uma chave sandbox, e
a confirmação de status de Pix/boleto via webhook ainda não foi
implementada. Por isso o padrão é a simulação identificada. Com
`PAYMENT_GATEWAY=asaas` e `ASAAS_API_KEY` no ambiente, as cobranças
passam a usar a sandbox sem mudança de código; sem a chave, a API se
recusa a subir nesse modo, em vez de fingir um pagamento real.

### Variáveis de ambiente

Documentadas em `.env.example` (raiz) e `Frontend/.env.example`:

| Variável | Descrição |
|---|---|
| `PAYMENT_GATEWAY` | `mock` (padrão) ou `asaas` |
| `ASAAS_BASE_URL` | URL da API (padrão: sandbox `https://api-sandbox.asaas.com/v3`) |
| `ASAAS_API_KEY` | Chave da sandbox (somente no backend, nunca commitada) |
| `VITE_API_URL` | URL da API para o frontend (padrão: `http://localhost:5080`) |

Nenhum segredo fica no repositório nem é exposto ao navegador.

## Estrutura

```text
docker-compose.yml          Sobe API e frontend em containers
Backend/Kembiralt/
  Dockerfile                Imagem da API (.NET 10)
  Kembiralt.Api/            Controllers, Swagger, middleware de erros
  Kembiralt.Application/    DTOs, serviços, validações, interfaces
  Kembiralt.Domain/         Entidades e enums (regras de estado)
  Kembiralt.Infrastructure/ EF Core/SQLite, repositórios, gateways
Frontend/
  Dockerfile                Build do React servido com nginx
  src/components/           Header, Hero, Servicos, Pacotes, Checkout,
                            PagamentoPix, Chatbot, Footer
  src/services/api.js       Chamadas à API centralizadas
```

## Testes realizados

Testes manuais executados durante o desenvolvimento:

- Listagem de pacotes com preços vindos do banco
- Criação de contratação com valor calculado no servidor
- Repetição com a mesma `Idempotency-Key` sem duplicar a contratação
- Simulação de aprovação, recusa e cancelamento na tela de status
- As quatro formas na tela: boleto com linha digitável, vencimento e
  botão copiar; débito cancelado e aprovado; crédito aprovado; Pix
  aprovado na regressão
- Crédito em 3x sem juros com valor da parcela calculado pelo backend
- Cancelamento de contratação já paga retornando `409`
- Navegação entre os cards sem abrir o formulário, checkout em duas
  etapas com voltar preservando os dados e máscaras dos campos
- Logs estruturados em JSON no console da API, sem dados sensíveis
- Chatbot recomendando pacote e abrindo o checkout com ele selecionado
- `PAYMENT_GATEWAY=pagsmile` sem credenciais recusando a subida da API
  (gateway anterior, depois substituído pelo adapter Asaas)
- Aplicação completa rodando via `docker compose up --build`, com
  contratação e simulação de aprovação feitas nos containers
- QR code do Pix desenhado na tela e lido pela câmera do celular
  (conteúdo simulado, não é um Pix pagável)

## Uso de IA

Usei IA (Muse, da Meta e Gemini, do Google) como apoio durante o desenvolvimento: para
discutir o fluxo da aplicação, revisar decisões de arquitetura, tirar
dúvidas de sintaxe e resolver erros que apareceram nos testes. A maior
parte do código eu escrevi e testei no Visual Studio, passo a passo, em
branches pequenas com pull requests.

Algumas partes foram geradas prontas com auxílio de IA, a meu pedido, e
depois revisadas, integradas e testadas por mim:

- os arquivos de Docker (`docker-compose.yml`, os dois `Dockerfile` e os
  `.dockerignore`);
- as alterações de logs estruturados no `ContratacaoService.cs`
  (eventos via `ILogger`, sem dados sensíveis);
- o backend e o frontend das formas de pagamento (Pix, crédito, débito
  e boleto) e do parcelamento em até 3x;
- a melhoria de UX dos cards e do checkout em duas etapas
  (`Pacotes.jsx`, `App.jsx`, `Checkout.jsx`) e a organização do
  `index.css`;
- as descrições das rotas no Swagger e um ajuste no `Checkout.jsx`
  (chave de idempotência como estado);
- a exibição do QR code do Pix na tela de pagamento
  (`PagamentoPix.jsx`, com a biblioteca `qrcode.react`), desenhando o
  código retornado pelo backend;
- a collection do Postman em `docs/postman` (formato YAML v3);
- o adapter do Asaas (`AsaasGatewayPagamento.cs`) e os campos de CEP e
  número do endereço do titular no checkout de crédito;
- a revisão deste README;
- o favicon, a partir da identidade visual do projeto.

Nenhuma credencial ou dado real foi usado no projeto. O pagamento roda
em simulação identificada por padrão; o adapter do Asaas está pronto
para a sandbox, aguardando o teste com uma chave sandbox. Consigo
explicar as decisões tomadas: camadas, preço no backend, idempotência,
estados do pagamento e as limitações do gateway (débito e webhook).

## Autor

**Rafael Siqueira** — desenvolvedor full stack (.NET/C# e React).
[GitHub](https://github.com/Siqueiraaf) ·
[LinkedIn](https://www.linkedin.com/in/rafael-siqueira-developer)
