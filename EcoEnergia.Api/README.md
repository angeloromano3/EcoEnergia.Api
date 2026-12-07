# Eco Energia API

API REST em ASP.NET Core (.NET 10) para monitoramento de consumo de energia — Desafio FIAP (tema ESG: eficiência energética).

## Tecnologias
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core + Oracle (migrations, code first)
- Docker
- xUnit

## Como rodar

### 1. Configurar o banco (cada um usa a PRÓPRIA conta Oracle FIAP)
No Visual Studio: botão direito no projeto **EcoEnergia.Api** → **Manage User Secrets** e cole, trocando pelo seu RM e senha:

```json
{
  "ConnectionStrings": {
    "OracleFIAP": "User Id=rmSEU_RM;Password=SUA_SENHA;Data Source=oracle.fiap.com.br:1521/ORCL"
  },
  "Jwt": {
    "Key": "uma-chave-bem-grande-com-pelo-menos-32-caracteres",
    "Issuer": "EcoEnergia.Api",
    "Audience": "EcoEnergia.Api"
  }
}
```

A `Jwt:Key` precisa ter **no mínimo 32 caracteres** (o valor pode ser qualquer um, cada um pode ter a sua). Sem a seção `Jwt` a API não inicia e mostra qual campo faltou.

A senha fica fora do projeto e nunca vai para o GitHub.

### 2. Criar as tabelas
Tools → NuGet Package Manager → Package Manager Console:

```
Update-Database
```

### 3. Rodar
- Perfil **Container (Dockerfile)** (Docker Desktop aberto): API em `http://localhost:8080/api`
- Perfil **http** (sem Docker): API em `http://localhost:5109/api`

Rodando o contêiner por fora do Visual Studio, passe a conexão por variável de ambiente:

```
docker run -p 8080:8080 -e ConnectionStrings__OracleFIAP="User Id=...;Password=...;Data Source=..." -e Jwt__Key="sua-chave-com-32-caracteres-ou-mais" -e Jwt__Issuer="EcoEnergia.Api" -e Jwt__Audience="EcoEnergia.Api" ecoenergia-api
```

## Insomnia
- A coleção oficial fica no card **INSOMNIA** do Trello (baixe o anexo e importe).
- `base_url` = `http://localhost:8080/api`
- Em Preferences → General → Request / Response, desmarque **Validate certificates**.
- Crie a requisição **Login** (`POST {{ _.base_url }}/auth/login`, Body JSON `{ "usuario": "admin", "senha": "Admin@123" }`).
- Nas requisições protegidas (POST, PUT, DELETE): aba **Auth → Bearer Token** → no campo TOKEN digite `response`, escolha **Response → Body Attribute**, requisição **Login** e filtro `$.token`. Assim o token é reenviado sozinho (rode o Login de novo quando expirar, 2 h).
- A variável antiga `senha_api` do Base Environment não é mais usada.

## Autenticação (JWT)
Só **login** (não existe cadastro/edição de usuário). Os **GET são abertos**; **POST, PUT e DELETE exigem token**.

| Método | Rota | Descrição |
|---|---|---|
| POST | /api/auth/login | Recebe `{ "usuario": "...", "senha": "..." }` e devolve `{ "token": "..." }` (401 se errado) |

Usuário de teste (criado pela migration `SeedAdmin`): **admin** / **Admin@123**. Rode `Update-Database` para criá-lo.

Chamada protegida: envie o cabeçalho `Authorization: Bearer <token>`. Sem token (ou token inválido/expirado) a resposta é **401**.

## Formato padrão de erro
Todo erro (400, 401, 403, 404, 409 e 500) volta como JSON `ProblemDetails`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Unidade não encontrada.",
  "status": 404,
  "traceId": "00-abc123..."
}
```
- **400 de validação** traz também o campo `errors` (lista de mensagens por campo).
- **500** nunca mostra stack trace nem mensagem interna: o detalhe fica só no log do servidor (use o `traceId` para achar).

## Endpoints

🔒 = exige token JWT.

### Unidades
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/unidades?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/unidades/{id} | Busca por id |
| POST | /api/unidades | Cria 🔒 |
| PUT | /api/unidades/{id} | Atualiza 🔒 |
| DELETE | /api/unidades/{id} | Remove 🔒 |

### Dispositivos
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/dispositivos?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/dispositivos/{id} | Busca por id |
| POST | /api/dispositivos | Cria (a unidade precisa existir) 🔒 |
| PUT | /api/dispositivos/{id} | Atualiza 🔒 |
| DELETE | /api/dispositivos/{id} | Remove 🔒 |

### Consumos
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/consumos?pagina=1&tamanho=10&dispositivoId=1 | Lista paginada (filtro por dispositivo opcional) |
| GET | /api/consumos/{id} | Busca por id |
| POST | /api/consumos | Registra consumo (calcula o custo e verifica a meta) 🔒 |

### Metas
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/metas?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/metas/{id} | Busca por id |
| POST | /api/metas | Cria (uma meta por unidade por mês/ano) 🔒 |
| PUT | /api/metas/{id} | Atualiza 🔒 |

### Alertas
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/alertas?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/alertas/{id} | Busca por id |
| PUT | /api/alertas/{id}/resolver | Marca o alerta como resolvido 🔒 |

### Indicadores
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/unidades/{id}/indicadores?mes=11&ano=2026 | Consumo total, meta, % usada, custo estimado e alertas pendentes do mês |

## Alerta automático (regra de negócio)
Ao registrar um consumo, a API:
1. Calcula o custo estimado (kWh × tarifa, configurada em `appsettings.json` em `Energia:TarifaKwh`).
2. Procura a meta da unidade do dispositivo no mês/ano da medição.
3. Soma o consumo no acumulado da meta.
4. Se o acumulado passar do limite, marca a meta como `ESTOURADA` e cria um alerta de severidade `ALTA` (se a unidade ainda não tiver alerta pendente).

Não há alerta cadastrado manualmente: ele nasce sozinho.

## Códigos de status
| Entidade | Campo | Valores |
|---|---|---|
| Unidade | Status | `A` = ativa |
| Dispositivo | Status | `O` = operando · `M` = em manutenção |
| Consumo | Processado | `S` = processado |
| Meta | Status | `EM_ANDAMENTO` = dentro do limite · `ESTOURADA` = passou do limite |
| Alerta | Resolucao | `P` = pendente · `R` = resolvido |
| Alerta | Severidade | `ALTA` (gerado pelo alerta automático) |
| Usuário | Ativo | `S` = ativo |

## Como contribuir
Veja o [CONTRIBUTING.md](CONTRIBUTING.md).