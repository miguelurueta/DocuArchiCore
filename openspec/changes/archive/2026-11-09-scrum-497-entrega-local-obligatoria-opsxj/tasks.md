## 1. Contratos y planificación

- [x] 1.1 [S] Registrar política requerida en estados nuevos y leer estados anteriores sin conceder PASS. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-01, RQ-01. Verificación: pruebas de estado e idempotencia de new.
- [x] 1.2 [M] Resolver solicitudes de entrega desde catálogo, snapshots y manifiesto. Área/archivos: `Tools/jira-open/local-delivery.cjs`. Origen: D-02, RQ-02. Verificación: fixtures rechazan destinos y remotos inválidos antes de escribir.

## 2. Conciliación local

- [x] 2.1 [M] Preparar combinaciones de índice y árbol conservando archivos nuevos y versiones ya integradas. Área/archivos: `Tools/jira-open/local-delivery.cjs`. Origen: D-03, RQ-03. Verificación: repos Git temporales con modificaciones parciales y colisiones.
- [x] 2.2 [M] Respaldar y aplicar avances directos con journal y exclusión de ejecuciones concurrentes. Área/archivos: `Tools/jira-open/local-delivery.cjs`. Origen: D-03/D-04, RQ-03/RQ-04. Verificación: reanudación tras interrupción no duplica respaldos ni pierde cambios.
- [x] 2.3 [M] Detectar modificaciones concurrentes antes de continuar operaciones guardadas. Área/archivos: `Tools/jira-open/local-delivery.cjs`. Origen: D-04, RQ-04. Verificación: edición posterior bloquea sin sobrescritura.

## 3. Verificación y puntos de entrada

- [x] 3.1 [M] Compilar desde destinos habituales y emitir recibo ligado al digest efectivo. Área/archivos: `Tools/jira-open/local-delivery.cjs`. Origen: D-04/D-05, RQ-05. Verificación: fallo de build y digest obsoleto impiden verificación.
- [x] 3.2 [S] Exponer checkpoint explícito development/final y acción de reanudación. Área/archivos: `Tools/jira-open/opsxj.ps1`, `package.json`. Origen: D-02/D-04, RQ-02/RQ-04. Verificación: CLI local devuelve estado y código correcto sin Jira externo.
- [x] 3.3 [M] Exigir recibo vigente antes del arranque gestionado de API. Área/archivos: `Tools/jira-open/api-run.ps1`. Origen: D-05, RQ-06. Verificación: no se crea proceso cuando falta recibo o hay selección ambigua.

## 4. Cierre y observabilidad

- [x] 4.1 [M] Ejecutar el guard final antes de cerrar Jira y conservar recursos cuando hay pendientes. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-06, RQ-07. Verificación: prueba de orden acredita cero cierre Jira ante fallo local.
- [x] 4.2 [S] Aplicar el guard a jira-done de cambios orquestados asociados. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-06, RQ-07. Verificación: cierre directo no omite el guard.
- [x] 4.3 [S] Mostrar entrega local separada del estado remoto manteniendo resume de solo lectura. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-06, RQ-07. Verificación: status no muta repositorios y reporta entrega pendiente.

## 5. Regresión y evidencia

- [x] 5.1 [M] Cubrir el motor con Git real y remotos bare locales sin red. Área/archivos: `Tools/jira-open/test-local-delivery.cjs`. Origen: D-02/D-03/D-04/D-05, RQ-02/RQ-03/RQ-04/RQ-05. Verificación: node --test con resultados por escenario.
- [x] 5.2 [M] Actualizar regresión del orquestador y suite para la nueva condición de cierre. Área/archivos: `Tools/jira-open/test-opsxj-*.ps1`, `test-opsxj-orchestrated-suite.ps1`. Origen: D-01/D-05/D-06, RQ-01/RQ-06/RQ-07. Verificación: suites focales pasan sin llamadas remotas reales.
- [x] 5.3 [S] Documentar operación, recuperación, límites y resultados en carpeta propia identificada por SCRUM. Área/archivos: `Docs/Architecture/orquestador/Core/SCRUM-497-entrega-local-obligatoria`. Origen: D-04/D-05/D-06, RQ-04/RQ-05/RQ-07. Verificación: enlaces reales, evidencia sanitizada y hashes de fuentes vigentes; LEG/ERR no aplicables por tooling sin C# ni contratos HTTP.
- [x] 5.4 [S] Validar OpenSpec y revisar el diff final con tareas actualizadas. Área/archivos: `openspec/changes/scrum-497-entrega-local-obligatoria-opsxj`. Origen: D-01..D-06, RQ-01..RQ-07. Verificación: openspec validate --strict y git diff --check.

## 6. Integración autorizada

- [x] 6.1 [S] Asociar SCRUM-497 y conservar el historial al reorganizar documentación. Área/archivos: `Docs/Architecture/orquestador/Core/SCRUM-497-entrega-local-obligatoria`, artefactos OpenSpec. Origen: D-01/D-06, RQ-01/RQ-07. Verificación: clave real, mapa de rutas y hashes originales conservados.
- [x] 6.2 [S] Conectar las pruebas nuevas al job existente de tooling con el SDK fijado. Área/archivos: `.github/workflows/opsxj-tooling-tests.yml`. Origen: D-05/D-06, RQ-05/RQ-06/RQ-07. Verificación: el job invoca motor, cierre, estado y arranque gestionado.
- [x] 6.3 [S] Corregir la identidad de rutas largas/8.3 de Windows detectada por CI. Área/archivos: `local-delivery.cjs`, registro de binding en `opsxj.ps1` y regresión de estado. Origen: D-02/D-04, RQ-02/RQ-04. Verificación: reproducción con alias corto real, 31/31 casos del motor y controles de pertenencia conservados; el fallo CI original permanece en Historial.
- [x] 6.4 [M] Conservar gitlinks históricos intactos y verificar la entrega en los checkouts reales. Área/archivos: `local-delivery.cjs`, `test-local-delivery.cjs`, evidencia propia. Origen: D-02/D-03/D-04/D-05, RQ-02/RQ-03/RQ-04/RQ-05. Verificación: casos de enlace intacto, índice modificado y trabajo anidado incluso con diff.ignoreSubmodules=all; 34/34 casos, compilación real y comparación de índice/árbol con respaldos privados.
- [x] 6.5 [S] Mantener vigente el recibo ante conversiones LF/CRLF y revalidar el contexto materializado antes de declarar éxito. Área/archivos: `local-delivery.cjs`, `test-local-delivery.cjs`, evidencia real. Origen: D-04/D-05, RQ-04/RQ-05. Verificación: formato equivalente aceptado, edición y actualización efectiva de herramientas rechazan un contexto anterior, reintento recuperable, 36/36 casos y verificación CLI independiente sobre los siete destinos.
- [x] 6.6 [S] Vincular el guard de api-run con el proyecto efectivo de arranque. Área/archivos: `api-run.ps1`, `local-delivery.cjs` y sus pruebas. Origen: D-05, RQ-06. Verificación: un proyecto de una copia aislada se rechaza aunque exista recibo habitual válido; el proyecto habitual se acepta con selección automática o IssueKey; 14/14 controles de arranque y 37/37 casos del motor.

- [x] 6.7 [S] Añadir la ficha Jira requerida por el gate de archivo y enlazar el contrato canónico sin duplicar sus reglas funcionales. Área/archivos: specs/jira-scrum-497/spec.md y documentación propia. Origen: RQ-01/RQ-07, TR-497. Verificación: ficha revisada, referencias al contrato y evidencia real, validación OpenSpec antes del archivo.
