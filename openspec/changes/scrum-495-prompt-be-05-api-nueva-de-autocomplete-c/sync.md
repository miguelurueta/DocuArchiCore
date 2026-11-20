# Plan de impacto — SCRUM-495

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-495
- Change: `scrum-495-prompt-be-05-api-nueva-de-autocomplete-c`.
- PR Composition Strategy: `multi_repo_compatible_sequence`.
- Topology Template: `none` (seis repos con implementación y dependencias reales de proyecto).
- Orden: MiApp.DTOs → MiApp.Models → MiApp.Repository → MiApp.Services → DocuArchi.Api → DocuArchiCore.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint autenticado, binding local, DI modular y OpenAPI | pending | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | especificación, pruebas, evidencia, documentación y coordinación | done | https://github.com/miguelurueta/DocuArchiCore/pull/785 | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | sin cambio de contrato compartido | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | UI fuera de implementación autorizada | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/206 | pending | in_review |
| MiApp.Services | yes | implementation_required | caso de uso y errores propios de autocomplete | pending | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | consulta propia por plantilla y proyección documental acreditada | pending | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | criterios y resultados internos de búsqueda documental | pending | n/a | pending | todo |

## Operating Rule

Sólo implementation_required abre branch/commit/PR con diff funcional. Los PR satélite siguen planned; este refinamiento no los ha creado ni modificado sus checkouts. Core conserva PR #785 ya abierto. Abstractions/Web sin PR vacío. Local delivery development/final y validación runtime siguen pending.

## Dependency Resolution

BE-01/SCRUM-491 y BE-06/SCRUM-496 son capacidades ya integradas en los HEAD inspeccionados. No hay dependencia de PR abierto ni cambio de esa entrega; conservar dependencyResolution.entries vacío hasta una selección remota efectiva del flujo, sin inventar SHA de dependencia. La captura actual está en `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/inspeccion-fuentes-planificacion.json`. El grafo de `dependsOn` describe los seis nuevos PR del ticket según ProjectReference actual; no confundir ambas clases de dependencia.

## Traspasos y evidencia

Incluir expresamente en cada traspaso a repos hermanos `AGENTS.md`, `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08) y `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08), con enlace al coordinador, alcance, rutas de evidencia y commits revisados. No se heredan automáticamente. Leer `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Traspaso-Implementacion.md` para las obligaciones completas de código y pruebas, revisión por miembro/hash y revisión manual de tipos.

MySQL local sin Docker; React fuera de implementación y sólo prompt/contrato de integración separado. Sin escrituras/fixtures nuevos no autorizados. DOC local no añade CI ni certifica fidelidad de comportamiento. CI funcional requerido continúa aplicando: ventana PUBLIC autorizada durante publicación/merge y restaurar PRIVATE al concluir, sin eludir gates ni afirmar aprobado por límite de cuota.

## Avance local

Código de cinco repositorios implementado en checkouts aislados; 67 pruebas focales y 225 regresiones registradas. PR satélite, CI, merges, entrega final y cierre pendientes. La E2E real se registra por separado; no se certifica mediante esas pruebas controladas.


## Corrección de ubicación y estándar documental

Por instrucción del usuario, la documentación propia de SCRUM-495 se reubica en `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados`. Se corrige numeración, tabla técnica, resumen, requerimientos, pruebas y se agregan observabilidad, riesgos e inventario técnico de navegación. Las evidencias históricas conservan bytes/hashes y rutas de ejecución, resolubles mediante `Evidencias/reubicacion-documental.json`. Se actualizan referencias activas y destino de futuras evidencias del runner. Esta corrección documental no ejecuta otra E2E, no modifica datos/React y no aprueba los dos casos reales pendientes. La entrega development registrada pertenece al conjunto anterior y deberá verificarse nuevamente al continuar el flujo.

