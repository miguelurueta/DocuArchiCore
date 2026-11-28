## Why

El GET de política de terminación devuelve errores públicos estables, pero descarta causas entre persistencia, autorización, gateway y preparación gestionada. El mismo 409/503 representa condiciones distintas y la fábrica reemplaza RequestId del host con dos puntos, dificultando el diagnóstico desde HTTP y logs.

## What Changes

- Conservar la condición comprobada y la causa técnica tipada hasta HTTP/logs, incluidos resultados fallidos sin excepción.
- Agregar Stage, Operation, TechnicalCode y TechnicalDetail sanitizados en meta.Metadata; el detalle expresa el motivo entre paréntesis.
- Conservar códigos públicos, HTTP, message, estructura de UserMessage, casing, permisos, selección y los tres modos exitosos.
- Reutilizar DatabaseOperationDiagnostics, WorkflowTerminationDiagnostic, WorkflowPersistenceFailure y las fábricas actuales.
- Preservar RequestId entre respuesta/message/logs, incluido el formato del host con dos puntos.
- Exigir regresión de preview/POST, compatibilidad React, pruebas HTTP Production y la matriz Docker sintética autorizada, conservando la corrida real parcial.

Fuera de alcance: reparación histórica, envío inicial manual, etiquetas Ruta/Flujo, nuevas APIs y modificaciones globales de serialización, Axios o parser React.

## Capabilities

### New Capabilities

- jira-scrum-488: diagnóstico seguro, correlacionado y compatible del GET existente de política de terminación de Radicación; no crea otro endpoint.

### Modified Capabilities

Ninguna sustitución de requisitos históricos. Se inspeccionaron jira-scrum-374, jira-scrum-417 y jira-scrum-428; sus reglas de autorización, selección y ejecución permanecen. La nueva capacidad especifica el incremento diagnóstico del GET.

## Impact

- DocuArchiCore: OpenSpec, pruebas, E2E, documentación y evidencias propias.
- MiApp.Models: transporte interno tipado del diagnóstico y resultados compartidos indispensables.
- MiApp.Repository: captura de causa de la lectura de política con infraestructura existente.
- MiApp.Services: servicio, gateway/adaptador, fábrica y proyecciones compartidas necesarias.
- DocuArchi.Api: frontera HTTP, correlación y observabilidad del GET.
- MiApp.DTOs: compatibilidad y trazabilidad; AppMeta.Metadata ya existe, sin implementación prevista.
- React, DocuArchiCore.Abstractions y DocuArchiCore.Web: consulta/compatibilidad, sin implementación prevista.

Referencias: openspec/context/multi-repo-context.md, openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Aplican ERR-01..08, LEG-01..08 y DOC-01..08.

Fuente efectiva: SCRUM-488 y Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/evidencias/prompt-origen.md (SHA256 57492c2b9da5f604808fbeca1bcb947abf9b7fca0250b5b4970a99b3b74ab9ba). La preparación OpenSpec no acredita implementación ni pruebas funcionales.


Ampliación autorizada por el usuario: `errors[].UserMessage` explica la condición tipada comprobada e indica el siguiente paso. Se conserva el mensaje genérico del catálogo cuando falta un diagnóstico reconocido. Los textos usan constantes controladas; no incluyen SQL, nombres ajenos ni datos del proveedor. `message`, `errors[].Message`, códigos, HTTP y estructura permanecen compatibles. Véase [mensajes detallados](../../../../Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/12-Mensajes-Funcionales-Detallados.md).
