## 1. Exploracion y alcance

- [x] 1.1 Consultar Jira, preservar fuente inicial y contrastar el alcance con la guía consolidada y las entregas431..435.
- [x] 1.2 Regenerar contexto multirepo y registrar siete baselines, indexador, workers, almacenamiento, tabla de eventos y conexiones observadas.
- [x] 1.3 Inventariar E2E existentes y registrar reutilización433/434/453/435 y límites de la búsqueda automática.
- [x] 1.4 Alinear prompt fuente, README y descripción Jira; verificar por lectura la versión publicada y conservar la captura anterior.

## 2. Contratos y persistencia durable

- [ ] 2.1 Inventariar SHOW CREATE TABLE e índices reales de las cinco tablas432 y de almacenamiento; si falta esquema entregar SQL mínimo para aplicación por el usuario.
- [ ] 2.2 Implementar sobre interno versionado de admisión y validaciones de actor, origen, operación, manifiesto relativo y presupuesto; sin DTO público nuevo.
- [ ] 2.3 Implementar repositorio con registro en transacción prestada, clave canónica, replay equivalente y rechazo de conflicto.
- [ ] 2.4 Implementar reservas, recuperación de lease, reintentos y confirmación del tipo de admisión sin consumir auditorías ni seguimiento433.
- [ ] 2.5 Probar rollback, aislamiento por scope, concurrencia, duplicados y confirmación idempotente con motor Dapper real.

## 3. Conexion productiva y seguridad

- [ ] 3.1 Conectar un adaptador de Solicitud al contrato existente de admisión de almacenamiento; separar servicio base y adaptador scoped sin ciclo DI.
- [ ] 3.2 Resolver referencias Workflow/Radicación/respuesta y relaciones de actor del servidor; rechazar identidades ambiguas o contradictorias sin suposiciones entre módulos.
- [ ] 3.3 Registrar evento con la transacción de almacenamiento y acreditar/reconciliar XML y conjunto físico completo con primitivas existentes.
- [ ] 3.4 Consumir admisiones desde workers OCR/Office existentes con actor/ACL actuales e invocar indexador433 con evento estable.
- [ ] 3.5 Confirmar integración con seguimiento433, políticas deshabilitadas y eventos viejos; conservar la lectura435 sin escrituras ni extracción.
- [ ] 3.6 Aplicar LEG-01..08 en métodos/interfaces/constructores nuevos/modificados con español descriptivo, Async, XML real y excepciones justificadas de nombres impuestos.

## 4. Regresion y aceptacion

- [ ] 4.1 Ejecutar build de proyectos afectados y pruebas de modelos, repositorio y consumidor de admisión.
- [ ] 4.2 Probar DI scoped y ausencia de dependencia inversa núcleo→Solicitud o recursión del adaptador.
- [ ] 4.3 Probar caídas antes del commit, tras commit antes de físico y tras índice antes de confirmar; recuperar con otro scope/proceso y lease vencido.
- [ ] 4.4 Probar actor Gestión/DocuArchi distinto, permiso revocado, desvinculación, varios gabinetes/ámbitos, cancelación y payload corrupto.
- [ ] 4.5 Ejecutar regresión de contratos HTTP de almacenamiento y contexto, límites, estados, IdRespuestaRadicado opcional y campos válidos de ra_respuesta_radicado.
- [ ] 4.6 Ejecutar ERR-01..08 sobre HTTP serializado/logs en Production: causa conocida/desconocida, resultado fallido sin excepción, compensación secundaria, sanitización antes de truncar y correlación.

## 5. E2E reutilizado con datos reales

- [ ] 5.1 Entregar checkouts primarios mediante opsxj:orchestrate:local-delivery development antes de ejecutar API administrada.
- [ ] 5.2 Extender E2E existente para entrar por almacenamiento/productor real, crear admisión, recuperar en worker y consultar HTTP; no admitir mediante el driver del indexador.
- [ ] 5.3 Demostrar Office, OCR multipágina y multiarchivo, dos solicitudes compartiendo documento y búsqueda con la misma versión/fragmentos/extracción.
- [ ] 5.4 Demostrar ready+pending/excluded, fallo real disponible, evento tardío/replay, cambio de archivo, revocación y restitución de las mutaciones autorizadas.
- [ ] 5.5 Conservar comandos, login real, JSON entrantes/salientes, consultas/parámetros y tablas antes/después, conteos de jobs y hashes de originales; sanitizar secretos.

## 6. Documentacion y revision

- [ ] 6.1 Completar carpeta técnica propia01..09 y enlaces previos; funciones/resumen con rutas, parámetros, reglas, retornos, errores y dependencias reales.
- [ ] 6.2 Actualizar flujo técnico textual según código final y una secuencia por API afectada con middleware/filtros/helpers, ramas y HTTP.
- [ ] 6.3 Completar clases con miembros reales, diagramas canónicos/detalles, SVG/PNG y Visor con zoom; revisar visualmente y conservar hashes.
- [ ] 6.4 Completar documentation-local.json radiografia-v1 y diagram-contract.json con alcance, casos, colaboradores, evidencia E2E y SQL requerido o no aplicable justificado.
- [ ] 6.5 Ejecutar DOC-01..08 solo local y corregir hallazgos; el PASS estructural no certifica todo el comportamiento ni añade CI.
- [ ] 6.6 Ejecutar LEG Verify y revisión semántica por miembro/hash; registrar codeReadabilityReview, apiErrorReview ERR-01..08 y revisión arquitectónica final ligada a commits y resultados.

## 7. Publicacion, CI y cierre

- [ ] 7.1 Publicar PRs de los repos con código y ejecutar CI propia en cada uno; reconstrucción inmutable final en Core con siete SHAs exactos. <!-- opsxj:post-publish -->
- [ ] 7.2 Integrar por dependencias con CI verde y autorización de merge, conservando atestaciones y verificación del contenido integrado. <!-- opsxj:post-publish -->
- [ ] 7.3 Archivar especificación con CI, verificar entrega local final de siete repos/main y reconstrucción, preservar configuraciones del usuario y cerrar Jira con evidencia. <!-- opsxj:post-publish -->