Validación posterior a reubicación: DOC local aprobado sin caché, 79 símbolos, cuatro diagramas canónicos, cuatro casos de uso y un endpoint. Se comprobaron 100 enlaces y 24 referencias ERR con hash; 38 evidencias históricas conservadas, incluida copia del reporte DOC previo. OpenSpec estricto y sintaxis del runner aprobados. Reporte vigente: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/revision-reubicacion-documental.json`. Acredita únicamente consistencia documental, sin renovar E2E ni entrega development.


## Continuación con documentación y prompts actualizados

Checkpoint local `e4936f6fa8b9a951448ab6d25cf514dd9da385eb` guarda reubicación documental y alineación FE-01/02/05. Entrega development renovada por el comando nativo y verificada: siete repositorios, build exitCode 0. La comprobación de configuración de sólo lectura vuelve a observar plantilla entrante 67 con marca 1 y saliente 69 con marca 0. No se ejecutó el ajuste propuesto. Se solicitaron autorización específica para ese cambio y un segundo contexto real autorizado; ambos siguen pendientes.

Evidencia de continuidad: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/continuidad-flujo.json`; entrega actual en `Evidencias/entrega-desarrollo-actualizada.json` y preflight en `Evidencias/configuracion-local-actual.json`. Los reportes de entrega/pruebas anteriores conservan sus fuentes y fechas históricas. El recibo nativo actual sustituye el estado histórico de entrega, sin convertir en aprobadas las E2E pendientes ni cambiar la revisión arquitectónica global. No se modifica React, no se publica/fusiona y no se cierra Jira antes de completar la aceptación exigida.


## Ajuste saliente autorizado y E2E real repetida

El usuario autorizó expresamente el ajuste exclusivo de la marca de plantilla saliente 69. Se verificó unicidad, tabla transaccional y ausencia de triggers UPDATE; transacción con una fila/columna afectadas, entrante 67 y todas las otras filas de configuración idénticas. El ajuste se conserva. No se modificaron documentos ni relaciones.

La E2E posterior ejecutó 30 casos reales de entrada/salida con login real, oráculo SQL, ambas identidades en GET de detalle, límites/hasMore, literales y errores; resultado del runner aprobado, correlación comprobada, snapshots iguales, host detenido y puerto cerrado. El reporte inicial permanece byte a byte y el nuevo es `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/e2e-real-entrada-salida.json`. Se completan 2.3/8.3/8.4: 61/67 tareas. La aceptación global y 8.5/8.8 siguen pendientes del segundo contexto real autorizado; no se publica/mergea/archiva ni cierra Jira por esta corrida de un único contexto.

## Continuación local del 19 de noviembre de 2026

Se repitieron las 67 pruebas focales con compilación del grafo aislado: todas aprobadas, sin omisiones. Se verificaron LEG, los 24 hashes ERR, las 38 evidencias históricas y OpenSpec estricto. La validación DOC renovada, comandos y fuentes se conservan en `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/continuidad-20261119.json`. Se corrigen el encabezado desactualizado de Plan-E2E y la fila BE-17; no se atribuye a esta continuación una nueva E2E real.

Configuración actual de sólo lectura: plantillas 67/69 activas con marca operativa; tres perfiles locales siguen representando un solo contexto. Se solicita el nombre o configuración local del segundo contexto autorizado para 8.5/BE-02. Las tareas 8.5/8.8 y de cierre permanecen pendientes: 61/67. La compilación local no acredita reconstrucción final ni Swagger del host, y tampoco confirma revisión arquitectónica global, PR/CI, merges o cierre Jira.

## Reconstrucción y Swagger locales posteriores

La reconstrucción nativa del workspace primario terminó con build completo PASS y advertencias generales de higiene/guard/doctor, sin errores. Se usaron los assets existentes sin sincronizar Git. La validación nativa posterior de Swagger, con SCRUM-495 explícito, pasó; host detenido y puerto cerrado. Se reutilizó el diagnóstico recién ejecutado y se verificó nuevamente la entrega development: siete repositorios con commits/huellas de fuentes idénticos antes y después. Evidencia y comandos: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/reconstruccion-swagger-20261119.json`.

Se registraron `dotnet_build/full_reconstruct` y `api_run/swagger_validate` mediante `validation:evidence`; `orchestrate:status` confirma PASS de la evidencia requerida para el HEAD coordinador `e4936f6fa8b9a951448ab6d25cf514dd9da385eb`. Es validación local development: no certifica CI ni entrega final sobre ramas integradas. El inventario ampliado de los dos archivos locales de configuración encontró seis perfiles de la misma cuenta/empresa/módulo. Continúan pendientes el segundo contexto real, 8.5/8.8, revisión global y las cuatro tareas de publicación/cierre; no se modifica su estado: 61/67.

## Preparación local de publicación

Se inspeccionaron los cinco checkouts satélite: limpios, con HEAD idénticos al manifiesto y diffs funcionales respecto de sus bases registradas. Se prepararon cinco textos locales de PR satélite y la actualización local del PR coordinador #785; cada texto incluye dependencias, commits revisados, evidencia disponible/pending y enlaces explícitos a AGENTS/LEG/ERR/DOC del coordinador. No se escribió en GitHub ni se crearon PR vacíos. Plan y manifiesto: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Preparacion-Publicacion.md` y `Evidencias/Preparacion-PR/preparacion-publicacion.json` dentro de esa carpeta.

