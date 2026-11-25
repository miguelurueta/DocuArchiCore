# Caso real de documento inexistente — CONTABIL

Estado: **REAL-COM-01-DOC ejecutado y verificado — PASS técnico del rechazo esperado**. El usuario indicó continuar con este caso. Se acreditó el contexto existente de Radicación del radicado 2600496700166 y se comprobó mediante consultas reales que el ID positivo 1000000000 no existía. No se borró ni creó un documento para preparar la prueba. Los [casos anteriores](14-E2E-Real-Supervisado.md) conservan sus marcadores y evidencias.

## Petición y resultado

Una sola petición PATCH supervisada a /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/1000000000. Cuerpo: Contexto=RADICACION, NombreGabinete=CONTABIL, Radicado=2600496700166, Tipo=entrante, IdTipologiaDocumental=44 (Factura). Login real Gestión 141/radicador 27, permiso ra.documentos.cambiar-tipologia presente y destino documental DA comprobado. No se modificaron permisos ni se fabricó el JWT.

Resultado: **HTTP 404 en 137 ms**, success=false, data=null y código **TIPDOC-UPD-DOCUMENT-NOT-FOUND**. RequestId **0HNQ9LVT6PV6S:00000001**. Es el rechazo por búsqueda del documento dentro del contexto autorizado, no un fallo de binding ni una prueba de ausencia de permiso.

| Comprobación SQL | Antes | Después independiente |
|---|---|---|
| Documento ID 1000000000 | 0 | 0 |
| Inventarios candidatos/vinculados | 0 | 0 |
| Índices candidatos/vinculados | 0 | 0 |
| Expedientes relacionados al destino | 0 | 0 |
| Auditorías de cambio para el destino, inventario/documento | 0 / 0 | 0 / 0 |
| Documento real protegido del radicado | 16281, Factura 44 | Igual, todos los campos comparados |
| Inventario real protegido | 23411, Factura 44 | Igual, todos los campos comparados |
| Auditorías de cambio del registro protegido, inventario/documento | 1 / 1 | 1 / 1; mismos IDs y hashes |

El estado protegido de 16281/23411 se registra separadamente del destino inexistente. La clasificación 49/5/9, los otros 41 campos del gabinete y los otros 45 campos del inventario comparados por hash permanecen iguales. No había expediente ni índices vinculados al registro protegido y no aparecieron después. También permanecen las relaciones de Gestión/radicador, el contexto del radicado y los permisos consultados. Las lecturas fallidas no se interpretan como cero registros.

## Contrato y diagnóstico

La respuesta HTTP serializada contiene errors[].Code/UserMessage y meta.RequestId. Metadata.Stage=lookup, Operation=ResolverDocumentoInventario, TechnicalCode=null y TechnicalDetail controlado: **No se encontró el registro dentro del contexto acreditado.** El log correlacionado registra el mismo RequestId, errorCode, metaStatus=error y usuario 141. Se comprobaron ausencia de los secretos configurados evaluados y de SQL crudo, stackTrace y rutas absolutas en la respuesta. No se guardaron credenciales ni tokens.

La revisión de DocumentoInventarioTipologiaRepository confirma la búsqueda del gabinete por ID y radicado antes de resolver el inventario; ErrorActualizacionTipologiaFactory define el 404 y el detalle controlado. La comprobación independiente vuelve a consultar SQL y contrasta la correlación del log; no envía otro PATCH.

## Alcance y cierre local

No se agregaron documentos, inventarios, índices ni auditorías funcionales de actualización para el destino. **XML no aplicable**: este caso no tenía expediente que resolver; no se atribuye una comparación XML a esta ejecución. No hubo cambios C# productivos, de almacenamiento, esquema, permisos o configuración persistida. Las 20 fuentes de almacenamiento cotejadas mantienen sus hashes. Se detuvo únicamente el host temporal PID 29488 después de la comprobación independiente. El documento real 16281 permanece en Factura 44.

Este resultado cubre la variante de **documento inexistente** de REAL-COM-01. No cubre un documento existente con inventario ausente; no se manipuló un inventario real para fabricar esa variante. Tampoco completa la matriz de 6.14/6.15 ni la revisión ERR/DOC/LEG, y no autoriza publicar o cerrar SCRUM-500.

## Evidencias

- [216: ausencia real y preflight](Evidencias/216-preflight-real-documento-inexistente.json).
- [217: API completa en Production local](Evidencias/217-host-real-documento-inexistente-arranque.json).
- [218: login, único PATCH y lectura posterior](Evidencias/218-e2e-real-documento-inexistente-resultado.json).
- [219: lectura independiente y correlación](Evidencias/219-e2e-real-documento-inexistente-verificacion.json).
- [220: host temporal detenido](Evidencias/220-host-real-documento-inexistente-detenido.json).

Runner específico: Tools/e2e-agent/run-scrum500-real-document-missing.cjs; lector: src/scrum500RealMissingDocumentCase.cjs. Marcador propio y sin reintentos automáticos. Los datos y resultados históricos se conservaron.
