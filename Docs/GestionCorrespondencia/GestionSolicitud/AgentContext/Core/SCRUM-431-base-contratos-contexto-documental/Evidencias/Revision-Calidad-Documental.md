# Revisión semántica y visual local

## Ampliación de la guía frontend — 2026-12-18

Se amplió 06-Documento-Tecnico-Frontend.md contra DTOs, frontera HTTP, validación del servicio y catálogo reales de SCRUM-431. Se revisaron parámetros por origen, ID opcional, defaults y rangos, capitalización del JSON, estados/cobertura/límites, códigos HTTP, diagnóstico y correlación. Los cuatro requests y los dos bodies de respuesta reproducidos coinciden con los intercambios E2E históricos conservados; no son una nueva ejecución. Se distinguen explícitamente los requisitos de UI/concurrencia/accesibilidad y aceptación futura de lo ya implementado en backend. Evidencia de contraste, hashes de fuentes/documento y comprobaciones en [Frontend/revision-guia.json](Frontend/revision-guia.json). Diagramas y fuentes productivas no cambiaron en esta ampliación.

## Revisión previa del recorrido y las vistas

Se contrastaron fuentes y ramas reales: middleware antes de MVC, callbacks de recurso/binding/acción, excepción condicional y serialización posterior. Respuesta opcional y origen nullable se acreditan antes del listado; ACL precede a identidades/conteos y se revalida antes de entregar. Las vistas separan el único endpoint por detalle y no inventan invocaciones entre vistas.

Se revisó un solo POST y sus variantes RA/WF/respuesta, errores de binding/autorización y revocación. El controller no llama a repositorios; los callbacks MVC son invocados por el framework.

Decorador del handler anterior; 401/403 contractuales solo para este controller.

Callbacks MVC de recurso, acción y excepción; correlación/no-store, validación del binding y serialización propia.

Frontera única POST que delega request y principal al caso de uso y devuelve JsonResult local.

Orquesta autorización de contexto y ACL, listado reutilizado, identidad común, límites y revalidación sin texto preparado.

Resuelve contexto RA/WF antes del listado legacy y conserva resultado, etapa, causa y cancelación.

Valida request interno, selecciona resolutor y traduce estados de consulta; conserva causa interna.

Listado legacy reutilizado con gabinete/campo/radicado y paginación acreditados; no reemplaza ACL pública.

Resuelve Radicación por radicado, tipo y radicador acreditados y valida campo de relación.

Acredita contexto RA/WF y campo ENLASE con QueryOptions; conserva Cause y ErrorCode disponibles.

Acredita identidad, permisos, asignación, actividad y tarea operativa antes del gabinete.

Resuelve identidad Gestión/Workflow; conserva causa interna sin publicar mensaje crudo de proveedor.

Repositorio existente; este recorrido reutiliza únicamente Identidad y su helper Read para acreditar actor habilitado.

Consulta parametrizada de lectura en ra_respuesta_radicado; no concede autorización por existencia.

Acredita visibilidad de gabinete y permiso persistido de cada documento.

Resuelve identidad común a partir del alias servidor, BaseScopes y metadatos del gabinete.

Calcula identidades canónicas con hash común storage-identity-v1; no crea namespace de solicitud.

Mapea errores controlados a AppResponses y diagnóstico permitido reutilizando mecanismos existentes.

Catálogo cerrado de códigos públicos y estados HTTP.

Clasifica causa disponible/código resultado y genera metadata y logs seguros correlacionados.

Fábrica existente de almacenamiento; esta API reutiliza Sanitize para el detalle técnico controlado.

Alcance: fuentes explícitas en documentation-local.json y sus referencias Roslyn. Fuera del inventario están los internals del framework ASP.NET Core, del motor DapperCrudEngine y de DI global; el TXT explica los puntos de entrada consumidos, no atribuye implementación nueva de esas dependencias. PreparacionRespuestaRepository incluye otros métodos históricos que no se ejecutan aquí.

Los helpers privados de canonicalización/ACL/contexto/listado están en inventario; los detalles de SQL y precedencia están contrastados en el TXT. Las vistas muestran ramas seleccionadas sin afirmar un orden lineal para helpers anidados. Las pruebas serializadas y E2E se documentan por separado en 07-Pruebas.md. La validación estructural no certifica por sí sola comportamiento ni seguridad global.

Revisión visual realizada por Codex sobre las 17 vistas y el visor exportados: secuencias con firmas envueltas, ramas y labels visibles; clases con atributos/operaciones y propietarios reales. Las vistas de clases con constructores largos necesitan zoom/desplazamiento a tamaño nativo. El navegador comprobó todas las secuencias seleccionables, zoom +10 y ajuste de ancho. SVG/PNG y visor se ligan por SHA256 en qualityReview.visualReview; reporte en Evidencias/Diagramas/renderizado.json.

Composición global contrastada: Program.cs solo añade builder.Services.AgregarContextoDocumentalSolicitud(builder.Configuration) en la composición global (línea 125). La extensión y sus helpers sí están incluidos en el inventario; el arranque global histórico no se representa como clases nuevas. Cambio de una línea contrastado contra origin/main y hash conservado en Evidencias/Flujo-Textual/revision.json. SHA256: a941021ae7c50340c931dadeb9596993c0395ca86ae4f1da83de0da9e5c49db4.
