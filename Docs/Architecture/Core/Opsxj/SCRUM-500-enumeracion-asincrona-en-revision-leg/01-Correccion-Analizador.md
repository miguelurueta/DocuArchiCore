# SCRUM-500 — enumeración asíncrona en la revisión LEG

`IExploradorManifiestosTipologia.ExplorarManifiestosPendientesAsync` retorna `IAsyncEnumerable<T>`. El analizador de legibilidad identificaba Task/ValueTask o el modificador async, y rechazaba el sufijo de la firma de interfaz aunque su implementación enumera asíncronamente.

En `Tools/jira-open/code-readability/Program.cs`, la detección mecánica incluye ahora `IAsyncEnumerable` e `IAsyncEnumerator`. Se mantiene el control Async para otros retornos y todas las validaciones de nombres, XML, hashes y aceptación semántica. No se omiten miembros ni se cambia el contrato del módulo documental.

`Tools/jira-open/test-code-readability.ps1` agrega casos para ambas interfaces, rechazos al retirar el sufijo y rechazo de un nombre Async con retorno síncrono. Resultado: **33 casos correctos** con Git real y Roslyn. Comando: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-code-readability.ps1`. Evidencia y hashes de fuente/prueba/resultado en [revisión SCRUM-500](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/31-Revision-Semantica-LEG.md), evidencias 263/264/265. No se añaden tareas a CI.

Antecedentes del componente: [implementación original](../SCRUM-PENDIENTE-Legibilidad-Metodos/02-Cambios-Tecnicos.md) y [pruebas históricas](../SCRUM-PENDIENTE-Legibilidad-Metodos/05-Pruebas.md). Este cambio conserva sus evidencias y mantiene separados los resultados propios de SCRUM-500.

Aplican [LEG-01..08](../../REGLA-LEGIBILIDAD-METODOS.md) al alcance productivo revisado y [DOC-01..08](../../REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) a la trazabilidad documental. La corrección de tooling no cambia el runtime HTTP y no constituye aceptación ERR del módulo.
