# SCRUM-390 — Preview de transiciones Workflow

## Objetivo

Implementación de solo lectura de `GET /api/workflow/tareas/{idTarea}/transiciones`. El backend obtiene identidad, grupo, alias, estado activo, ruta, actividad y procedencia desde contexto autenticado y persistencia; el cliente sólo aporta `idTarea`.

## Alcance verificado

Repositorios revisados: `DocuArchi.Api`, `DocuArchiCore`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services` y `MiApp.Repository`. El endpoint se publica exclusivamente desde `DocuArchi.Api`; `DocuArchiCore` conserva la documentación y las pruebas, pero no contiene un controller ejecutable ni un proxy para esta operación. También se contrastaron las fuentes VB legacy enumeradas en el OpenSpec; sólo se conservaron filtros y semántica comprobables.

No se implementan terminación, reasignación, Final, escritura, correo, auditoría, eventos u outbox. Tampoco se infieren prioridad, `TransitionKind` ni anexo obligatorio.

## Resultado

La API distingue conectores `Ruta` y `Flujo`, devuelve lista vacía como éxito y publica `tokenVersion` como el `StateId` activo (`Int64`, JSON number) para la concurrencia optimista del POST de terminación. Responde con errores estables 400/401/403/404/409/500. `DocuArchi.Api` aplica su middleware JWT y publica la operación en los documentos Swagger `v1` y `workflow`.

Véanse [contrato API](05-Contratos-Api.md), [pruebas](07-Pruebas.md) y [riesgos](09-Riesgos-Y-Compatibilidad.md).
