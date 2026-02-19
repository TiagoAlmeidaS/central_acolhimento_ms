# Casos de Uso e Endpoints - central_acolhimento_ms

**Referência:** [SSD](../architecture/system-design-document.md) (Fase 1 – CRUD Membros/Convidados).

Este documento é a **fonte da verdade** dos contratos da API para integração (ex.: central_web). Inclui casos de uso, endpoints, request/response, enums e respostas de erro.

**Convenção JSON:** a API retorna propriedades em **PascalCase** (ex.: `Id`, `Nome`, `PerfilServico`). Os request bodies aceitam também PascalCase.

---

## Enums (mapeamento para JSON)

O backend envia e recebe **inteiros** nos JSON. Uso no Web: mapear para enum ou string.

| Enum | Valor (int) | Nome |
|------|-------------|------|
| **PerfilServico** | 0 | CasaAberta |
| | 1 | RedeOracao |
| | 2 | Coordenador |
| **StatusVida** | 0 | Novo |
| | 1 | Visitado |
| | 2 | FrequentaReuniao |
| | 3 | Consolidado |

---

## 1. Membros

| Caso de Uso | Handler | Descrição |
|-------------|---------|-----------|
| Criar Membro | `CriarMembroHandler` | Insere um novo membro da Rede de Cuidado (nome, whatsapp, bairro, perfil_servico, limite_acolhimento, user_id opcional). |
| Obter Membro | `ObterMembroHandler` | Retorna um membro por id. |
| Listar Membros | `ListarMembrosHandler` | Retorna a lista de membros; opcionalmente filtrada por `bairro` (query param). |
| Atualizar Membro | `AtualizarMembroHandler` | Atualiza nome, whatsapp, bairro, perfil_servico, limite_acolhimento e user_id. Retorna 404 se não existir. |

### Endpoints – Membros

| Método | Rota | Request body / Query | Resposta |
|--------|------|----------------------|----------|
| POST | `/api/membros` | Body: `CriarMembroRequest` | 201 + Membro |
| GET | `/api/membros/{id}` | — | 200 + Membro ou 404 |
| GET | `/api/membros` | Query opcional: `bairro` (string) | 200 + lista de Membro |
| PUT | `/api/membros/{id}` | Body: `AtualizarMembroRequest` | 200 + Membro ou 404 |

**Request (body):**

- `CriarMembroRequest`: `Nome` (string), `Whatsapp` (string), `Bairro` (string), `PerfilServico` (int, ver enums), `LimiteAcolhimento` (int), `UserId` (Guid? opcional).
- `AtualizarMembroRequest`: mesmos campos.

**Response (200/201) – Membro:**

```json
{
  "id": "uuid",
  "nome": "string",
  "whatsapp": "string",
  "bairro": "string",
  "perfilServico": 0,
  "limiteAcolhimento": 1,
  "userId": "uuid ou null"
}
```

**Erros:** 404 sem body quando recurso não existe (GET por id, PUT).

---

## 2. Contatos TCI (Convidados)

| Caso de Uso | Handler | Descrição |
|-------------|---------|-----------|
| Criar Contato TCI | `CriarContatoTciHandler` | Insere um novo convidado (nome, whatsapp, status_vida, responsavel_id opcional). Status padrão: Novo. |
| Obter Contato TCI | `ObterContatoTciHandler` | Retorna um contato por id. |
| Listar Contatos TCI | `ListarContatosTciHandler` | Retorna a lista de todos os contatos. |
| Atualizar Contato TCI | `AtualizarContatoTciHandler` | Atualiza nome, whatsapp, status_vida e responsavel_id. Retorna 404 se não existir. |
| Atribuir Responsável | `AtribuirResponsavelContatoHandler` | Atribui um membro como responsável pelo contato. **Regra de negócio:** falha se o membro já atingiu o `limite_acolhimento` (contagem de contatos com ResponsavelId = membroId). |

### Endpoints – Contatos TCI

| Método | Rota | Request body | Resposta |
|--------|------|--------------|----------|
| POST | `/api/contatos-tci` | `CriarContatoTciRequest` | 201 + ContatoTci |
| GET | `/api/contatos-tci/{id}` | — | 200 + ContatoTci ou 404 |
| GET | `/api/contatos-tci` | — | 200 + lista de ContatoTci |
| PUT | `/api/contatos-tci/{id}` | `AtualizarContatoTciRequest` | 200 + ContatoTci ou 404 |
| POST | `/api/contatos-tci/{contatoId}/atribuir-responsavel/{membroId}` | — | 200 + ContatoTci ou 400 (mensagem de erro) |

**Request (body):**

- `CriarContatoTciRequest`: `Nome` (string), `Whatsapp` (string), `StatusVida` (int, ver enums), `ResponsavelId` (Guid? opcional).
- `AtualizarContatoTciRequest`: mesmos campos.

**Response (200/201) – ContatoTci:**

```json
{
  "id": "uuid",
  "nome": "string",
  "whatsapp": "string",
  "statusVida": 0,
  "responsavelId": "uuid ou null"
}
```

**Erros:**

- GET `/api/contatos-tci/{id}` ou PUT `/api/contatos-tci/{id}`: 404 sem body quando não encontrado.
- POST `/api/contatos-tci/{contatoId}/atribuir-responsavel/{membroId}`: 400 com body `{ "mensagemErro": "string" }` quando contato não encontrado, membro não encontrado ou limite de acolhimento do membro atingido.

---

## 3. Testes Unitários

Os casos de uso são cobertos por **testes unitários** no projeto `CentralAcolhimento.Application.UnitTests`, com dados fake gerados pela biblioteca **Bogus** (Faker para .NET):

- **Membros:** `CriarMembroHandlerTests`, `ObterMembroHandlerTests`, `ListarMembrosHandlerTests` (incl. listar vazio e filtro por bairro), `AtualizarMembroHandlerTests`
- **Contatos TCI:** `CriarContatoTciHandlerTests`, `ObterContatoTciHandlerTests`, `ListarContatosTciHandlerTests` (incl. listar vazio), `AtualizarContatoTciHandlerTests`, `AtribuirResponsavelContatoHandlerTests` (incl. limite de acolhimento atingido)

Os repositórios são mockados (Moq); entidades e comandos utilizam `MembroFaker` e `ContatoTciFaker` (Bogus com locale pt_BR) para dados realistas.

Execução: `dotnet test` na raiz do repositório.
