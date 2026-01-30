# Sistema Dentista 🦷

Sistema backend para la administración de un consultorio dental, desarrollado en **ASP.NET Core**, con arquitectura en capas y reglas de negocio reales.

## Tecnologías
- ASP.NET Core
- Entity Framework Core
- SQL Server
- MAUI (App cliente)
- Patrón Repositorio
- Inyección de Dependencias
- Transacciones

## Arquitectura Backend
- Controllers
- Services
- Repositories
- DTOs
- Models
- Migrations

## Funcionalidades
- Gestión de clientes
- Gestión de citas
- Historial clínico
- Notas clínicas
- Paginación y búsqueda
- Validaciones de negocio

## Reglas de negocio
- No se permite eliminar clientes con citas activas
- No se permite eliminar clientes con saldo pendiente
- Eliminación segura con transacciones

## Configuración
- Configurar cadena de conexión en `appsettings.json`
- Ejecutar migraciones con EF Core

## Estado
Proyecto backend funcional en desarrollo.
