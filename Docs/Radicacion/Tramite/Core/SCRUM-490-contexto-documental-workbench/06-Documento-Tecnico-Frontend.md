# Traspaso FE-01 y repositorios — SCRUM-490

React se revisó sólo en lectura en D:/imagenesda/React/DocuArchiCore.react, HEAD 0a4bb6a1. Existía package-lock.json modificado ajeno y se conservó. No se acredita aceptación UI.

useRegistrarRadicacion reconoce continuidad confirmada con tarea/ruta y booleano real: limpia contexto RADICACION y no consulta activo. La pantalla documental de Radicación exige estado 0, identidad de estado positiva y flags confirmados. CapDocument construye contexto de tipologías RADICACION con ID concreto y dirección aunque el panel de documentos reciba sourceModule=WORKFLOW.

El contrato de tipologías WORKFLOW usa idTareaWf y ruta opcional. RADICACION usa idTipoTramite y tipoPlantillaTramite. No intercambiar estos contratos. FE-01 debe revisar precedencia del contexto canónico y los fallbacks que mezclan TipoPlantillaId/PlantillaId con la clave del trámite; este backend no modifica React. Mantener fallback a estado-activo durante entrega escalonada y no sobrescribir datos canónicos con contexto previo del cliente.

Obligaciones explícitas de traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Repository y MiApp.Services: [AGENTS del coordinador](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). No se heredan automáticamente. Conservar contratos, nombres/XML útiles, sanitización, propagación y correlación Production; revisar miembros por hash y evidencias por requisito. No ordenar migraciones generales.

Fuentes locales de implementación: .tmp/scrum490-workspaces/{DocuArchi.Api,MiApp.DTOs,MiApp.Repository,MiApp.Services}. Evidencias: carpeta Evidencias de esta entrega y architecture-review.json del cambio. Los commits revisados y SHA256 están en [el manifiesto](Evidencias/fuentes-y-checkouts.json); no hay publicación funcional ni merge inferidos de este documento.

Orden compatible previsto: DTOs → Repository → Services → API → Core. La E2E operativa backend autorizada se ejecutó sobre el radicado 2600456700139: 48 comprobaciones y 13 HTTP 200. No acredita ejecución UI FE-01. No repetir POST inciertos ni liberar radicados ajenos para preparar la prueba.

Muestras HTTP Production con dependencias simuladas: [alta](Evidencias/http-alta-fixture-sintetico.json), [activo](Evidencias/http-activo-fixture-sintetico.json), [toma](Evidencias/http-toma-fixture-sintetico.json). No representan una E2E operativa ni el mismo radicado. Commits: DTOs 990452502d1bae180d0f0b19b103a053028bb820; Repository 1eead0dd46a16b5357b65e385d6c94945a9ffad0; Services 6257573caf31c94fed496e88cd6106fb186a647e; API 9fca220fa1214c27dad155313beeab245b40df29. No hay commits funcionales Models/Abstractions.

Salida operativa real: [alta](Evidencias/E2E/alta-body.json), [toma](Evidencias/E2E/tomar-pendiente-body.json), [activo recuperado](Evidencias/E2E/activo-recuperado-body.json). [Resultado y límites](07-E2E-Operativa-Real.md). Se conservan IdGabinete=0 configurado y ruta de toma no resuelta null; el resolver de gabinete devuelve 15 y el activo resuelve ruta 9. No suplirlos mediante clasificación ni defaults positivos.

Ampliación posterior autorizada: [matriz operativa](08-Matriz-E2E-Operativa.md), incluye flujo 22/nodo 170, soporte sin Workflow y Workflow directo. Services final **c2a9fb14fb1521f4636d073604aeaa67e004369f**, con rechazo de flujo sin inicio compatible en HTTP/message y código aditivo RADICACION_REGISTRO_FLUJO_SIN_INICIO. Evidencia de correlación HTTP Production y 28 revisiones LEG en la carpeta propia; no se modifica React.

## Entrega publicada posterior

Los cuatro PRs funcionales están integrados y el plan bootstrap fue conciliado con autorización explícita. [PRs, commits, CI y límites vigentes de la entrega](10-Entrega-Backend-Y-Publicacion.md). Los commits y estados de las secciones anteriores corresponden a cada ejecución histórica. DTOs añade únicamente un ajuste posterior de SDK en CI; las fuentes C# se conservan. No se acredita despliegue IIS ni aceptación UI.
