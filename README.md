# FCG Notifications API — Microsserviço de Notificações

Microsserviço da **FIAP Cloud Games (Tech Challenge Fase 2)** responsável por **"enviar" e-mails** (simulado, logando no console — requisito da fase): boas-vindas no cadastro e confirmação de compra aprovada.

Serviço em **.NET 8**, stateless (sem banco de dados), consumindo eventos do **RabbitMQ via MassTransit** com política de retry (1s, 5s, 15s).

## Eventos

| Evento | Direção | Ação |
|---|---|---|
| `UserCreatedEvent` | **Consome** | Loga o e-mail de boas-vindas para o novo usuário |
| `PaymentProcessedEvent` | **Consome** | Se `Approved`, loga o e-mail de confirmação de compra; se `Rejected`, não envia nada |

Formato do "e-mail" no console:

```
📧 [EMAIL SIMULADO] Para: jose@fiap.com.br | Assunto: Bem-vindo à FIAP Cloud Games! | Olá, José Mauro! ...
```

Veja os e-mails com `docker logs fcg-notifications-api` (Compose) ou `kubectl logs deploy/notifications-api -n fcg` (Kubernetes).

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/health` | Health check (probes do Kubernetes) |

## Variáveis de ambiente

| Variável | Descrição | Default (dev) |
|---|---|---|
| `RabbitMq__Host` / `RabbitMq__Port` / `RabbitMq__VirtualHost` | Endereço do broker | `localhost` / `5672` / `/` |
| `RabbitMq__Username` / `RabbitMq__Password` | Credenciais do broker (**Secret** no k8s) | `guest` / `guest` |
| `RabbitMq__EndpointPrefix` | Prefixo das filas deste serviço | `notifications` |

## Como rodar

Pelo repositório de orquestração (**fcg-orchestration**): `docker compose up -d --build`.

Isolado (exige RabbitMQ local):

```bash
dotnet run --project src/FCG.Notifications.Api   # http://localhost:5004/health
dotnet test
```

## Kubernetes

Manifests em [`k8s/`](k8s/): `Deployment` (probes em `/health`), `Service` (ClusterIP `notifications-api`), `ConfigMap` e `Secret`.
