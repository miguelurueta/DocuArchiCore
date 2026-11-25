# Revisión semántica LEG — SCRUM-500

Actualización posterior de ERR: la corrección del enlace JSON y del atributo del parámetro amplía la revisión vigente a **230 miembros en 41 archivos**, con 17 excepciones justificadas (se añade IModelBinder.BindModelAsync). El nuevo hash del Controller, la frontera y los dos miembros del enlazador se contrastaron con las pruebas 275/276/277. El reporte vigente es [279](Evidencias/279-verificacion-leg-tras-enlace-json.json); 264/265/267 se conservan como historia del alcance anterior. Ver [32](32-Revision-ERR-Y-Causa-JSON.md).

Revisión incremental de métodos, interfaces y constructores nuevos o modificados contra el merge-base de `origin/main`, con la herramienta oficial `opsxj:code-readability` y su modo `-Verify`. Se revisan los seis repositorios declarados por el cambio, usando el checkout aislado efectivo de DocuArchi.Api. No se usa HEAD como base para ocultar modificaciones locales ni se exige renombrar métodos históricos intactos.

El inventario es de **228 miembros en 40 archivos productivos**: DTOs 7, Models 5, Services 129, Repository 74 y API 13. El coordinador aporta pruebas, documentación y tooling; no tiene miembros C# productivos afectados en este alcance. Las exclusiones de pruebas/tooling/generado quedan en el reporte. Este alcance incremental difiere del inventario DOC de 1.257 símbolos/60 archivos completos: no son cifras intercambiables.

## Contraste y evidencia

Se contrastaron el nombre y XML de cada declaración con sus parámetros, retorno, condiciones, efectos y propagación de errores. La revisión por miembro conserva ID exacto, SHA-256 de su texto, firma de referencia y explicación en `architecture-review.json.codeReadabilityReview`; no se deduce aceptación semántica de que exista un comentario XML.

| Área | Comportamiento contrastado |
|---|---|
| Petición y modelos | Selección presente/null, allowlist y duplicados, tipos/rangos, referencias WF/RA y modelos que transportan causa o material sin acreditar por sí solos una operación |
| Autorización/contexto | Identidad y alias del servidor, permiso independiente de módulo, actor relacionado y tarea/radicado/gabinete acreditados antes de revelar el documento |
| Reglas y restricciones | Documento e inventario existentes, reglas de otras series/subseries cuando aplican, obligatoriedad acreditada, UNICO excluyendo el propio documento, firmas y todos los expedientes relevantes |
| Planificación/escritura | Destino de regla o retirada que conserva clasificación, relectura y diferencia real, validación física antes de mutar, filas exactas y dos auditorías con readback; el Repository no decide commit ni escribe XML |
| SQL/XML | Lectura preliminar cerrada, bloqueos y revalidación definitiva, material durable, reemplazos antes del commit y acreditación independiente; la incertidumbre no se convierte en rollback |
| Recuperación | Identidad/rutas/hashes/material y auditoría, lectura bajo exclusión, reconciliación sin restauración ciega, cierre/limpieza y conservación de causas secundarias |
| Frontera HTTP | Ruta/Authorize, binding y negociación locales, correlación y proyección segura de errores; mapping y DI propios conservan GET y almacenamiento |
| Perfiles de sesión | Solo flag 1 concede el claim de cada módulo; Producción usa `UTIL_PR_UPDATE_TIPOLOGIA` y Migración conserva su permiso independiente |

La revisión detectó además un error en la descripción documental del tipo de perfil de Producción: se había escrito `UTIL_GD_UPDATE_TIPOLOGIA`. Se corrigió a `UTIL_PR_UPDATE_TIPOLOGIA` en contrato/inventario; el campo y su código ya eran correctos. No se cambia el esquema ni la asignación de permisos.

## Excepciones LEG-07

Se justifican **16 miembros individualmente**, ligados a sus hashes y consumidores:

| Miembros | Contrato que impone o conserva el nombre |
|---|---|
| Read/Write del convertidor | Overrides de `System.Text.Json.Serialization.JsonConverter<T>` |
| Dos Dispose de sesión SQL/durable | `System.IDisposable` y liberación de recursos mediante las interfaces de sesión |
| ExecuteAsync del servicio de inicio | `Microsoft.Extensions.Hosting.BackgroundService` |
| HandleAsync de autorización | `IAuthorizationMiddlewareResultHandler` de ASP.NET Core |
| Tres On…Async de la frontera | `IAsyncResourceFilter`, `IAsyncActionFilter` e `IAsyncExceptionFilter` |
| Tres Build de perfiles | Contrato público existente invocado por `PermissionClaimsOrchestrator` al componer la sesión |
| Tres All de metadatos | Contrato público existente consumido por `PermissionMetadataRegistry` y `PermissionMetadataValidator` |
| AddGestorDocumental | Extensión pública existente invocada por Program.cs |

Estas excepciones conservan contratos concretos; no dispensan XML ni justifican inglés por costumbre. Las funciones locales Add no forman parte del inventario LEG v1, pero se inspeccionó su condición `flag == 1`. Las propiedades tampoco forman parte de ese inventario; su cobertura documental y los tres flags se conservan en 27 y 12.

## Corrección necesaria del analizador

El primer inventario emitió ASYNC_SUFFIX para la interfaz `IExploradorManifiestosTipologia.ExplorarManifiestosPendientesAsync`: retorna `IAsyncEnumerable<T>` sin modificador async, como corresponde a una interfaz. Su implementación es un iterador asíncrono. El analizador reconocía únicamente Task/ValueTask o el modificador async.

Se amplió la detección a `IAsyncEnumerable`/`IAsyncEnumerator`, manteniendo la exigencia del sufijo y el resto de controles. Las regresiones comprueban las dos interfaces válidas, rechazo sin sufijo y rechazo de sufijo en una operación síncrona. Pasaron **33 casos con Git real y Roslyn**. La API y el explorador no se modificaron; no se agregó una excepción de nombre para ocultar este falso positivo.

La corrección tiene su [documentación propia del área OPSXJ](../../../../../Architecture/Core/Opsxj/SCRUM-500-enumeracion-asincrona-en-revision-leg/01-Correccion-Analizador.md), enlazada con la documentación original del componente. No incorpora tareas de CI.

## Comandos y resultado

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-code-readability.ps1
npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/.tmp/scrum500-code-readability-verify-request.json -Verify
```

La ruta de request es absoluta porque npm cambia el directorio de ejecución al paquete. El checkout aislado requirió ejecutar el análisis de solo lectura fuera de la identidad sandbox por el control de propiedad de Git; no se alteró safe.directory ni la configuración del usuario.

Resultados: [262, inventario previo y hallazgos](Evidencias/262-inventario-leg-previo-revision.json); [263, regresiones del analizador](Evidencias/263-regresion-analizador-leg.txt); [264, revisión por miembro](Evidencias/264-revision-semantica-leg-por-miembro.json); [265, verificación independiente PASS](Evidencias/265-verificacion-leg.json); [266, documentación revalidada](Evidencias/266-validacion-documental-tras-revision-leg.json); [267, checkpoint](Evidencias/267-checkpoint-aceptacion-leg.json).

Aplican [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). La sección LEG tiene aceptación por fuentes/hashes actuales; el estado arquitectónico global sigue pendiente de ERR y de los demás gates. Los HEAD registrados son baselines con cambios locales todavía sin publicar: verificar otra vez los commits finales antes de publicar. La revisión no ejecuta una E2E real nueva ni completa sus matrices, y no certifica fidelidad funcional total por un PASS estructural.
