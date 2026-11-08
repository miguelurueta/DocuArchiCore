# SCRUM-490 — Matriz operativa adicional, resultados uno a uno

Autorización del usuario: «continua con todas las pruebas necesarias una a una memuestras los resultados». Se ejecutó cada caso y se comunicó su resultado antes del siguiente. API completa en Production, autenticación real y DA/WF operativas; sin simular servicios. Sólo fixtures propios. Se conservan cuerpos HTTP exactos, metadatos, lecturas de BD y snapshot/hash del arnés realmente ejecutado por caso. Las URLs de descarga con token permanecen privadas.

| Caso | Resultado | Comprobaciones | HTTP | Evidencia |
|---|---|---:|---|---|
| Segunda alta con activo | PASS | 9 | 400 esperado | [Cuerpo real](Evidencias/MatrizOperativa/active-rejection/alta-rechazada-por-activo-body.json) |
| Preparar cuenta con fixture propio | PASS | 9 | 200 | [Envío real del estado 311](Evidencias/MatrizOperativa/prepare-account/enviar-fixture-propio-a-pendiente-body.json) |
| Documental con flujo definido | PASS | 46 | 12 × 200 | [Alta](Evidencias/MatrizOperativa/workflow-flow/alta-body.json), [resultado/BD](Evidencias/MatrizOperativa/workflow-flow/resultado-real.json) |
| Soporte sin Workflow | PASS | 41 | 12 × 200 | [Alta](Evidencias/MatrizOperativa/support-no-workflow/alta-body.json), [almacenamiento](Evidencias/MatrizOperativa/support-no-workflow/almacenar-documento-body.json) |
| Workflow directo | PASS | 14 | 2 × 200 | [Alta real](Evidencias/MatrizOperativa/workflow-direct/alta-workflow-directo-body.json) |
| Flujo inexistente, rechazo inicial | PASS funcional | 6 | 400 esperado | [Respuesta anterior a la corrección](Evidencias/MatrizOperativa/invalid-flow/alta-flujo-inexistente-body.json) |
| Resolver y descargar PDF propio | PASS | 5 | 2 × 200 | [Resultado con hashes](Evidencias/MatrizOperativa/document-download/resultado-real.json), [PDF descargado](Evidencias/MatrizOperativa/document-download/documento-descargado.pdf) |
| Contrato del rechazo corregido | PASS | 10 | 400 esperado | [Respuesta posterior a la corrección](Evidencias/MatrizOperativa/invalid-flow-contract/alta-flujo-inexistente-body.json) |

Total: **140 comprobaciones**, **32 peticiones funcionales**, **29 HTTP 200** y **3 HTTP 400 esperados**. Son conteos de aserciones/observaciones, no requisitos únicos ni cobertura exhaustiva de todos los flujos. [Índice completo de comandos y evidencias](Evidencias/MatrizOperativa/indice-resultados.json).

## Flujos y registros realmente comprobados

- Trámite 307/FACTURA FLUJO: selección explícita del flujo 22, único nodo inicial 170, actividad 91, propietario 137, ruta 9. Radicado **2600456700140**, registro 1033, estado 312, tarea 1125. Documento **CONTABIL/16228**, inventario 23327, tipología 77. Pendiente/toma/recuperación conservan flujo, nodo, propietario y tarea única. No se confunde nodo 170 con actividad 91.
- Modalidad 3, trámite 6/DEMANDAS: su configuración tiene flujo/ruta, pero no se usan para crear Workflow. Radicado **2600456700141**, registro 1034, estado 313. IdTareaWorkflow e IdRutaWorkflow efectivos nulos; ruta configurada 9. Documento **CORRESPO/10062**, inventario 23328. Sin solicitud de respuesta ni log Workflow inventado. La prueba adjunta una tipología válida; no ejecuta una finalización documental que exija completar toda la lista obligatoria.
- Modalidad 1, trámite 2/SOLICITUD: radicado **2600456700142**, registro 1035, tarea 1126 y ruta 9 en MetadataOperativa, con traspasoWorkflowConfirmado booleano true. ContextoDocumental y EstadoActual nulos, IdEstadoRadicado 0 y ninguna fila de estado DA; respuesta vinculada y marcador de traspaso confirmado. No se acredita UI/bandeja mediante esta lectura de BD.
- Descarga de CORRESPO/10061: HTTP 200 application/pdf, **617 bytes**, SHA256 **47e10f86d582c7dc58dba7a6e80d1a547b42b30889af292c05e8b365096a9071**, idéntico al PDF enviado. No se crea otro documento para comprobarlo.

Estado conservado tras la matriz: radicados propios 2600456700139/140/141 en pendiente **1**, estados 311/312/313. El primero pasó a pendiente por esta autorización posterior a su E2E inicial; sus capturas anteriores en estado 0 siguen siendo históricamente válidas. El radicado 142 continúa por Workflow sin estado DA. Ningún activo ajeno fue liberado y ninguna alta incierta se repitió.

## Hallazgo real y corrección focal

El rechazo inicial del flujo 2147483647 fue funcionalmente correcto y no insertó filas, pero Code y UserMessage eran null. Se conservó esa respuesta, sin presentarla como cumplimiento completo de ERR-01. Se añadió CrearValidacionActividadInicialWorkflow únicamente en esa rama del servicio: mismo HTTP 400 y message; Code=RADICACION_REGISTRO_FLUJO_SIN_INICIO, UserMessage funcional, RequestId y diagnóstico controlado. Se verificó correlación con logs mediante HTTP Production. No se migran las otras validaciones históricas.

Services antes: 6257573caf31c94fed496e88cd6106fb186a647e. Services final: **c2a9fb14fb1521f4636d073604aeaa67e004369f**. Los casos operativos positivos preceden a esta corrección; la nueva intención de rechazo y la regresión final se ejecutaron sobre el comportamiento corregido. No se afirma que las altas históricas se ejecutaran con otro commit.

Regresión final: **280 aprobadas, 0 fallidas y 1 omitida**. [Resultado por prueba](Evidencias/scrum490-backend-final-corregido.json). [HTTP Production de contrato](Evidencias/scrum490-flujo-sin-inicio-http.json). El primer fixture unitario de este contrato tenía modalidad 3 y produjo un fallo de expectativa; se corrigió a modalidad 2 y se conserva el TRX fallido. La prueba omitida de propietario necesita su configuración/habilitación específica y no se cuenta como aprobada.

[Fuentes, comandos, commits y límites finales](Evidencias/MatrizOperativa/regresion-y-fuentes-finales.json). LEG final: 28 miembros revisados sin hallazgos. DOC acredita estructura documental del alcance declarado, no una aceptación completa de comportamiento/UI. Al registrar esta matriz la publicación estaba pendiente del bootstrap. La [entrega posterior](10-Entrega-Backend-Y-Publicacion.md) conserva ese antecedente y acredita los cuatro PRs funcionales integrados.

Reconstrucción posterior a la corrección: Build PASS, ApiValidation PASS, estado global WARN por guard advisory y doctor warning, Restore SKIPPED, cero errores. [Reporte final de reconstrucción](Evidencias/workspace-reconstruction-post-matriz.json). No se convierten esas advertencias en un PASS global.
