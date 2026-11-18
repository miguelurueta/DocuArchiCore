## Why

SCRUM-246 debe consolidar el procesamiento asíncrono de correo ya introducido por SCRUM-245. El flujo actual protege ENVIADO y ENVIO_INCIERTO, pero mezcla fallos de lectura con ausencia, reintenta rechazos sin clasificación y vincula concurrencia a PrefetchCount. Se requieren límites verificables, scopes seguros, salud precisa y observabilidad sin secretos.

## What Changes

- Extender los componentes Email existentes; preservar cola V1 y solicitudes HTTP sin adjuntos. Ampliar aditivamente HTTP con referencias preparadas y persistencia de adjuntos, conforme al acuerdo del usuario.
- Clasificar resultados confirmados frente a inciertos y acotar intentos aun cuando recuperación publique un nuevo mensaje de broker.
- Separar prefetch, concurrencia, procesamiento y apagado con límites explícitos.
- Asegurar scopes por mensaje, checks sin efectos laterales y diagnóstico controlado.
- Ampliar pruebas y documentación propias del ticket, incluida validación estructural de diagramas.

## Capabilities

### New Capabilities
- jira-scrum-246: Contrato verificable de endurecimiento del Worker existente, trazado a SCRUM-246; contiene requisitos del delta y de preservación, no una segunda implementación del motor.

### Modified Capabilities
- None. Se conserva el identificador generado jira-scrum-246; no se reescriben las specs históricas de SCRUM-242/245.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-246
- Implementación prevista: MiApp.Services, DocuArchi.Api (composición/health checks), DocuArchiCore (pruebas/docs/integración).
- MiApp.Repository, MiApp.DTOs y MiApp.Models requieren cambios compatibles para adjuntos. Abstractions permanece como dependencia sin cambios. Sin frontend.
- Se entrega una migración exclusivamente Email sin ejecución productiva. Sin nueva ruta API, integración Certimail ni activación productiva.

## Ampliación autorizada: adjuntos opcionales

El usuario autoriza implementar la capacidad común de adjuntos coordinada con SCRUM-246. Los documentos del gabinete y todos sus procesos de carga, reemplazo y eliminación quedan fuera del diff. Se preparan copias independientes con autorización de origen y análisis de contenido, se persisten relaciones y manifiesto atómicamente y el Worker valida todo antes de enviar. Azure incorpora archivos reales. Certimail continúa bloqueado hasta disponer de su contrato oficial.

Las excepciones al alcance inicial de esquema/HTTP/Modelos/DTOs/Repository descritas en esta sección son deliberadas y reemplazan esas exclusiones del refinamiento original. Las demás tareas W01..W10 no se consideran terminadas por agregar adjuntos.

## Integración documental diferida por decisión del usuario

La selección de documentos definitivos, su asociación por trámite y la política de autorización para enviarlos quedan fuera de la entrega actual mientras se define su arquitectura. Se conserva el punto de extensión `IEmailAttachmentSource` para conectar posteriormente el adaptador autorizado correspondiente, junto con el flag de habilitación de adjuntos.

Esta integración futura no impide entregar ni probar el motor común. Sí es condición para habilitar adjuntos de un trámite concreto: sin adaptador autorizado se mantiene la denegación existente; no se envían archivos por asumir que su existencia o visualización equivale a permiso. Los correos sin adjuntos conservan su recorrido. Completar esa conexión puede requerir código además de configuración; no se promete resolver una arquitectura aún indefinida con una sola bandera.
- Contexto regenerado: openspec/context/multi-repo-context.md. Normas: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md, con aplicabilidad y conflictos resueltos en design.md.

## Centralización DA/WF autorizada — 2026-11-17

El usuario aprueba centralizar Email en DA para ambos módulos. WF conserva sus datos y el alias de su sesión; solo la persistencia Email se enruta al alias configurado cuando WF está en la lista explícita de orígenes permitidos. No se duplican tablas Email en WF ni se activan consumidores contra correos heredados por inferencia.
