# Consolidación de publish y diagnóstico de CI

Ampliación solicitada el 26 de octubre de 2026. Número SCRUM pendiente de asignación por el usuario. Implementación en DocuArchiCore, sin cambios en repositorios satélite. Antecedente: [observabilidad por invocación](../Observabilidad-Publish-Opcional/README.md). Se preservan sus capturas y evidencia histórica. Diseño y requisitos D-07..D-10/RQ-07..RQ-08 en el [change](../../../../../openspec/changes/opsxj-observabilidad-publish-opcional/design.md). ERR-01..08 no aplica: no hay cambios de APIs de producto ni de contratos de errores.

## Uso

La opción existente genera además un consolidado local, sin consultas remotas adicionales:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive -MeasurePublish
```

Para incluir historial real de CI, usar `-MeasurePublishCi` (implica medición). Admite también los modos existentes Resume y AutoMerge, con sus autorizaciones y gates originales:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive -Resume -MeasurePublishCi
```

Para enriquecer una corrida existente, sin ejecutar publish:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:publish:report -- --repo-root D:/ruta/DocuArchiCore --issue SCRUM-472 --collect-ci
```

Sin `--collect-ci` solo consolida capturas locales. Requiere Node, Git y, para lectura remota, `gh` autenticado con acceso a Actions/PR de los repositorios. El propietario se resuelve desde origin de GitHub; se asume el mismo propietario para los repositorios conocidos del coordinador. No descarga logs ni cambia repositorios, PR, workflows, visibilidad o Jira.

## Salida y lectura correcta

Cada consolidado crea `.tmp/opsxj-publish-measurements/<ISSUE>/summary-<ms>-<GUID>/summary.json` y `summary.md`. Se rechazan rutas fuera del repo, enlaces/reparse points y salida no ignorada o rastreada por Git. Capturas corruptas se omiten con cobertura explícita. No hay puntero mutable compartido.

- Ventana observada: primera captura hasta última finalización disponible en ese workspace. No equivale a duración total del ticket.
- Actividad publish: unión de intervalos de las sesiones; incluye parte del coste del observador original y excluye preflight/lock y consolidación.
- Cola: `job.created_at` hasta `started_at`; ejecución: `started_at` hasta `completed_at`. Ausencias quedan desconocidas. Se conservan tiempos individuales y uniones intersectadas con la ventana.
- CI fuera de publish: unión de cola/ejecución comprobadas fuera de los intervalos publish. El resto queda sin clasificar; no se atribuye automáticamente a CI o a trabajo humano. Cola y ejecución pueden solaparse entre jobs y no se suman.
- Fallos por run/intento: deduplicados. Se separan de decisiones repetidas `ci_failed` del gate y errores de invocación. Intentos cancelados/omitidos conservan su conclusión, sin declararlos exitosos o fallidos.
- Step fallido: número, job ID y categoría controlada (`dependencies`, `build`, `tests`, `validation`, `setup`, `unknown`). El nombre del job se guarda como fingerprint. No se persisten nombres libres, mensajes, logs ni anotaciones. La categoría localiza el fallo; no prueba su causa raíz.
- Recuperación: desde cierre de intento fallido hasta cierre del siguiente éxito del mismo run. Correcciones en otros runs conservan identidad/commit pero no se correlacionan por inferencia.

Se buscan runs de commits de los PR y todos los intentos de runs observados o descubiertos. Límites: 45 segundos, 100 peticiones GET, 10 páginas de 100 entradas por colección, 20 intentos por run y 1000 sesiones locales (4 MiB por captura, 32 MiB acumulados). En el comando independiente se puede ampliar el presupuesto con `--max-seconds 240 --max-requests 500` (máximos admitidos: 300 segundos y 500 peticiones); el wrapper mantiene su presupuesto acotado de 45 segundos. Acceso denegado, historial eliminado, límite de API o timestamps ausentes producen cobertura parcial/desconocida; los conteos son observados y solo incluyen intentos que intersectan la ventana, no garantía de historial completo. Los fallos de arranque sin jobs pueden no tener ubicación del step. `jobsComplete` distingue colección incompleta de jobs de una lista vacía recuperada correctamente.

El JSON informa peticiones reales intentadas, tiempo de colección y límites aplicados. La colección es posterior a publish y ese coste se declara aparte. Fuentes oficiales: [runs e intentos](https://docs.github.com/en/rest/actions/workflow-runs) y [jobs por intento](https://docs.github.com/en/rest/actions/workflow-jobs). Los valores sin timestamp no se estiman a partir de diferencias entre consultas.

La generación es posterior a la captura por invocación. Sus errores no sustituyen el resultado de publish. El wrapper conserva stdout JSON y código de salida nativo; las advertencias usan códigos controlados.

## Verificación

Pruebas reproducibles: `npm.cmd --prefix Tools/jira-open run opsxj:test-publish-report`, `opsxj:test-publish-measurement` y `opsxj:test-orchestrate-publish`. Evidencia de esta ampliación en `validation.json`; reporte real de SCRUM-472 separado de los tests offline. No acredita despliegue ni cambios de políticas de merge.

Resultado real: [consolidado SCRUM-472](evidence/SCRUM-472-summary.md), [datos](evidence/SCRUM-472-summary.json). Ventana de 1 h 33 min 42 s, publish activo 4 min 13 s y CI comprobado fuera de publish 40 min 44 s; quedan 48 min 45 s sin clasificar. Dentro de la ventana se observaron 12 intentos fallidos y 7 reintentos; la lectura de 93 peticiones terminó sin errores de colección para los runs descubiertos. El diagnóstico identifica steps/categorías disponibles y declara los casos sin ubicación. Pruebas: 13 escenarios del consolidado, 12 del wrapper y regresión de publicación aprobados, además de validación OpenSpec estricta.
