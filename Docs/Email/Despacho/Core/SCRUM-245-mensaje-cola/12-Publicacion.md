# Cierre de publicacion SCRUM-245 — 2026-10-28

Conciliacion canonica ejecutada: `opsxj:orchestrate:publish SCRUM-245 -Resume -NonInteractive -Output json` devolvio `ready` y seis acciones `merged`. `Assert-OrchestrationState` valido el JSON real antes de conciliar. Evidencia: `publication-resume-evidence.json` del cambio.

Estado verificado: seis PR mergeados, seis repositorios PRIVATE y Jira **Finalizado** (categoria Done). Core #752 se mergeo como `48a46f0eef4a6ac06455eb41ca236ca0fb62b4e8`. CI funcional completo: [40782826483](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40782826483). CI del commit final de aprobacion: [40783574422](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40783574422), intento 2 correcto; el primer intento de los jobs finales fue detenido por facturacion al vencer la ventana publica.

Se corrigio exclusivamente el lockfile de TramiteDiasVencimiento.Tests tras NU1004. Su restore bloqueado y nueve pruebas documentales pasaron localmente y en CI. En Windows local se acortaron las rutas de entrada y salida para superar MAX_PATH; no se cambiaron las aserciones ni la configuracion del sistema.

Evidencia versionada de cierre: `openspec/changes/scrum-245-mensaje-envio-a-cola-servicio-email-serv/closure-evidence.json`. El estado de orquestacion usa los valores canonicos en minusculas y declara resolvedAtUtc/purpose. Los reportes previos que siguen debajo son cortes historicos, no el estado vigente.

Persisten los limites aceptados: segunda empresa HTTP excluida por el usuario; no se envio correo real ni se activaron Workers. Disponer los tres EN_COLA historicos antes de activar el consumidor. La validacion documental comprueba estructura y correspondencia con el codigo, no fidelidad funcional completa ni cobertura universal.

---

# Preparacion de publicacion SCRUM-245 — 2026-10-28

El usuario autorizo commit, PR, merge y cierre Jira. Se prepara una entrega revisable sobre main actualizado en seis worktrees aislados, rama `scrum-245-publicacion-validada`. Se conserva el trabajo original y el PR antiguo Core #621, que tiene conflictos. No se publica indiscriminadamente el historial mezclado de SCRUM-242/244.

## Compatibilidad preservada

Se conserva la sobrecarga obsoleta SolicitarEnvioAsync sin empresa de main; delega con empresa cero y se rechaza antes de repositorio/cola. El parametro ct sigue siendo opcional en la sobrecarga con empresa. `EMAIL_COMPANY_REQUIRED` conserva el codigo publico existente en main. La transaccion de tres entidades reutiliza DapperCrudEngine.Dispatch.cs de main, sin sustituir el motor SQL compartido. El modelo configura nombre_remitente y demas columnas espanolas acordadas; exige despliegue coordinado y esquema compatible, sin ejecutar migraciones aqui.

Inventario renovado contra los ensamblados de esta integracion: 61 tipos, 598 simbolos. Se mantienen nueve archivos requeridos (ocho Mermaid y un esquema textual) y el soporte SatelliteRoot existente en main. Las evidencias anteriores describen su snapshot historico, no sustituyen esta validacion.

## Bloqueos reales de merge y cierre

1. GitHub Actions: el run 40674759254 de 2026-10-28 contiene la anotacion «The job was not started because recent account payments have failed or your spending limit needs to be increased». Se debera confirmar CI verde sobre los SHA finales; no se autoriza cambiar visibilidad, facturacion ni omitir controles.
2. La norma vigente de main, AGENTS.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md, exige evidencia ERR-01..ERR-08 antes de aprobar cambios de errores API. Falta evidencia completa de causa entre capas, metadatos tecnicos seguros, HTTP Production, sanitizacion y correlacion observable de esta entrega. Se declara apiErrorReview pendiente; no se fabrican ocho PASS.

Los PR son borradores para revision, no publicacion aprobada por opsxj. No se ejecuta orchestrate:publish/archive con overrides, no se hace merge administrativo y Jira permanece En revision mientras los bloqueos no se resuelvan. El E2E opcional de otra empresa sigue excluido y no se reabre. Los tres EN_COLA historicos requieren disposicion antes de habilitar Workers; no se alteran.

## Evidencia de integracion

La API integrada compila sin errores. La suite completa MySQL desechable aprobo 128 pruebas, 0 fallidas, 2 opt-in omitidas (130 total). Los escenarios HTTP/DB/Azure originales conservan evidencia separada y no se presentan como reejecutados en esta preparacion. La regresion adicional de compatibilidad y las pruebas Node se registran con sus resultados reales antes del commit coordinador.

Los SHA, PR, evidencias locales y estado remoto se registran en `publication-record.json` del cambio. La carpeta de trabajo local es `.tmp/scrum245-publication/`; no se incluye en ningun commit. No se enviaron correos reales, no se cambiaron credenciales ni bases habituales.


