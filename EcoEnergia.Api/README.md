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
  }
}
```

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
docker run -p 8080:8080 -e ConnectionStrings__OracleFIAP="User Id=...;Password=...;Data Source=..." ecoenergia-api
```

## Insomnia
- A coleção oficial fica no card **INSOMNIA** do Trello (baixe o anexo e importe).
- `base_url` = `http://localhost:8080/api`
- Em Preferences → General → Request / Response, desmarque **Validate certificates**.

## Endpoints

### Unidades
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/unidades?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/unidades/{id} | Busca por id |
| POST | /api/unidades | Cria |
| PUT | /api/unidades/{id} | Atualiza |
| DELETE | /api/unidades/{id} | Remove |

### Dispositivos
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/dispositivos?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/dispositivos/{id} | Busca por id |
| POST | /api/dispositivos | Cria (a unidade precisa existir) |
| PUT | /api/dispositivos/{id} | Atualiza |
| DELETE | /api/dispositivos/{id} | Remove |

### Consumos
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/consumos?pagina=1&tamanho=10&dispositivoId=1 | Lista paginada (filtro por dispositivo opcional) |
| GET | /api/consumos/{id} | Busca por id |
| POST | /api/consumos | Registra consumo (calcula o custo e verifica a meta) |

### Metas
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/metas?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/metas/{id} | Busca por id |
| POST | /api/metas | Cria (uma meta por unidade por mês/ano) |
| PUT | /api/metas/{id} | Atualiza |

### Alertas
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/alertas?pagina=1&tamanho=10 | Lista paginada |
| GET | /api/alertas/{id} | Busca por id |
| PUT | /api/alertas/{id}/resolver | Marca o alerta como resolvido |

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