# jira-scrum-452 Specification

## Purpose
TBD - created by archiving change scrum-452-03-ocr-almacenamiento-worker-y-extraccio. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Claim recuperable con límite distribuido
El sistema MUST reclamar cada intención elegible atómicamente por base/perfil con propietario, lease vencible, revisión de fencing e intentos, respetando el presupuesto distribuido entre procesos y sin transacciones abiertas durante extracción.

#### Scenario: Dos workers compiten
- **WHEN** dos procesos intentan reclamar el mismo trabajo o el último cupo del perfil
- **THEN** solo uno obtiene la reserva y no se supera el límite configurado

#### Scenario: Propietario vencido
- **WHEN** otro worker recupera un lease expirado
- **THEN** el dueño anterior no puede renovar, publicar ni liberar el trabajo del sucesor

### Requirement: RQ-02 Política efectiva en cada despacho
El sistema MUST reevaluar habilitación, pausa, perfil, motor y límites antes del despacho, guardar política aplicada separada del snapshot de admisión y conservar pendientes mientras estén pausados.

#### Scenario: Deshabilitación y reactivación
- **WHEN** se deshabilita o pausa una base/gabinete con trabajo pendiente y en ejecución
- **THEN** no se crean nuevos despachos, el trabajo en ejecución puede terminar y reactivar solo libera elegibles existentes sin backfill implícito

### Requirement: RQ-03 Conjunto completo y estable
El sistema MUST verificar manifiesto/hashes en background y procesar cada archivo esperado, conservando identidad por base/gabinete/documento y versiones del conjunto, perfil y extractor.

#### Scenario: Archivo secundario o cambio durante lectura
- **WHEN** el documento contiene varios archivos o uno cambia/desaparece durante la lectura
- **THEN** todos se contabilizan y el conjunto alterado no publica un resultado completo ni vigente

### Requirement: RQ-04 Despacho obligatoriamente asíncrono
La integración MUST usar IDocumentProcessingService mediante un camino interno que impida ejecución síncrona y seleccione el archivo exacto del manifiesto sin modificar el comportamiento legítimo de consumidores existentes.

#### Scenario: Metadata solicita sync
- **WHEN** un despacho de integración contiene un intento de activar sync
- **THEN** permanece asíncrono o se rechaza controladamente y ninguna extracción se espera dentro de HTTP

### Requirement: RQ-05 Idempotencia durable del padre y del procesador
El sistema MUST garantizar con unicidad persistida que una identidad de extracción/archivo recupere el mismo job DocumentProcessing y el mismo trabajo OCR/Office, incluidos replays concurrentes y fallos entre pasos.

#### Scenario: Caída tras crear un job
- **WHEN** el worker cae después de crear el padre o el hijo antes de guardar el vínculo
- **THEN** al recuperar reutiliza ambos trabajos existentes y no publica dos resultados vigentes

#### Scenario: Misma clave y payload distinto
- **WHEN** se reutiliza una clave con distinta identidad canónica
- **THEN** se informa conflicto controlado sin devolver trabajo de otra identidad

### Requirement: RQ-06 Routing y originales
El sistema MUST reutilizar routing OCR/Office/texto existente, detectar formato real de archivos secundarios y preservar bytes originales y coordinación con PDF/A/metadatos.

#### Scenario: Formato no soportado
- **WHEN** un archivo no pertenece a un formato soportado por el procesador existente
- **THEN** se reporta no soportado sin forzar OCR y el documento no se presenta como completo

### Requirement: RQ-07 Referencias comunes sin duplicar texto
El sistema MUST reutilizar artefactos/chunks OCR y referencias reales Office mediante contrato común de fragmentos con archivo, secuencia, página nullable y calidad disponible; no almacenar otra copia autoritativa del texto.

#### Scenario: Página desconocida
- **WHEN** un extractor entrega fragmentos sin numeración de página
- **THEN** PageNumber permanece null y chunkIndex solo identifica secuencia, sin inferir resumen semántico

### Requirement: RQ-08 Completitud y vigencia documental
El sistema MUST agregar disponibilidad por documento y exigir todos los archivos elegibles y sus artefactos para declarar listo, separando parcial, fallido, pendiente, procesando, excluido, no soportado y obsoleto sin cambiar estados públicos de jobs sin evidencia de compatibilidad.

#### Scenario: Artefacto perdido o reextracción fallida
- **WHEN** falta un artefacto requerido o falla la extracción de la versión nueva
- **THEN** no se retorna listo completo ni se habilita silenciosamente una versión antigua

### Requirement: RQ-09 Backfill explícito con checkpoint
El sistema MUST proporcionar un ejecutor interno de backfill administrativo por base/gabinete con checkpoint durable, paginación por clave estable, autorización existente, idempotencia y el mismo presupuesto/política del despacho ordinario. Las rutas HTTP administrativas pertenecen a fase 4.

#### Scenario: Interrupción y reanudación
- **WHEN** una operación se interrumpe y luego se reanuda
- **THEN** continúa desde el checkpoint confirmado, omite extracción vigente y no repite trabajo ni inicia una pasada implícita al reactivar política

### Requirement: RQ-10 Fallos y reconciliación
El sistema MUST clasificar errores permanentes/transitorios, aplicar backoff acotado y reconciliar versiones sustituidas, borrados, huérfanos y cancelación del host preservando retención histórica.

#### Scenario: Timeout o apagado
- **WHEN** un proveedor expira o el host recibe cancelación
- **THEN** el timeout recuperable se programa con presupuesto y la cancelación deja trabajo durable recuperable sin convertirla en error permanente

### Requirement: RQ-11 Compatibilidad y diagnóstico HTTP
La frontera existente de GET de jobs MUST cumplir ERR-01..08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`: preservar message, Code/UserMessage y HTTP status; propagar causa; sanitizar antes de truncar; correlacionar requestId/logs y publicar diagnóstico seguro en Production. No se exige migración de APIs ajenas.

#### Scenario: Causa conocida, desconocida o resultado fallido sin excepción
- **WHEN** el GET observa un fallo con cualquiera de esas causas
- **THEN** la respuesta HTTP serializada conserva contrato y muestra solo diagnóstico disponible sanitizado, correlacionado con logs sin secretos, paths, SQL ni contenido documental

#### Scenario: Fallo secundario
- **WHEN** una recuperación o compensación secundaria también falla
- **THEN** se conserva la causa principal y se separa la secundaria sin exponer detalles sensibles

### Requirement: RQ-12 Evidencia verificable y trazabilidad
El cambio MUST cumplir `openspec/context/OPSXJ_BACKEND_RULES.md` con DI modular según el prompt específico, rutas/interfaces confirmadas, infraestructura Dapper existente y documentación propia por SCRUM, manteniendo trazabilidad a SCRUM-452 y al contexto multi-repo regenerado. Toda tabla nueva MUST usar prefijo ra_ y sintaxis compatible con MySQL 5.1, sin procedimientos almacenados.

#### Scenario: Alta SQL de SCRUM-452
- **WHEN** se ejecuta la migración en un esquema con dependencias válidas
- **THEN** crea únicamente tablas ra_ con InnoDB, índices y relaciones compatibles con MySQL 5.1, sin crear procedimientos ni modificar tablas históricas

#### Scenario: Revisión de entrega
- **WHEN** se solicita aprobación de implementación
- **THEN** existen pruebas de DB/archivos y proveedores reales disponibles, contrato Production, DI, commits y hashes con `architecture-review.json.apiErrorReview`, sin declarar passed para pruebas bloqueadas ni sustituirlas con prompt-review/build

