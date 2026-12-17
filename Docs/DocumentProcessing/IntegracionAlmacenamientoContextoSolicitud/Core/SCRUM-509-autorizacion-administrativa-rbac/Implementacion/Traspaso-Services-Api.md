# Traspaso de implementación — Services y API

SCRUM-509. Rama: scrum-509-migrar-nueve-apis-administrativas-de-sto. Coordinador: PR 815. Alcance productivo autorizado por el usuario al indicar continuar desde la etapa de implementación; esto no constituye aprobación de publicación ni de concesiones compartidas.

Aplicar explícitamente desde D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore:

- [AGENTS.md](../../../../../../AGENTS.md).
- [LEG-01..08](../../../../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md): español, Async, XML útil por método/interfaz/constructor, parámetros/retornos reales; excepciones de compatibilidad por miembro y revisión semántica con hash vigente.
- [ERR-01..08](../../../../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): conservar contrato HTTP/causas, sanitización antes del truncado, correlación y Production; registrar código/prueba/resultado/comando/hash por requisito antes de publicar.
- [DOC-01..08 y radiografia-v1](../../../../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): inventario, clases con miembros, secuencia por API, filtro/helpers, visor y evidencia E2E/SQL real.

Las normas no se heredan a satélites: estas obligaciones forman parte expresa del alcance de ambos repositorios.

## Services

Base revisada: 45a32a4111aaad6cb56e200549100e3d12186a4b. Crear constantes del dominio; parametrizar AcreditarAdministrador y aplicar matriz de nueve acciones. Adaptar solo la admisión interna de backfill a OPERAR, manteniendo SecurityException y requestId/actor. RunPageAsync y workers continúan sin HttpContext.

StartAsync/ResumeAsync de IStorageProcessingBackfillService y su implementación conservan nombres públicos por compatibilidad con el contrato existente y consumidores de StorageProcessingDispatchServiceTests; XML obligatorio y excepción LEG-07 individual, sin dispensa general. AcreditarOperador privado se nombra en español.

## API

Base revisada: 20bc26338af01d62f86a56b35430f0f7b23abf2e. Mantener [Authorize] y frontera actual. XML y filtro Swagger documental limitado a las nueve acciones; registro ConfigureSwaggerGen en DocumentProcessingServiceCollectionExtensions. No cambiar Program.cs ni añadir políticas runtime.

El generador Swagger vigente no carga XML; solo añadir remarks no permitiría observar los códigos. El filtro reutiliza IOperationFilter y los tipos/constantes existentes. Apply conserva el nombre impuesto por framework, con XML y excepción LEG-07; AddDocumentProcessing conserva el contrato público usado por Program/pruebas.

Cambios ajenos observados: DocuArchi.Api.csproj.user y appsettings.Development.json. Preservarlos, sin incorporarlos a commits de SCRUM-509 ni modificar su contenido.

## Evidencia y publicación

Conservar fuentes y binarios exactos de cada repo, y evidencia de regresión/aceptación/E2E en esta carpeta SCRUM. No reutilizar resultados históricos ni tratar dobles HTTP como E2E. Publicar Services/API solamente con diffs reales y revisión vigente; el manifiesto final fija siete SHA integrados, no los baselines de esta preparación.
