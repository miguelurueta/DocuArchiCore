# SCRUM-213 - Metadata de Cambio

## Identificacion

- Jira: `SCRUM-213`
- Tipo: `FIX`
- Dominio: `GestionCorrespondencia / GestionRespuesta`
- Estado objetivo: `Implementado + Validado`

## Componentes impactados

1. API:
   - `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs`
2. Service:
   - `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs`
3. Repository:
   - `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs`
4. Tests:
   - `tests/TramiteDiasVencimiento.Tests/ServiceSolicitaEstructuraRespuestaTests.cs`
   - `tests/TramiteDiasVencimiento.Tests/SolicitaEstructuraRespuestaIdTareaRepositoryTests.cs`
   - `tests/TramiteDiasVencimiento.Tests/SolicitaEstructuraRespuestaIdTareaControllerTests.cs`

## Contrato de API

- Sin cambios en:
  - ruta
  - payload
  - semantica de vacio

## Dependencias tecnicas

- Workflow resolver:
  - `ISolicitaGabineteRadicadoWorkflowService`
  - Metodo: `SolicitaPorIdTareaWorkflowAsync(...)`
- Data access:
  - `IDapperCrudEngine`
  - `QueryOptions`

## Riesgo de despliegue

- Bajo-medio:
  - Se agrega escritura condicionada en tabla operativa.
  - Controlado por filtros de consistencia (`NULL/0`) y reconsulta condicional.

## Plan de verificacion post despliegue

1. Ejecutar smoke de endpoint con `idTareaWf` consistente.
2. Ejecutar caso controlado de inconsistencia (`ID_TAREA_WF=0`) y confirmar recuperacion.
3. Revisar logs de fallback/sync durante ventana inicial.
