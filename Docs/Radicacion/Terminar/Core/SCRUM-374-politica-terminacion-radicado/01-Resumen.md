# SCRUM-374 — Política de terminación de radicado

## Resultado de P00

Se incorpora una consulta autenticada que determina, de forma declarativa, qué acción de terminación puede presentar la interfaz para un estado de radicación. La consulta no termina un radicado, no completa una tarea Workflow y no ejecuta código dinámico.

El endpoint queda protegido por `FeatureFlags:RADICACION_TERMINATION_POLICY=false`. Con el valor predeterminado devuelve `503` y no consulta claims, Radicación ni Workflow.

## Objetivo

Ofrecer una decisión de terminación segura y auditable sin trasladar al cliente ni a Radicación la ejecución legacy de Workflow.

## Endpoint

`GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`.

## Repos

DTOs, Models, Repository, Services, API y DocuArchiCore participan con responsabilidades separadas.

## Frontera del incremento

- Incluye: contrato HTTP, autorización por pertenencia, lectura DA parametrizada, matriz de modos, errores sanitizados, pruebas y documentación.
- Excluye: resolver conectores, calcular destino gestionado, confirmar la operación o persistir una terminación.
- Dependencia: los Prompts 01–03 de Workflow/Terminar deben aportar el adaptador real antes de activar la bandera.

## Rutas canónicas

| Capa | Ruta |
|---|---|
| DTO | `MiApp.DTOs/DTOs/Radicacion/Terminar/` |
| Modelo/puerto | `MiApp.Models/Models/Radicacion/Terminar/` |
| Repositorio | `MiApp.Repository/Repositorio/Radicacion/Terminar/` |
| Servicio | `MiApp.Services/Service/Radicacion/Terminar/` |
| API | `DocuArchi.Api/Controllers/Radicacion/Terminar/` |
| Evidencia | `Docs/Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/` |

El código legacy se usa exclusivamente como evidencia funcional; no se invoca ni se compila en ejecución.
