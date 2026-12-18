# TiendaServicios

Tienda de libros con arquitectura de microservicios en .NET 10.

## Servicios

| Servicio | Puerto | BD | Rol |
|---|---|---|---|
| Api.Autor | 6104 | PostgreSQL | CRUD autores; consume eventos de email |
| Api.Libro | 6105 | SQL Server | CRUD libros; publica evento de email |
| Api.CarritoCompra | 6106 | MySQL | Carrito; consulta libros vía HTTP |
| Api.Gateway | 6107 | — | Ocelot, rutas y agregado `/LibroAutor` |
| Mailpit | 8025 (UI) / 1025 (SMTP) | — | Buzón SMTP de desarrollo |

Librerías compartidas: `RabbitMQ.Bus` (bus de eventos) y `Mensajeria.Email` (MailKit SMTP).

## Flujo

```
Cliente → Gateway (Ocelot) → Autor / Libro / CarritoCompra
Libro --(RabbitMQ: EmailEventoQueue)--> Autor --(SMTP)--> Mailpit
CarritoCompra --(HTTP)--> Libro
```

## Requisitos
- .NET 10 SDK
- Docker
- Contenedores externos en la red `microservicenet`: `postgres-chelo`, `mysql-chelo`, SQL Server (ver `ConexionDB`) y `rabbit-chelo-web`.

## Ejecutar

```bash
docker network create microservicenet   # una vez
docker compose up --build
```

Rutas del gateway: `/Libro`, `/Libro/{id}`, `/Autor`, `/Autor/{id}`, `/CarritoCompra`, `/CarritoCompra/{id}`, `/LibroAutor`.

Correos de desarrollo: http://localhost:8025

## Tests

```bash
dotnet test TiendaServicios.Api.Libro.Tests
```

## Configuración
Connection strings y SMTP en `appsettings.json` de cada servicio; en Docker se sobreescriben con variables de entorno (`docker-compose.override.yml`, p. ej. `Services__Libros`). Credenciales actuales son solo para desarrollo.
