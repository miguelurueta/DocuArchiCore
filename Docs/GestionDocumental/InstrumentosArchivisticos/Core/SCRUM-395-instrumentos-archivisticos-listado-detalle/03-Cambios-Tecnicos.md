# SCRUM-395 — Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.DTOs` | `DTOs/GestionDocumental` | DTO | Contratos públicos | Filas de dominio | DTO listado/detalle | Aditivo |
| `MiApp.Repository` | `Repositorio/GestorDocumental` | Repository | Consulta parametrizada | Filtros y alias backend | Filas | Aditivo |
| `MiApp.Services` | `Service/GestorDocumental` | Service | Scope, mapeo y errores | Alias, filtro e ID | `AppResponses<T>` | Aditivo |
| `DocuArchi.Api` | `Controllers/GestionDocumental` | Controller / DI | API y composición | HTTP autenticado | HTTP contractual | Aditivo |
| `DocuArchiCore` | `tests`, `Tools`, `Docs` | Pruebas / Docs | Verificación y trazabilidad | Escenarios | Evidencia | Aditivo |

## Controller

Obtiene identidad desde seguridad, no acepta alias, scope ni organigrama, y traduce errores funcionales a HTTP.

## Service

Resuelve el alcance, coordina repository y normaliza `1=TRD`, `2=TVD`, otro=`DESCONOCIDO`.

## Repository

Aplica filtros parametrizados de estado y organigrama; no concatena input en SQL.

## DTO

Separa el contrato resumido del detalle, donde `descripcion` es el único campo adicional.

## DI

`AddInstrumentosArchivisticos` registra controller dependencies con alcance scoped; `Program.cs` solo invoca la extensión.
