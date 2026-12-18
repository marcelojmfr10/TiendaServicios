# CLAUDE.md

Solución .NET 10 de microservicios (tienda de libros). Ver `README.md` para detalle, `AGENTS.md` para convenciones.

## Comandos
- Build: `dotnet build TiendaServicios.sln`
- Tests: `dotnet test TiendaServicios.Api.Libro.Tests`
- Docker: `docker network create microservicenet` (1 vez) → `docker compose up --build`
- Puertos: autor 6104, libro 6105, carrito 6106, gateway 6107, Mailpit UI 8025 (SMTP 1025)

## Arquitectura
- `Api.Autor` (PostgreSQL), `Api.Libro` (SQL Server), `Api.CarritoCompra` (MySQL), `Api.Gateway` (Ocelot, rutas en `ocelot.json`).
- `RabbitMQ.Bus`: bus de eventos compartido (host hardcodeado `rabbit-chelo-web`). Libro publica `EmailEventoQueue` en `Nuevo`; Autor lo consume (`EmailEventoManejador`) y envía por `Mensajeria.Email` (MailKit SMTP; Mailpit en dev).
- Carrito llama a Libro por HTTP (`Services__Libros`, `RemoteService/`).
- Gateway agrega `/LibroAutor` (Autor + Libro) y usa `LibroHandler`.
- Patrón por servicio: CQRS con MediatR (`Aplicacion/` Nuevo/Consulta/ConsultaFiltro), AutoMapper (`MappingProfile`), FluentValidation, EF Core (`Persistencia/`), `Startup.cs` clásico.

## Gotchas
- Hosts de BD/Rabbit (`postgres-chelo`, `mysql-chelo`, `rabbit-chelo-web`) son contenedores externos en red docker `microservicenet` (external).
- Connection strings con credenciales en `appsettings.json` (solo dev). Claves distintas: `ConexionDataBase` (Autor), `ConexionDatabase` (Carrito), `ConexionDB` (Libro).
- `Libro/Aplicacion/Nuevo.cs` publica email a destinatario hardcodeado.
- Contenedores escuchan en puerto 80 explícito.
- Carrito usa `UseMySQL` (MySql.EntityFrameworkCore, Oracle).

## Flujo de trabajo
- Ramas + commits locales; el usuario hace push.
- Respuestas concisas.
