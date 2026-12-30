# Kembiralt — Plataforma de serviços de experiência do cliente

Aplicação full stack para contratação de pacotes de serviços de experiência
do cliente (CX), com checkout e pagamento via Pix. O usuário conhece os
serviços, compara os pacotes, pode usar um chatbot consultivo para receber
uma recomendação e contrata informando os dados da empresa.

Projeto desenvolvido para o desafio técnico de Desenvolvedor Full Stack
Júnior da Juntos Se Faz.

## Tecnologias

- **Frontend:** React + Vite (JavaScript), CSS próprio, tema claro/escuro
- **Backend:** ASP.NET Core (.NET 10), arquitetura em camadas
  (Api / Application / Domain / Infrastructure)
- **Banco de dados:** SQLite com Entity Framework Core
- **Documentação da API:** Swagger/OpenAPI
- **Pagamento:** adapter Pagsmile (sandbox) atrás de uma interface de
  gateway, com simulação identificada como padrão (ver seção Pagamento)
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

1. A página lista os pacotes vindos de `GET /api/pacotes`.
2. O usuário escolhe um pacote (ou chega pela recomendação do chatbot)
   e preenche o checkout: empresa, responsável, e-mail, CNPJ e telefone.
3. O frontend envia apenas o `pacoteId` e os dados da empresa, com um
   header `Idempotency-Key`. **Nenhum preço é enviado pelo cliente.**
4. O backend valida os dados (incluindo CNPJ numérico e alfanumérico),
   busca o preço no banco, grava a contratação e o pagamento e chama o
   gateway.
5. A tela do Pix mostra o código de pagamento e consulta o status a cada
   5 segundos até um estado final: paga, cancelada ou falhou.

Regras importantes:

- **Preço mora no backend:** os valores dos pacotes ficam no banco, em
  centavos. O frontend só exibe o que a API retorna.
- **Idempotência:** repetir a mesma requisição com a mesma
  `Idempotency-Key` retorna a contratação existente, sem duplicar.
- **Estados finais protegidos:** uma contratação paga não pode ser
  cancelada nem alterada; a tentativa retorna `409 Conflict`.
- **Controllers finos:** sem try/catch nos controllers; regras e erros de
  negócio ficam na camada de aplicação, com um middleware global
  traduzindo exceções para `400`, `404` e `409`.

## API

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/pacotes` | Lista os pacotes com preço do banco |
| POST | `/api/contratacoes` | Cria a contratação e inicia o Pix (header `Idempotency-Key` obrigatório) |
| GET | `/api/contratacoes/{id}` | Consulta contratação e status do pagamento |
| POST | `/api/contratacoes/{id}/cancelar` | Cancela uma contratação aguardando pagamento |
| POST | `/api/contratacoes/{id}/simular-pagamento` | Simula aprovação/recusa (somente em modo simulação) |

## Pagamento

O pagamento fica atrás da interface `IGatewayPagamento`, com duas
implementações:

- **`MockGatewayPagamento` (padrão):** simulação claramente identificada.
  Gera um código `SIMULADO-PIX-{id}`, a tela avisa que é ambiente de
  teste e os botões de simular aprovação/recusa permitem exercitar os
  estados finais.
- **`PagsmileGatewayPagamento`:** adapter para a sandbox da Pagsmile
  (`POST /trade/pay`, Pix, autenticação Basic), selecionado por variável
  de ambiente.

**Limitação atual:** não tive acesso a credenciais sandbox da Pagsmile
durante o desafio, então o adapter não foi exercitado contra a sandbox e
a confirmação de status via consulta/webhook ainda não foi implementada.
Por isso o padrão é a simulação identificada. Com
`PAYMENT_GATEWAY=pagsmile` e as credenciais no ambiente, a criação do Pix
passa a usar a sandbox sem mudança de código; sem credenciais, a API se
recusa a subir nesse modo, em vez de fingir um pagamento real.

### Variáveis de ambiente

Documentadas em `.env.example` (raiz) e `Frontend/.env.example`:

| Variável | Descrição |
|---|---|
| `PAYMENT_GATEWAY` | `mock` (padrão) ou `pagsmile` |
| `PAGSMILE_BASE_URL` | URL da sandbox (padrão: `https://gateway-test.pagsmile.com`) |
| `PAGSMILE_APP_ID` | Credencial da sandbox (somente no backend) |
| `PAGSMILE_SECURITY_KEY` | Credencial da sandbox (somente no backend) |
| `PAGSMILE_NOTIFY_URL` | URL de notificação opcional |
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
- Simulação de aprovação, recusa e cancelamento na tela do Pix
- Cancelamento de contratação já paga retornando `409`
- Chatbot recomendando pacote e abrindo o checkout com ele selecionado
- `PAYMENT_GATEWAY=pagsmile` sem credenciais recusando a subida da API
- Aplicação completa rodando via `docker compose up --build`, com
  contratação e simulação de aprovação feitas nos containers

## Uso de IA

Usei o Muse (Meta AI) e o Gemini como apoio durante o desafio: planejamento do
fluxo, discussão de arquitetura, exemplos de código e revisão dos meus erros.
Os arquivos de Docker (Dockerfiles e docker-compose.yml) foram gerados
com auxílio de IA a partir da estrutura do projeto e validados
executando a aplicação completa nos containers. O código foi escrito,
integrado e testado por mim no Visual Studio, em branches pequenas com
pull requests, e consigo explicar as decisões tomadas (camadas, preço
no backend, idempotência, estados do pagamento e a limitação do
gateway).
