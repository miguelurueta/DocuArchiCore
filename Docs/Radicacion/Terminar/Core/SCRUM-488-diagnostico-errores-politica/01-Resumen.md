# SCRUM-488 — Diagnóstico de errores de la política de terminación

Estado: implementación verificada localmente y subida a las ramas SCRUM-488. Pasan 173/173 pruebas .NET en Docker, incluidas 24 integraciones, y 182/182 React. LEG: 42 miembros; DOC: 334 símbolos/cuatro diagramas. La corrida de datos existentes conserva alcance parcial; la matriz sintética posterior fue autorizada por el usuario. Reconstrucción por los siete SHAs exactos aprobada; revisión final, PRs, CI y merges en curso.

Ubicación: checkout principal del coordinador. La rama fuente es `scrum-488-radicacion-actualizacion-politica-errore`; el checkpoint development materializa el mismo snapshot en `local-delivery/scrum-488`, dentro de los checkouts principales. El worktree temporal se retiró a petición del usuario, preservando planificación y prompt por hash; no se crearon otros worktrees. El código y las tareas están en los repositorios locales habituales.

El incremento conserva causas y condiciones comprobadas del GET `/api/radicacion/estados/{idEstadoRadicado}/politica-terminacion` y las proyecta de forma sanitizada en HTTP/logs. Mantiene códigos públicos, status, message y estructura de UserMessage, permisos, selección y éxito manual/gestionado/CloseRadication. No repara datos históricos ni implementa envío inicial.

El [cambio OpenSpec](../../../../../openspec/changes/archive/2026-11-28-scrum-488-radicacion-actualizacion-politica-errore/proposal.md), su [diseño](../../../../../openspec/changes/archive/2026-11-28-scrum-488-radicacion-actualizacion-politica-errore/design.md) y sus [tareas](../../../../../openspec/changes/archive/2026-11-28-scrum-488-radicacion-actualizacion-politica-errore/tasks.md) son el plan ejecutable. La [fuente efectiva](evidencias/prompt-origen.md) se conserva por bytes: el prompt del checkout principal y el versionado en el worktree eran distintos. El archivo local del usuario no se modificó.

El PR coordinador [#798](https://github.com/miguelurueta/DocuArchiCore/pull/798) nació con el scaffold inicial y ya recibió los commits de implementación y pruebas. El bloqueo inicial de facturación se conserva como antecedente. Los repositorios permanecen privados hasta la ventana final de CI/merge autorizada; se restaurarán a privados al terminar.

## Alcance por repositorio

| Repo | Responsabilidad planificada |
|---|---|
| MiApp.Models | Transporte interno tipado, aditivo |
| MiApp.Repository | Captura compatible de causas de lectura |
| MiApp.Services | Servicio, gateway, adaptador y proyección segura |
| DocuArchi.Api | Frontera HTTP, correlación y logs |
| DocuArchiCore | Planificación, pruebas, documentación y evidencia |
| MiApp.DTOs | Compatibilidad; Metadata ya existe, sin implementación prevista |
| Abstractions / Web / React | Consulta o compatibilidad, sin implementación prevista |

Se corrigió explícitamente la clasificación genérica inicial de satélites durante planificación, conservando el [estado inicial](evidencias/orchestration-state-inicial.json), flowRunId y resolución original de dependencias. El [registro de refinamiento](evidencias/refinamiento-plan.json) identifica qué se verificó y sus límites. Esta corrección no permite promocionar repositorios por diffs ajenos durante publish.

## Antecedentes conservados

- [SCRUM-374: política](../SCRUM-374-politica-terminacion-radicado/01-Resumen.md).
- [SCRUM-417: gateway](../SCRUM-417-gateway-politica-workflow/01-Resumen.md).
- [SCRUM-418: gestionado](../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/01-Resumen.md).
- [SCRUM-421: selección Ruta/Flujo](../../../../Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/01-Discovery-Y-Linea-Base.md).
- [SCRUM-428: diagnóstico POST](../../../../Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/01-Resumen.md).

Esta carpeta registra solo SCRUM-488 y conserva los antecedentes. El [inventario](04-Funciones.md), [caso de uso](02-Modelo-De-Requerimientos.md) y cuatro diagramas se contrastaron con las fuentes mediante Roslyn. Ese PASS documental no acredita fidelidad completa del comportamiento ni sustituye las pruebas live.

## Validación y normas

Ver [pruebas e inventario E2E](07-Pruebas.md), [corrida real](evidencias/live-real-data.json), [resultados focales](evidencias/resultados-implementacion.json), [compatibilidad](09-Riesgos-Y-Compatibilidad.md) y [consumidor](06-Documento-Tecnico-Frontend.md). Las 28 HTTP previas conservan su clasificación con dobles; la corrida adicional usa Kestrel Production, login y lectores/MySQL reales. Los 30 PASS de la fuente son antecedentes. No hay registros propios activos gestionados ni de módulo 3 en el descubrimiento; esas modalidades no se aprueban por la muestra manual.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [AGENTS](../../../../../AGENTS.md). Los traspasos deben incluir enlaces explícitos, archivos autorizados, commits y evidencia: las obligaciones no se heredan en repos hermanos.

## Configuración local y publicación

Durante la validación, el usuario reportó JWT sin clave y empresas sin datos. La investigación identificó la retirada de secretos por SCRUM-246, anterior a este incremento. Se habilitó User Secrets para Development y un perfil privado estándar para Production, sin cambiar Program.cs ni contratos HTTP. El comando habitual de publicación incluye el perfil y pasó comprobaciones reales de JWT, DA/WF/WFR y listado de empresas. Se corrigió además el destino del proxy React local a la API disponible. Ver [Development/proxy](08-Configuracion-Local-Jwt.md) y [Production](09-Configuracion-Production.md). Las credenciales permanecen fuera de Git y los ajustes no sustituyen la aceptación pendiente de las modalidades de política.


Ampliación autorizada por el usuario: `errors[].UserMessage` explica la condición tipada comprobada e indica el siguiente paso. Se conserva el mensaje genérico del catálogo cuando falta un diagnóstico reconocido. Los textos usan constantes controladas; no incluyen SQL, nombres ajenos ni datos del proveedor. `message`, `errors[].Message`, códigos, HTTP y estructura permanecen compatibles. Véase [mensajes detallados](12-Mensajes-Funcionales-Detallados.md).

Documentación técnica completada y contrastada: [cambios](03-Cambios-Tecnicos.md), [contrato](05-Contratos-Api.md), [observabilidad](08-Observabilidad.md). [Reconstrucción por commits exactos](evidencias/reconstruccion-final.json), [matriz Docker](11-Matriz-Sintetica-Docker.md) y [mensajes actuales](12-Mensajes-Funcionales-Detallados.md). Las brechas de datos reales descritas históricamente no se presentan como certificación de producción.

Antecedente remoto: el primer intento dejó Models #150 integrado y bloqueó Repository/Core por autenticación; se cerró aquella ventana pública. Se conserva en [13-Estado-Entrega-Y-CI](13-Estado-Entrega-Y-CI.md). La instrucción posterior de usar github.token resolvió el acceso y el checkout histórico; la [continuación CI](14-CI-Github-Token.md) y la [entrega remota](15-Entrega-Remota.md) registran las verificaciones y merges actuales. El cierre requiere todos los merges, checkpoint final y restitución verificada de los siete repositorios a PRIVATE.
