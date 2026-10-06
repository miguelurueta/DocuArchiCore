# SCRUM-390 — Preview de transiciones Workflow

## Objetivo

Implementación de solo lectura de `GET /api/workflow/tareas/{idTarea}/transiciones`. El backend obtiene identidad, grupo, alias, estado activo, ruta, actividad y procedencia desde contexto autenticado y persistencia; el cliente sólo aporta `idTarea`.

## Alcance verificado

Repositorios revisados: `DocuArchiCore`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services` y `MiApp.Repository`. `DocuArchi.Api` se revisó como referencia de composición, pero no aloja este endpoint. También se contrastaron las fuentes VB legacy enumeradas en el OpenSpec; sólo se conservaron filtros y semántica comprobables.

No se implementan terminación, reasignación, Final, escritura, correo, auditoría, eventos u outbox. Tampoco se infieren prioridad, `TransitionKind` ni anexo obligatorio.

## Resultado

La API distingue conectores `Ruta` y `Flujo`, devuelve lista vacía como éxito, genera un token SHA-256 opaco y responde con errores estables 400/403/404/409/500. La autenticación real es una precondición del host o proxy: este host no registra actualmente un esquema propio en `Program.cs`.

Véanse [contrato API](05-Contratos-Api.md), [pruebas](07-Pruebas.md) y [riesgos](09-Riesgos-Y-Compatibilidad.md).
