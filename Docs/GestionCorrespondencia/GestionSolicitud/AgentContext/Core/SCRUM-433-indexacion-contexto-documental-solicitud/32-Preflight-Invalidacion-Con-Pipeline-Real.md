# Preflight de invalidación con restricciones reales

Continuación de9.9 tras el caso31. La autorización de mutación anterior se limita aCONTABIL16166 y no se extiende a otros originales. Se buscan candidatos con referencias existentes y contexto completo de hasta200documentos; las decisiones se contrastan con el pipeline real antes de proponer nuevas mutaciones.

Se reutilizan el host/login y el driver existentes con `--preflight-invalidation`: consulta HTTP del contexto actual, JWT normal validado y `AddStorageEngine` productivo para resolver `IStorageDeleteRestrictionPipeline`. Se ejecutan únicamente sus lecturas/evaluación. No se invoca el caso de uso de eliminación, la transacción ni la fase física, ni se genera un índice nuevo o una extracción. La matriz evalúa el módulo correspondiente al contexto y conserva causas/códigos reales; no selecciona un módulo alternativo para eludir restricciones.

Fuente inicial: CORRESPO10077,contextoWorkflow1142/9,radicado2600466700160 yactor136. Tiene una fila documental y asociaciones con fragmentos en el índice existente. Las condiciones actuales y el resultado del pipeline aún deben acreditarse. La presencia de inventario/producción impide dar por aprobada la eliminación solo por su pequeño contexto.

Se añade el contexto real Workflow832/9,radicado2300466700003,documentos9701/9702. Las consultas HTTP deben acreditar un documento en el primer contexto y dos en el segundo. La matriz de restricciones usa los JWT normales de136 y141,máximo tres documentos/seis evaluaciones,con SourceModule=WORKFLOW. La eventual operación administrativa y la lectura del contexto pueden corresponder a actores distintos; ambos deben conservar sus permisos actuales. No se emiten tokens sintéticos ni se suplanta una cuenta.

Comando: `node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --preflight-invalidation`.

Estado: **preflight ejecutado y aprobado como diagnóstico de solo lectura**; no acredita mutaciones. Doce reglas productivas,seis combinaciones documento/actor,cuatro HTTP y filas originales intactas.

## Resultado de las restricciones

| Documento/actor | Resultado | Causa |
|---|---|---|
| CORRESPO10077/136 | Rechaza | DELETE_FORBIDDEN_OWNER |
| CORRESPO9701/136 | Rechaza | DELETE_FORBIDDEN_OWNER |
| CORRESPO9702/136 | Rechaza | DELETE_FORBIDDEN_OWNER |
| CORRESPO10077/141 | Permite según preflight | Sin errores en las12reglas |
| CORRESPO9701/141 | Rechaza | DELETE_FORBIDDEN_OWNER |
| CORRESPO9702/141 | Rechaza | DELETE_FORBIDDEN_OWNER |

Solo10077con141permite el borrado en las condiciones actuales. Los tres rechazos de136y los de141sobre9701/9702son DELETE_FORBIDDEN_OWNER; no se cambió propiedad ni permisos. Para10077no se encontró firma,versión firmada,compartido activo ni expediente cerrado. HasProduccionRecord=true no equivale a HasRadicadoRelacion=true: el segundo indicador de esa regla consulta ra_pro_relacion_rad_interno; se respetan los repositorios reales.

El primer intento `scrum433-e2ed-f51ca6f6d3814bdaa198720bdb26f359` se detuvo con403porque el runner impuso WORKFLOW_INBOX para832. Se corrigió la entrada para reutilizar el request exacto del fixture multipágina,sin ese modo impuesto. La segunda llamada fue autorizada y acreditó inventario completo de dos documentos. Ese primer403no se presenta como revocación real de permisos.

## Baseline de10077confirmada

La E2E existente volvió a extraer/indexar10077sin modificarlo: contexto44ready,intención33completed,padre263/OCR156ready,un fragmento/173caracteres,página1.4casos/10HTTP,SQL independiente y hashes PDF/XML actuales aprobados; política restaurada yhost propio detenido. La admisión/reconciliación del índice usó el driver interno habitual; no se afirma recuperación automática por lease en esta baseline,porque ese modo no estaba activado en el fixture.

[Restricciones reales](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/preflight-restricciones-reales.json), [comando](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/commands.json), [entradas](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/entradas-http.json), [salidas](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/salidas-http.json), [driver](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/Indexador/preflight-invalidation/resultado.json), [tablas anteriores](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/tablas-antes.json), [tablas posteriores](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-a7078bc9f4f94371b4564af3eaf48674/tablas-despues.json). Los12nombres de regla y sus órdenes están en la matriz.

[Baseline: comando](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/commands.json), [entrada del indexador](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/entrada-indexador-pending.json), [entradas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/entradas-http.json), [salidas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/salidas-http.json), [índice ready](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/Indexador/ready-policy-disabled/resultado.json), [recorrido](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/resumen-recorrido.json), [SQL/archivos verificados](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2210cbf6d0e6423686ea9d89a54b9a9e/verificacion-sql-baseline10077.json), [consultas de solo lectura](Sql/consulta-baseline-CORRESPO-10077.sql).

[Resultados y límites](Evidencias/Preflight-Invalidacion/resultados.json), [TRX focal](Evidencias/Preflight-Invalidacion/regresion-focal.trx). Build sin errores;57focales aprobadas/0fallos y11modos del runner verificados sin conexiones. Las baterías anteriores solapan esta focal: no se suman.39archivos productivos sin cambios; incremento solo en pruebas/runner/documentación.

El [plan33](33-Plan-Invalidacion-Real-CORRESPO-10077.md) deja acotado el siguiente caso. El documento permanece intacto y su mutación requiere autorización específica distinta de16166.9.9sigue abierta; no se declara publicación,CI,merge ni cierre.
