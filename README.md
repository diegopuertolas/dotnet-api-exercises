# .NET API - Ejercicios

Colección de ejercicios de APIs RESTful en **ASP.NET Core / .NET 10** agrupados en un único repositorio. Cada proyecto se mantiene independiente en su carpeta para que puedan convivir ejercicios simples con futuros proyectos con su propia solución o configuración de Docker.

## Ejecución

Ejecutar un proyecto concreto desde la raíz del repositorio:

```bash
dotnet run --project exercises/FilmsApi
```

> Nota: `RestaurantApi` requiere tener levantado SQL Server en Docker (consulta las instrucciones en su carpeta).

## Índice de ejercicios

| Ejercicio | Descripción | Carpeta | Comando de ejecución |
| --- | --- | --- | --- |
| [FilmsApi](./exercises/FilmsApi) | API RESTful básica en memoria | [`exercises/FilmsApi`](./exercises/FilmsApi) | `dotnet run --project exercises/FilmsApi` |
| [ItIncidents.Api](./exercises/ItIncidents.Api) | API RESTful usando DTOs y capa Repositorio | [`exercises/ItIncidents.Api`](./exercises/ItIncidents.Api) | `dotnet run --project exercises/ItIncidents.Api` |
| [ReservasDeportivasApi](./exercises/ReservasDeportivasApi) | Prueba práctica de API REST en memoria | [`exercises/ReservasDeportivasApi`](./exercises/ReservasDeportivasApi) | `dotnet run --project exercises/ReservasDeportivasApi` |
| [RestaurantApi](./exercises/RestaurantApi) | API RESTful con capa Repositorio, SQL Server (Docker) y ADO.NET | [`exercises/RestaurantApi`](./exercises/RestaurantApi) | `dotnet run --project exercises/RestaurantApi` |

---

*Desarrollo Web en Entorno Servidor, 2ºDAW*
