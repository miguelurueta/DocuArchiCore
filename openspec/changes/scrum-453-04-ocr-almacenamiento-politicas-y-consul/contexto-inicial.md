# Contexto inicial de SCRUM-453

Estado: planificación. Este inicio no implementa ni certifica las nuevas APIs.

## Fuentes de alcance

- Guía consolidada: [orden de implementación](../../../Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/Orden-Consolidado-Tickets-Jira-OCR-Contextos-Agente-Redactor.md).
- Prompt de fase 04: [políticas y consulta autorizada](../../../Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/04-api-politicas-consulta-autorizada.md), junto al contrato común `00-contrato-comun.md` de esa carpeta.
- Documentación previa: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/04-Contratos.md` y las entregas SCRUM-451 y SCRUM-452. No reimplementar sus workers ni el despacho desde almacenamiento.
- Crear la documentación de la implementación en su propia carpeta `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/`.

## Base comprobada antes del inicio

El 2026-11-28 se ejecutó el runner vivo de SCRUM-452 sobre API en Production, MySQL y proveedores OCR/Office reales, con documentos de prueba y base aislada. Pasaron los tres escenarios: PDF escaneado, PDF textual y DOCX; se conservaron los originales y no aparecieron trabajos duplicados. La base temporal fue eliminada. Esa prueba comprueba la extracción previa; no cubre las nuevas consultas HTTP con autorización de SCRUM-453.

- Commit coordinador probado: `e99fd3d8b191dd41924198d933838c9adc5aacfc`.
- Evidencia local: `.tmp/scrum452/scrum452-live-46de3552-f71a-4de8-8d54-9e4ee5d08dff/evidence.json`.
- Recibo de ejecución y adaptación de rutas: `.tmp/ocr-baseline/baseline-20261128204131643-da2386/execution.json`.

## Pendientes de refinamiento

- Revisar la clasificación inicial de repositorios de `sync.md` antes de implementar. Las filas satélite generadas como `traceability_only` no son una conclusión de ausencia de cambios: API, DTOs, servicios y repositorios requieren análisis; Models depende de los contratos existentes.
- Resolver y sincronizar con Jira los ajustes pendientes de alcance que exige la guía; definir contratos finales, permisos administrativos, revisión optimista, auditoría y operaciones asíncronas.
- Exigir el recorrido almacenamiento → extracción → consulta autorizada, incluyendo denegaciones y filtrado de ACL/versiones antes de paginar, contar y ordenar. La consulta no debe iniciar OCR.
- Aplicar [ERR-01 a ERR-08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) a las nuevas APIs: inspección de causas, compatibilidad, respuesta HTTP serializada, sanitización, correlación y Production; registrar evidencia vigente en `architecture-review.json.apiErrorReview`.
- Aplicar [LEG-01 a LEG-08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) a miembros C# nuevos/modificados y [DOC-01 a DOC-08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) al cierre documental local. Incluir estos enlaces y obligaciones en los traspasos a repos hermanos.

Trabajo sobre el checkout principal. Mantener privados los repositorios durante esta etapa; la ventana pública de CI queda reservada al merge final autorizado. La implementación y el cierre permanecen pendientes.

## Actualización del refinamiento

La matriz, estrategia de PRs y tareas iniciales fueron refinadas en design.md, sync.md y refinement.md. El prompt fase04 y Jira incorporan la salida E2E del núcleo; evidencia propia en Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Evidencias/refinamiento.json. Las notas anteriores conservan el contexto del inicio. Implementación y validación runtime pendientes.
