# SCRUM-373 - E2E configurable, reutilizable y descubrible

## Resumen

SCRUM-373 amplía la plataforma existente `Tools/e2e-agent/`; no crea un runner paralelo ni modifica la API bajo prueba. El cambio incorpora un inventario local, escenarios declarativos seguros y carga con identidades aisladas para que una solicitud de E2E parta de evidencia real del repositorio.

## Objetivo

Permitir que una persona o agente encuentre primero los runners, flows, pruebas de carga, concurrencia y documentación existentes; después puede reutilizar un runner vivo, usar el flow genérico o declarar un escenario que exprese autorizaciones y resultados negativos.

## Alcance

| Elemento | Resultado |
| --- | --- |
| Inventario | `e2e:inventory`, local, determinista, sin red ni secretos. |
| Escenarios | Archivos versionados sin secretos bajo `Tools/e2e-agent/scenarios/`. |
| RBAC | Claims requeridos/prohibidos y evidencia sanitizada. |
| Carga | `--auth-per-user` con un login y token aislado por usuario virtual. |
| OPSXJ | Genera una tarea de exploración E2E; no ejecuta la prueba. |

## Fuera de alcance

- `DocuArchi.Api`, `Program.cs`, hosting, HTTPS, logging y Swagger de producto.
- Base de datos, SQL, usuarios, perfiles y permisos.
- Reemplazar runners E2E vivos, incluida la evidencia SCRUM-293/325/362/364.
- Ejecutar E2E viva sin configuración local y autorización de ambiente.

## Repos impactados

Solo `DocuArchiCore`: agente Node, OPSXJ, pruebas, OpenSpec y documentación. No aplican Controllers, DTOs, Models, Services, Repositories, AutoMapper, DI ni contratos HTTP de la aplicación.
