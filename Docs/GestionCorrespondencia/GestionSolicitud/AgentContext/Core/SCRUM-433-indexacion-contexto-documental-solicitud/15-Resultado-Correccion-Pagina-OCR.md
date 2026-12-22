Actualización vigente: **E2E multipágina completo hasta el índice aprobado**. Ver [19-Resultado-E2E-Multipagina-Hasta-Indice.md](19-Resultado-E2E-Multipagina-Hasta-Indice.md): contexto24, dos documentos listos, páginas1–4 del OCR137 persistidas y verificadas. Las limitaciones de los resultados anteriores se conservan como historial.

# Corrección de página OCR — tarea 9.13

Implementada y verificada en el working tree. No se modificó el motor Dapper ni se requiere SQL de estructura. Se conservaron originales y filas previas; cada ejecución restauró política y detuvo su host.

| Prueba real | Entrada | Salida observada | Alcance |
|---|---|---|---|
| Una página | Login normal actor 136, POST contexto con {"idRespuestaRadicado":767}, CORRESPO/10077 | OCR 134, 1 fragmento(s), página 1 | OCR, ra_ocr_text_chunk, lector HTTP común, metadata, ra_contex_solic_document_fragment e idempotencia del indexador. |
| Cuatro páginas | Login normal actor 136, GET lector común CORRESPO/9666 y preparación durable exacta de ese documento | OCR 133, páginas 1, 2, 3, 4 | Productor PDF real, ra_ocr_text_chunk, lector HTTP y disponibilidad persistida comunes. No se invocó el índice de solicitud en este caso. |

La prueba multipágina de índice de solicitud sigue pendiente: la referencia histórica de Workflow devuelve 404. No se modificaron relaciones ni permisos. El caso alternativo 710 devolvió 403 (GD_DOCUMENT_CONTEXT_FORBIDDEN), no 404. Causas contrastadas en [16-Diagnostico-404-Contexto-Multipagina.md](16-Diagnostico-404-Contexto-Multipagina.md). Los intentos rechazados y el fallo de filtro del runner se conservan con status failed; no se suman como pruebas exitosas. Las pruebas nuevas de unidad sí cubren páginas vacías intermedias, varios chunks por página, offsets, solapamiento, ausencia de procedencia, rechazo previo a escritura y compatibilidad de versiones.

Regresión final: 217 aprobadas, 0 fallos, 1 frame live omitido por su guard habitual; ese frame se ejecutó por separado tres veces en cada E2E. LEG: 43 miembros revisados con hashes vigentes. El control documental integral permanece DOC_PENDING por los pendientes abiertos de SCRUM-433; no es aprobación arquitectónica, CI remota ni reconstrucción inmutable.

## Entradas, salidas y tablas reales

- [10077: expediente E2E](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-f2371af6baf74375910bcaa510d85161/resultado.json), [entrada/salida HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-f2371af6baf74375910bcaa510d85161/intercambios-http.json), [páginas/offsets/hashes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-f2371af6baf74375910bcaa510d85161/paginas-reales.json), [antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-f2371af6baf74375910bcaa510d85161/tablas-antes.json), [después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-f2371af6baf74375910bcaa510d85161/tablas-despues.json).
- [9666: expediente E2E](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b23fbb4f9b3e4a77b3bb5fe03d146782/resultado.json), [entrada/salida HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b23fbb4f9b3e4a77b3bb5fe03d146782/intercambios-http.json), [páginas/offsets/hashes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b23fbb4f9b3e4a77b3bb5fe03d146782/paginas-reales.json), [antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b23fbb4f9b3e4a77b3bb5fe03d146782/tablas-antes.json), [después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b23fbb4f9b3e4a77b3bb5fe03d146782/tablas-despues.json).

[Resultado y hashes](Evidencias/Paginas/resultado-correccion.json), [TRX final](Evidencias/Paginas/scrum433-paginas-http-regresion.trx), [LEG](Evidencias/Paginas/legibilidad-verificada.json). Contenido documental/tokens/configuración privada excluidos de la evidencia pública; se conservan referencias y hashes reales.

## Consulta de comprobación

Solo lectura. OCR 131 conserva NULL como antecedente; los nuevos jobs no rellenan sus filas.

```sql
SELECT id, ocr_job_id, artifact_id, chunk_index, page_number, char_start, char_end, CHAR_LENGTH(chunk_text) AS caracteres, chunk_hash
FROM ra_ocr_text_chunk WHERE ocr_job_id IN (131, 134, 133) ORDER BY ocr_job_id, chunk_index;

SELECT id, document_context_id, fragment_id, page_number, selection_order
FROM ra_contex_solic_document_fragment WHERE fragment_id = '1ffe08552ef8f006276606298b51c963520f6c045a8bbe3932c62ed0d21e1524';
```

## Comandos ejecutados

```text
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multipagina
npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/.tmp/scrum433-leg-request.json -Verify
```

Comando y contadores de regresión: TRX y log conservados junto a esta evidencia. Mapa técnico actualizado en [Flujo-Tecnico-Operacion.txt](Diagramas/Flujo-Tecnico-Operacion.txt); funciones y rutas en [04-Funciones-Resumen.md](04-Funciones-Resumen.md).
