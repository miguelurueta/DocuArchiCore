# SCRUM-364 - Pruebas integrales RBAC Administrador

## Objetivo

Verificar que la base RBAC del módulo Administrador mantiene una frontera de
seguridad coherente desde el esquema provisionado externamente hasta los
claims JWT, el menú y las APIs administrativas.

## Alcance de esta entrega

- Se agregan pruebas focales de `MenuL` para el filtro declarativo RBAC.
- Se ejecutan las pruebas ya existentes de emisión de claims y registro DI.
- Se documenta una matriz ejecutable para la validación live con base de datos,
  API y frontend React reales.

No se modifica código de producción ni se ejecuta DDL, seeds o
autorreparación desde la aplicación o sus pruebas.

## Endpoint

El contrato consultado es `POST /api/Menu/inicioMenu`. SCRUM-364 no modifica
su ruta, método ni payload; valida que el filtrado RBAC que lo alimenta siga
siendo seguro.

## Repos impactados

| Repo | Alcance |
|---|---|
| `DocuArchiCore` | Pruebas, OpenSpec y documentación QA. |
| `DocuArchi.Api` | Consultado: mantiene `POST /api/Menu/inicioMenu`; no se modifica. |
| `MiApp.Services` | Consultado: se verifica el filtro RBAC de `MenuL`; no se modifica. |
| `MiApp.Repository` | Consultado: se verifica su contrato de resolución de menú; no se modifica. |
| `MiApp.DTOs` y `MiApp.Models` | Consultados como contratos de soporte; no se modifican. |
| `DocuArchiCore.react` | Dependencia de FE-01 pendiente; no hay código `src/modules/administrador/` disponible para validar. |

## Estado de aceptación

Las pruebas locales que no requieren infraestructura externa están en PASS.
La certificación integral permanece pendiente de la evidencia manual de SQL,
la disponibilidad de un ambiente de prueba y la implementación del frontend
FE-01. El dictamen final no puede ser aprobado hasta completar esa evidencia.