Se restauró `opsxj:post-publish` en las tareas terminales 10.2..10.5 conforme a la plantilla original: siguen sin marcar, y se difieren únicamente al evaluar la precondición de publicación para evitar una condición circular. Las tareas 8.5/8.8 permanecen pendientes y sin diferir, y la revisión arquitectónica global conserva pending. Progreso sin cambios: 61/67. Antes de publicar debe guardarse el checkpoint final y renovarse la evidencia que deje de corresponder a sus fuentes; los borradores locales no sustituyen estos gates ni la ejecución de CI/merges/entrega final.

## Construcción del E2E de 8.5 y precisión de BE-02

Por aclaración de alcance, BE-02 comprueba cambio de usuario o contexto autenticado y fuente correcta sin reutilizar datos de otra sesión. No exige otra empresa ni datos diferentes para usuarios con la misma habilitación. Se alinearon D-12, tarea 8.5 y Plan-E2E; la casilla permanece pendiente.

Se incorporó el runner `Tools/e2e-agent/run-scrum495-contextos-real.cjs`, el escenario `src/scrum495CambioContexto.js`, dos archivos de pruebas y comandos npm. Secuencia A→B→consulta previa de A bajo B→A, oráculo por fuente, verificación de actor/correlación, snapshots y cierre de host. No hay cambios en C# productivo, React, permisos, datos ni APIs. Las pruebas controladas y la verificación SQL real del oráculo se registran por separado del recorrido live de 8.5. El preflight con los perfiles equivalentes disponibles no completa la tarea ni inicia API/login.

Guía y evidencia propias: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/E2E-8.5-Cambio-Contexto.md` y `Evidencias/construccion-e2e-8.5.json` dentro de esa carpeta. El runner exige entrega development vigente para los nuevos bytes de tooling antes del modo live. Las pruebas de construcción no renuevan automáticamente la entrega ni la validación del conjunto final; 8.5/8.8 y cierre siguen pendientes, 61/67.

## Perfil B localizado y ejecución real de 8.5 aprobada

Se localizaron 75 cuentas activas de Gestión, 68 con identidad de radicación; las configuraciones de pruebas existentes seguían usando una sola cuenta. Por lectura de cuentas/perfiles se seleccionó Gestión 140/radicador 25, misma empresa y módulo que A (141). Se preparó `.tmp/scrum495-perfil-b.local.json`, ignorado por Git, con referencia a `E2E_PASSWORD` y sin copiar su valor. No se crearon usuarios ni se cambiaron permisos. Sus capacidades de UI no son idénticas a las de A; la habilitación backend existente quedó confirmada por login y consultas reales.

Se guardó el checkpoint local `04ec57462d255620a10d219238fb4ad1d6e12af9` y se renovó/verificó la entrega development de siete repositorios, build exitCode 0, antes de iniciar la E2E Production. El recorrido real aprobó dos logins y cinco casos: A inicial (141), B (140), solicitud de A bajo B (140), retorno a A (141), y petición sin bearer (401). Oráculos y actores correlacionados correctos, snapshots iguales, host y puerto cerrados. Fuente: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/contexto-real-8.5.json` y `Evidencias/perfil-b-e2e-8.5.json` en esa carpeta.

Se completan 8.5 y 8.8 con la matriz BE/FE por frontera y `Evidencias/aceptacion-e2e.json`: 63/67. La revisión arquitectónica global conserva pending; publicación, CI, merges, entrega final y cierre Jira no se ejecutaron. Los gates ligados a HEAD anteriores y los textos de PR previos deberán renovarse al preparar la publicación del conjunto final. Las nuevas evidencias y documentación posterior al checkpoint permanecen locales.

## Continuación del flujo tras aceptación de 8.5

El usuario solicita continuar el flujo. Se prepara el checkpoint final de aceptación y se actualizan los seis textos de PR, conservando los anteriores como evidencia histórica. Se reabre la revisión global de fuentes, contratos HTTP/errores, legibilidad y documentación; los controles de reconstrucción/Swagger deben renovarse para el checkpoint actual antes de publicar. No se marca publicada ninguna fila por esta preparación.