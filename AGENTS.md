# AGENTS.md

Guía para agentes de IA en este repo. Contexto y comandos: `CLAUDE.md` y `README.md`.

## Stack
.NET 10, ASP.NET Core (Startup/Program), EF Core 10, MediatR 12, AutoMapper 14, FluentValidation 11, Ocelot 25, RabbitMQ.Client 6.8, MailKit, xUnit + Moq.

## Estructura
- `TiendaServicios.Api.{Autor,Libro,CarritoCompra,Gateway}` — servicios.
- `TiendaServicios.RabbitMQ.Bus` — bus de eventos compartido.
- `TiendaServicios.Mensajeria.Email` — envío SMTP (`IEmailEnviar`).
- `TiendaServicios.Api.Libro.Tests` — tests (xUnit, EF InMemory, mocks).

## Convenciones
- Nombres en español (`Nuevo`, `Consulta`, `Ejecuta`, `Manejador`, `Modelo`, `Persistencia`).
- Cada caso de uso = clase estática con `Ejecuta` (request), `EjecutaValidacion` y `Manejador` (handler MediatR).
- Controllers delgados: solo `mediator.Send`.
- DTOs + `MappingProfile` para mapear entidades.
- Nuevo evento: clase en `RabbitMQ.Bus/EventoQueue`, handler `IEventoManejador<T>`, registrar en DI y `Subscribe` en `Configure` del consumidor.
- Nueva ruta de gateway: editar `Gateway/ocelot.json`.

## Reglas
- Antes de terminar: `dotnet build` y `dotnet test` deben pasar.
- No commitear secretos nuevos; no tocar credenciales existentes sin pedirlo.
- Git: trabajar en rama, commits locales, **no hacer push**.
- Mensajes de commit en español, estilo `tipo: descripción` (feat/fix/chore).
- Cambios mínimos; no refactorizar fuera del alcance.