## Resultados y PR satelite verificados

Solucion completa: 0 errores; API: 0 errores; probe: 0 errores. Filtro posterior de compatibilidad/documentacion: 10 aprobadas. Node documental con las pruebas de SCRUM-472 conservadas: 23 aprobadas. Diagnostico login offline: 4 aprobadas. Estas ejecuciones se solapan y no se suman como una suite nueva.

- MiApp.Models: https://github.com/miguelurueta/MiApp.Models/pull/138 — commit `0e9d597283226063b0a78cc607a953beaac04341`; borrador, sin merge.
- MiApp.DTOs: https://github.com/miguelurueta/MiApp.DTOs/pull/203 — commit `0812bc5c22c6f07643b09cdaf531062e46862cd8`; borrador, sin merge.
- MiApp.Repository: https://github.com/miguelurueta/MiApp.Repository/pull/217 — commit `fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9`; borrador, sin merge.
- MiApp.Services: https://github.com/miguelurueta/MiApp.Services/pull/328 — commit `9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a`; borrador, sin merge.
- DocuArchi.Api: https://github.com/miguelurueta/DocuArchi.Api/pull/255 — commit `fb817bed74e51fdb2d5ff2123fb177beb620e891`; borrador, sin merge.

Evidencia: [suite MySQL](Evidencias/scrum245-publication-mysql-2026-10-28.trx), [compatibilidad/documentacion](Evidencias/scrum245-publication-compatibility-2026-10-28.trx), [Node](Evidencias/scrum245-publication-node-2026-10-28.log). No equivale a CI remota verde ni revision ERR aprobada.


## Snapshot de revision y manifiesto final

Commit funcional coordinador: `3951b7d4ea938a836770556f4da3876696e29548`. El conjunto revisable de siete repositorios queda fijado en `publication-manifest.draft.json`. Es un manifiesto de borrador, no build-manifest.json final: las dependencias aun son PR abiertos y el contrato prohibe tratarlas como dependencias finales aprobadas. El manifiesto final/reconstruccion remota se preparara tras cumplir el orden de merge y sus gates o una rama de integracion formalmente aprobada. No se elude ese control.

Los enlaces de trazabilidad a repositorios hermanos se fijan a sus commits reales en GitHub. El registro publicado distingue el commit funcional de los commits posteriores de metadatos. Jira no se cerro.


## Estado remoto final observado

PR coordinador: [Core #752](https://github.com/miguelurueta/DocuArchiCore/pull/752), borrador sin conflictos. Su [run 40769906404](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40769906404) fallo antes de ejecutar jobs por pagos recientes fallidos o limite de gasto. La misma anotacion se confirmo en Services #328. No se declara CI verde ni se confunde MERGEABLE con aprobacion. Los seis PR permanecen borradores y Jira En revision; no hubo merge ni cierre.

La revision pendiente no es solo completar un JSON: debe adecuarse y probarse el manejo de errores/cadena de causa conforme a ERR-01..08, con respuesta Production y correlacion observable. No se declaran PASS inexistentes.


## Revision de errores previa a publicacion

El usuario autorizo la ventana temporal PUBLIC de los seis repositorios para ejecutar CI y mergear, con restauracion PRIVATE al finalizar. La ventana aun no se ha abierto.

Se conserva la causa primaria interna en EmailRepositoryDiagnostic, excluida de JSON por System.Text.Json y Newtonsoft.Json. EmailFailureDiagnostics proyecta Stage, Operation y causas tecnicas conocidas mediante valores controlados; una causa desconocida no adquiere el codigo de un fallo secundario. El rollback fallido se conserva separado. Las consultas y escrituras de correo desactivan la auditoria generica de SQL. Controller y Service mantienen el mismo requestId aun sin listener de Activity. Los codigos HTTP y de negocio existentes se conservan; los metadatos son aditivos.

Las pruebas Production usan Kestrel, autenticacion sintetica y Controller/Service/Repository reales. Incluyen error MySQL 1146 contra base desechable, timeout, causa desconocida extensa, respuesta fallida sin excepcion y rollback secundario simulado. No demuestran por si solas la configuracion completa de autenticacion del despliegue ni un fallo fisico real de rollback. El validador estructural tampoco demuestra cobertura funcional completa.

Resultado actualizado: suite MySQL desechable 137 correctas, 0 fallos, 2 optativas omitidas (139 total). Suite Node de documentacion: 23 correctas, 0 fallos. Evidencias: `Evidencias/scrum245-publication-err-mysql.trx` y `Evidencias/scrum245-publication-err-node.log`. La primera ejecucion Node tuvo dos timeouts al compartir recursos con MySQL; repetida sin concurrencia paso sin cambios en sus aserciones. CI remota y merges siguen pendientes.
