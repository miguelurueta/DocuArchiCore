# SCRUM-487 — Revisión local de la combinación principal485+487

Revisi?n hist?rica anterior a D-07. Los resultados y el inventario vigentes est?n en [14](14-E2E-Actividad-Virtual-Y-Continuidad.md) y documentaci?n-local/contrato actualizados. Las cifras610s?mbolos/cuatrodiagramas correspond?an a la revisi?n anterior.

Fecha: 2026-11-05. Integración y caso autorizado verificados localmente; revisión global y publicación pendientes. Las evidencias del worktree anterior se conservan separadas.

## Pruebas nuevas de la compilación principal

| Ejecución | Aprobadas | Fallidas | Omisiones |
|---|---:|---:|---:|
| Workflow/Terminar sin integración física |508 |0 |0 |
| Integración Workflow MySQL local |31 |0 |0 |
| Alta/toma/fechas/modalidad Radicación |242 |0 |11 |
| Reejecución específica de esas11con conexión local explícita |11 |0 |0 |
| Casos únicos finalmente aprobados |**792** |**0** |**0 pendientes de esas11** |

Las11omisiones iniciales requerían SCRUM485_LOCAL_MYSQL_CONNECTION_STRING. Se habilitó únicamente en memoria y se ejecutaron esos casos, sin repetir toda la suite. Verifican expediente, referencias, rollback Q04 y traspaso Workflow en esquemas efímeros propios, sin Docker ni cambios al radicado del usuario. Las31pruebas Workflow utilizan SCRUM379_MYSQL_ADMIN_CONNECTION_STRING para sus propios esquemas. Las conexiones no se registran.

Resultados con comandos reales, casos y hashes TRX: [508 Workflow](Evidencias/integracion-principal-workflow.json), [31 MySQL](Evidencias/integracion-principal-mysql.json), [242 Radicación/omisiones iniciales](Evidencias/integracion-principal-radicacion.json) y [11 SQL recuperadas](Evidencias/integracion-principal-radicacion-sql.json). La compilación conservó avisos de nulabilidad/dependencias previos; no se migraron paquetes ni se hizo limpieza general de advertencias.

## ERR y LEG

Se inspeccionaron los cambios, propagación tipada y aserciones de los tests HTTP Production: código/mensaje/diagnóstico, causas conocidas/desconocidas y fallos sin excepción, correlación cabecera/log, secretos/sentinelas, sanitización antes del truncado y causa secundaria de rollback. Sus ejecuciones forman parte de508/508 y de las pruebas físicas. architecture-review.json.apiErrorReview conserva ocho requisitos con hashes y comando actual. Aplica al POST existente, no migra el GET de política ni otras APIs.

Los14archivos integrados aprobaron34miembros LEG: español/XML/Async y excepciones de compatibilidad individuales, contrastadas con código y hashes vigentes. El analizador global también incluye cambios locales previos del controller GET de política y conserva **siete hallazgos ajenos al delta487**; no se declara ese gate global aprobado ni se modifica aquel componente para ocultarlos. Evidencia: [LEG487](Evidencias/integracion-legibilidad-alcance487.json) y [resultado global](Evidencias/integracion-legibilidad-global-con-pendientes.json).

## Documentación local

Roslyn y Mermaid validaron17archivos,610símbolos, cuatro diagramas requeridos y siete casos documentados. Un snapshot de solo lectura dentro del coordinador conserva exactamente los bytes de las fuentes principales, verificados por SHA256. El repo-map permite resolver allí las referencias sin escribir auxiliares en los hermanos; usa DLL actuales de la API principal cuando están disponibles y dependencias locales compatibles para el resto.

El HEAD detectado por el analizador para esos snapshots pertenece al coordinador contenedor, no al satélite: la procedencia real son los hashes/rutas originales y el contexto multi-repo. Se actualizó sourceDigest tras contrastar el código y sus referencias. No quedan símbolos documentales del alcance sin revisar; las seis variantes E2E restantes permanecen como aceptación runtime pendiente. El PASS estructural no acredita fidelidad completa ni cobertura global.

```text
python .tmp/integracion487-local/preparar-snapshot-documental.py
node Tools/documentation-tests/validate-local.mjs --config Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/documentation-local.json --repo-map .tmp/integracion487-local/documentation-repo-map.json --report .tmp/integracion487-local/documentation-local-integrada.json --refresh
```

[Resultado documental](Evidencias/integracion-documentacion-local.json) y [correspondencia del snapshot](Evidencias/integracion-documentacion-snapshot.json). No se agregó CI.

## Preservación y límites

Se respaldaron los archivos afectados, se aplicó únicamente el delta487 y se verificaron27archivos locales ajenos con SHA256 conservado. ProjectReference recompiló los hermanos principales; la E2E identificó las DLL nuevas y coherentes con sus salidas. [Archivos aplicados](Evidencias/integracion-archivos-aplicados.json) y [resumen consolidado](Evidencias/integracion-principal-resumen.json).

El [caso0128](11-Integracion-Principal-Y-Flujo-0128.md) completó Flujo Normal1 y conserva aceptación visual del usuario pendiente. No se ejecutaron otras seis variantes iniciales, SQL Server físico ni demás escenarios que requieren aprobación individual. No se certificó entrega externa de correo ni se modificó React, SCRUM-488, SCRUM-489 o RQ-28. La integración queda local y sin commit/push/merge; revisión arquitectónica global pending y sin promesa de cero regresión universal.
