# SCRUM-499 — alcance y obligaciones entre repositorios

Estado: implementación y pruebas focales completadas; E2E completa desde alta aprobada; validación manual aprobada por el usuario con 2600456700156 (evidencia 17). Plan operativo corregido expresamente dentro de SCRUM-499, conservando el estado inicial; revisión final local aprobada y publicación sujeta a las verificaciones de entrega pendientes. El refinamiento y su matriz D/RQ están en openspec/changes/scrum-499-corregir-continuidad-de-autorizacion-del/refinement.md. D-08 modifica la inicialización del propietario en el INSERT existente; no añade escrituras al GET ni a terminación.

## Fuentes revisadas y alcance

- MiApp.Services, base 77395d2f05ac932acfca26b2d3911f79e6ebfc91: PreparacionRespuestaService e interfaz/actor internos. Autorizar por responsable, identidad, empresa, área y asignación Workflow; conservar propietario del alta. Reutilizar lecturas y errores existentes.
- DocuArchi.Api, base 6c4789063f68fcabf0cd359adf3123dace3ae57d: PreparacionRespuestaController y extensión modular GestionCorrespondenciaRespuestaServiceCollectionExtensions. Transportar defaulaliaswf desde claims y registrar lectores reutilizados. Conservar GET, parámetros, códigos, no-store y X-Request-Id.
- MiApp.Repository, base bd0747f1ab29bd1ffa511ffee79d723974fb982a: RegistroSolicitudRespuestaBuilder inicializa ambos campos con el destinatario; PreparacionRespuestaRepository.Contexto proyecta ambos IDs desde ID_REMIT_DEST_INT. Lectores Workflow y store DA reutilizados sin modificaciones.
- MiApp.Models y MiApp.DTOs: proyecciones/contratos existentes de contexto, sin cambios previstos. No crear PRs vacíos.

Consumidores revisados: controlador de Preparación, harness PreparacionRespuestaTests/LiveReadTests, composición modular y antecedente E2E SCRUM-472; destino y asignación en SCRUM-418/421. Registro de SHA256 de las fuentes y cambios locales anteriores en evidence/baseline-repos.json del cambio. El frontend no se modifica ni se acredita cobertura UI.

## Normas explícitas del coordinador

Estas instrucciones no se heredan automáticamente en repos hermanos. Aplicar [AGENTS.md](../../../../../AGENTS.md), [LEG-01..08](../../../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08](../../../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y el [estándar de revisión](../../../../../Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md).

LEG: métodos nuevos/modificados con nombres descriptivos españoles, Async cuando corresponde y XML útil para métodos/interfaces/constructores, parámetros reales y retorno. Justificar individualmente firmas conservadas por compatibilidad; sin renombrado general histórico. Registrar revisión semántica y hashes por miembro en architecture-review.json.codeReadabilityReview.

ERR: alcance existing_api_errors. Preservar Code/UserMessage, significado de message y RequestId; usar catálogo/fábrica existente. No convertir lectura fallida en 403/ausencia exitosa. Conservar causa incluso de Success=false sin excepción, sanitizar antes de truncar y publicar diagnóstico seguro en Production. Correlacionar logs y respuesta sin secretos, SQL, rutas, stack ni datos de terceros. Antes de aprobar, inspeccionar y ejecutar HTTP serializado, causa conocida/desconocida, propagación, sanitización, correlación y compatibilidad. Los fallos transaccionales secundarios pertenecen a las regresiones intactas de terminación. Registrar exactamente ERR-01..08 con explicación, código/prueba/resultado, SHA256 y comando real en architecture-review.json.apiErrorReview.

DOC: carpeta propia de SCRUM-499; enlazar antecedentes SCRUM-418/472 conservando su evidencia. Inventario, firmas, casos y cuatro diagramas contrastados con código, contratos locales de alcance y revisión semántica vigente. Ejecutar validación documental local antes de publicar, sin añadir CI. Un PASS estructural/textual o compilación no certifica fidelidad de comportamiento.

## Evidencia de implementación requerida

Guardar resultados sanitizados en esta carpeta, Evidencias/, vinculados a commits y binarios realmente probados. Mantener ruta de archivos fuente y hashes vigentes; no exportar credenciales, SQL sensible ni rutas físicas. E2E-01..05 deben reutilizar arneses existentes, con Production, sesiones reales A/B/C, entorno aislado verificado y consulta antes de limpiar el fixture. Evidencia omitida/bloqueada permanece pendiente y no permite publicar ni cerrar como validado. El inventario de reutilización está en evidence/e2e-reuse-inventory.md del cambio OpenSpec.

## Commits revisados

- MiApp.Services: `ce6cb5f3c58bd2bb129572dd18c6ced230009aa5`, posterior a `6382302eb362712c47aa60700d539e19325df48d`; únicamente los archivos enumerados en evidence/implementation-commits.json del cambio.
- DocuArchi.Api: `d1042afa543ae3fba72212aac11dc140dd12378c`; únicamente los archivos enumerados en evidence/implementation-commits.json del cambio.
- MiApp.Repository: `71c3d8a2b44162008f91e11b728d6e6da94fa689`; los dos archivos productivos indicados arriba.

E2E-01..05 aprobadas; limpieza de las dos bases propias verificada. Las fuentes coinciden con los hashes de las pruebas y la revisión LEG. Los cambios locales anteriores de API permanecen fuera de estos commits.

## Lectura Repository y huella Services — ampliación 2.8/2.9

Fuentes adicionales revisadas: MiApp.Repository/.../PreparacionRespuestaRepository.cs (Contexto e interfaz XML) y MiApp.Services/.../PreparacionRespuestaService.cs (ComponerPreparacionAsync). Conservar firmas por compatibilidad bajo LEG-01..08; ambas fuentes están en las carpetas principales de la rama SCRUM-499. La proyección de propietario deriva del responsable, sin nueva escritura ni error HTTP. Aplicar las obligaciones AGENTS/LEG/ERR/DOC enlazadas arriba y conservar el análisis de causas sin exponer mensajes internos. Evidencia nueva: Evidencias/11-Pruebas-Proyeccion.json y Evidencias/12-Revision-Legibilidad-Proyeccion.json; referencias anteriores conservan su alcance.
