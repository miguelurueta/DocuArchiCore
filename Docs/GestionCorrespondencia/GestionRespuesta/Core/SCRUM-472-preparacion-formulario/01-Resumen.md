# SCRUM-472 — Preparación inicial del formulario

Corrección posterior de autorización: [SCRUM-499](../../../../Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/01-Resumen.md) alinea Preparación con el responsable operativo y su asignación Workflow, preservando al propietario histórico. Esta carpeta conserva el contrato/evidencia de SCRUM-472; el diff y las pruebas de la corrección se documentan por separado.

Implementación backend integrada y cambio OpenSpec archivado el 2026-10-25. PR coordinador [737](https://github.com/miguelurueta/DocuArchiCore/pull/737) y archivo [738](https://github.com/miguelurueta/DocuArchiCore/pull/738). Esta revisión posterior corrige documentación y añade pruebas documentales; no modifica lógica de aplicación. La fuente contractual histórica es [01-BE](../../../../Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md), versionada en `b7dd8e81`; la descripción implementada se contrasta con las fuentes explícitas de esta carpeta.

Preparación obtiene datos y reglas sin efectos. Confirmación, PDF, firma, expediente, envío, operación durable y adjuntos en el payload quedan fuera de este corte. La aprobación previa debe verse sin operación de formalización.

## Fuentes y continuidad histórica

- [Prompt vigente 06A](../../../../Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/06A-BE-preparacion-formulario.md).
- [Contrato dueño 01](../../../../Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md) y [guía del paquete](../../../../Architecture/GestionRespuesta/Respuestas/Core/Implementacion/README.md).
- [Exploraciones y decisiones](../../../../Architecture/GestionRespuesta/Respuestas/Core/Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md), [contraste](../../../../Architecture/GestionRespuesta/Respuestas/Core/Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md), [legacy](../../../../Architecture/GestionRespuesta/Respuestas/Core/Exploracion/Exploracion-Flujo-Legacy-Gestion-Respuesta.md) y [aprobación previa](../../../../Architecture/GestionRespuesta/Respuestas/Core/Exploracion/Exploracion-Progreso-Formalizacion-React.md).
- [Contexto original generado desde Jira](Evidencias/01-Contexto-Jira-Generado.md), conservado antes de sustituir el diseño genérico. El prompt actual incluye aprobación previa que no aparece en ese texto inicial.
- [Contexto multirepo previo de SCRUM-416](Evidencias/02-Contexto-Multirepo-Previo-SCRUM-416.md), conservado al regenerar el inventario global. No se reescribió el trabajo histórico de ese ticket.
- OpenSpec: `openspec/changes/archive/2026-10-25-scrum-472-formalizar-respuesta-inicio-formulario/`.

## Entregables de esta preparación

- Inventario de lecturas y pérdidas de causa en `02-Inventario-Y-Compatibilidad.md`.
- Matriz de políticas y pendientes verificables en `02-Matriz-Fuentes-Y-Politicas.md`.
- Contrato lógico y dependencias en `04-Contrato-Y-Traspaso.md`.
- Verificaciones ejecutadas y pruebas necesarias en `05-Pruebas.md`.
- [Inventario técnico semántico](07-Inventario-Tecnico.md), con repositorios, fronteras, firmas y DTOs.
- [Validación automática y convención de diagramas](08-Validacion-Documentacion.md), con lista fija de seis diagramas requeridos.
- [Documento técnico frontend](06-Documento-Tecnico-Frontend.md), que distingue contrato backend, consumidor legacy inspeccionado e integración de preparación pendiente.

La documentación de implementación se completa en `02-Cambios-Tecnicos.md`, `02-Modelo-De-Requerimientos.md`, `03-Funciones.md`, `04-Contratos.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `06-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y `Diagramas/`. El inventario y la revisión inicial se conservan como antecedentes.

Limitación funcional explícita: la fuente inspeccionada no acredita requisito/versión de aprobación. Se muestra bloqueo seguro (`requerida:null`, evidencia no verificada) en vez de aprobación implícita. Confirmación siempre deshabilitada; React, PDF, firma, expediente y correo operativo siguen fuera del corte.
