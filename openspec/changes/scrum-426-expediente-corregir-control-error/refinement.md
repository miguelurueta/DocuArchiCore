# SCRUM-426 — refinamiento de implementación

Tipo: FIX sobre API existente. Aplica ERR-01..08 a POST `/api/gestion-expedientes`.

## Decisiones

- D-01 / RQ-01: conservar `message=EXPEDIENTE_CREATE_FAILED`, `errors[].Code/UserMessage`, casing, éxito y resolución de HTTP status. Agregar diagnóstico exclusivamente a `meta.Metadata` para errores técnicos.
- D-02 / RQ-02: preservar `QueryResult.Cause` existente en lecturas Dapper y propagar resultado fallido con excepción contextual de expediente. Retener `ErrorMessage` como causa interna cuando el proveedor ya no conserve excepción. No serializar esas causas.
- D-03 / RQ-03: identificar conexión, inicio, consecutivo, inserción, actualización, auditoría, XML y commit; conservar fallos secundarios de rollback/compensación separados. Una falla de commit no prueba que la DB haya revertido.
- D-04 / RQ-04: sanitizar por vocabulario controlado, antes del límite de 300 caracteres. No copiar las regex de almacenamiento: no garantizan retirar datos personales ni todas las rutas. Conservar clasificaciones disponibles de MySQL por `Number`, tipos de I/O y códigos propios; no clasificar mensajes libres.
- D-05 / RQ-05: log estructurado de la misma proyección segura con RequestId, UsuarioId cuando resuelto, Stage, Operation, DurationMs, ErrorCode y MetaStatus. No enviar excepciones crudas al logger. Las causas originales quedan en memoria.
- D-06 / RQ-06: limitar el catch de autorización a authorize/scope; `UnauthorizedAccessException` en XML es infraestructura 500. Se conserva 403 para denegación real de alcance. Este ajuste semántico requiere prueba HTTP explícita.
- D-07 / RQ-07: reutilizar Kestrel Production sin consola del contrato HTTP de SCRUM-422 y pruebas existentes de creación; inventariar E2E antes de extender runners. Separar pruebas HTTP con dobles de persistencia del E2E con MySQL real.
- D-08 / RQ-08: leer el consumidor React como referencia; no modificar React. El normalizador actual prioriza `errors[].UserMessage` y no recorre `meta.Metadata` para mensajes del usuario. Documentar incompatibilidades previas fuera del alcance (nombre obligatorio de 120 en frontend frente a política backend de 70 y autogeneración).

## Rutas confirmadas

| Repo | Archivos / responsabilidad | Impacto |
|---|---|---|
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs`, nueva excepción contextual en la misma carpeta; `Repositorio/DataAccess/DapperCrudEngine.cs` y conservación puntual de causa en retención | implementación |
| MiApp.Services | `Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs`, `CrearExpedienteErrors.cs`, proyección diagnóstica en la misma carpeta | implementación |
| DocuArchi.Api | `Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs`: descripción OpenAPI del POST existente | implementación |
| DocuArchiCore | tests existentes, nuevos casos de diagnóstico, OpenSpec y documentación existente del componente | implementación |
| MiApp.DTOs / MiApp.Models / Abstractions / Web | sin cambios de contrato/modelos/tablas | consulta |

No hay nuevas interfaces de servicio/repository, registros DI, modelos persistentes, migraciones ni endpoints. `CrearExpedienteDiagnostic` es un value object seguro construido por una función pura, sin dependencias de dominio de almacenamiento.

## Documentación e infraestructura

Actualizar primero `Docs/Architecture/Expediente/Exploracion/DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md` y el expediente de creación existente `Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/` con enlaces al informe de SCRUM-426. Conservar el prompt local no versionado fuera del commit.

Inventario ejecutado: `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope expediente --format json`. Runners reutilizables: SCRUM-401 creación y SCRUM-427 ciclo registro/consulta/edición/consulta. No ejecutar fallos destructivos contra producción ni usar IDs históricos como fixtures universales.

Normas: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md`, `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`. Los cambios en repos hermanos deben conservar estas obligaciones de pruebas/evidencia; AGENTS del coordinador no se hereda.

## Cierre del tramo compartido

Se incluye `../MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionService.cs`: retirar Exception del logger genérico evita divulgar la causa que ahora preserva Repository. Respuesta pública idéntica por comparación serializada en la regresión de retención. Sin cambios funcionales de esa API. Evidencia vigente y límites en el expediente documental SCRUM-401, sección SCRUM-426.
