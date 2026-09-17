## Context

- Jira issue key: SCRUM-400
- Jira summary: API-PINTAR-FORMULARIO-EXPEDIENT
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-400

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE Ruta absoluta de este prompt: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE.md Objetivo Implementar el endpoint orquestador para pintar el formulario moderno de creacion de expediente y normalizar los catalogos por dominio dueno del dato. Este prompt no implementa la escritura de expediente. Solo prepara el modelo inicial y define donde deben vivir los catalogos para evitar deuda tecnica. Rol Esperado Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en diseno de APIs enterprise, separacion de dominios, DTOs reutilizables, seguridad y migracion quirurgica desde legacy. Decision Arquitectonica Obligatoria No crear un mega catalogo bajo: GET /api/gestion-expedientes/catalogos/fondos
GET /api/gestion-expedientes/catalogos/organigramas
GET /api/gestion-expedientes/catalogos/responsables
GET /api/gestion-expedientes/catalogos/instrumentos Gestion Expediente puede orquestar catalogos mediante ExpedienteCreateModelService , pero no debe volverse dueno de Archivo, Estructura Organica, Usuarios, TRD ni Instrumentos Archivisticos. Evidencia Legacy A Preservar Ruta raiz legacy obligatoria: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\ Referencias legacy de lectura obligatoria: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\FormGaAgregarExpediente.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\WebFormGaEditarExpediente.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaExpediente.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaGestionInstrumento.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\Class_series_documentales.vb Legacy carga/valida para crear expediente: tipo expediente
tipo unidad documental
unidad conservacion
instrumento archivistico
serie/subserie
ciclo
fondo
organigrama/area
responsable
permisos de registro
fechas extremas
folios Endpoints Propuestos Gestion Expediente GET /api/gestion-expedientes/create-model
GET /api/gestion-expedientes/tipos-expediente Archivo GET /api/archivo/fondos
GET /api/archivo/ciclos
GET /api/archivo/unidades-conservacion
GET /api/archivo/tipos-unidad-documental Estructura Organica GET /api/estructura-organica/organigramas
GET /api/estructura-organica/areas?organigramaId=1 Usuarios GET /api/usuarios/responsables/search?texto=juan&limit=20 Instrumentos Archivisticos No se implementan aqui; deben consumirse desde el prompt 02: GET /api/instrumentos-archivisticos
GET /api/instrumentos-archivisticos/{idInstrumento}/series
GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos
GET /api/instrumentos-archivisticos/{idInstrumento}/retencion DTOs Sugeridos public sealed class ExpedienteCreateModelDto
{
    public ExpedienteCapabilitiesDto Capabilities { get; set; } = new();
    public List<TipoExpedienteDto> TiposExpediente { get; set; } = new();
    public List<TipoUnidadDocumentalDto> TiposUnidadDocumental { get; set; } = new();
    public List<UnidadConservacionDto> UnidadesConservacion { get; set; } = new();
    public List<FondoDto> Fondos { get; set; } = new();
    public List<OrganigramaDto> Organigramas { get; set; } = new();
    public List<AreaOrganicaDto> AreasIniciales { get; set; } = new();
    public List<InstrumentoArchivisticoDto> InstrumentosIniciales { get; set; } = new();
    public ExpedienteCreateDefaultsDto Defaults { get; set; } = new();
}

public sealed class ExpedienteCreateDefaultsDto
{
    public int? IdOrganigrama { get; set; }
    public int? IdArea { get; set; }
    public int? IdResponsable { get; set; }
    public DateTime FechaExtremaInicial { get; set; }
}

public sealed class CatalogoItemDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class ResponsableGestionDto
{
    public int IdResponsable { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Identificacion { get; set; }
    public string? Cargo { get; set; }
    public string? Area { get; set; }
} Servicios Que Debe Orquestar CreateModel IExpedienteCapabilitiesService
IInstrumentoArchivisticoService
ITipoExpedienteService
ITipoUnidadDocumentalService
IUnidadConservacionService
IFondoService
IOrganigramaService
IAreaOrganicaService Si alguno no existe, crearlo en el dominio dueno real del dato, no como subcatalogo privado de expediente. Rutas Canonicas Esperadas D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionDocumental\Expedientes\GestionExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionDocumental\Archivo\ArchivoCatalogosController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionDocumental\EstructuraOrganica\EstructuraOrganicaController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Usuarios\ResponsablesGestionController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\IExpedienteCreateModelService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ExpedienteCreateModelService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Archivo\
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EstructuraOrganica\
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Usuarios\
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestionDocumental\Expedientes\ExpedienteCreateDtos.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestionDocumental\Archivo\
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestionDocumental\EstructuraOrganica\
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\Usuarios\ Reglas Funcionales GET /create-model debe validar permiso gd.exp.registrar o equivalente. Retornar solo catalogos iniciales necesarios para pintar formulario. No retornar responsables masivos; usar GET /api/usuarios/responsables/search . No retornar series/subseries masivas si dependen de instrumento y area. Instrumentos iniciales deben respetar scope desde backend. areas debe validar organigramaId y alcance del usuario. Catalogos con estado deben filtrar activos por defecto si aplica. El ExpedienteCreateModelService solo orquesta; no copia logica interna de cada dominio. Pruebas Obligatorias Usuario sin permiso de crear recibe 403 o error funcional. Usuario con permiso recibe modelo inicial. Instrumentos iniciales respetan scope. No retorna responsables masivos. No retorna series/subseries masivas. Fondos retorna catalogo normalizado. Unidades de conservacion retorna activos. Organigramas respeta permisos. Areas filtra por organigrama. Responsables search exige texto minimo o limit defensivo. No existe nuevo mega endpoint /api/gestion-expedientes/catalogos/* para dominios ajenos. RESTRICCIONES CRITICAS No crear /api/gestion-expedientes/catalogos/* como bolsa de todo. No mezclar create-model con POST /api/gestion-expedientes . No devolver datos sensibles de usuarios. No mezclar instrumentos archivisticos aqui; instrumentos tienen prompt propio. No duplicar repositories si ya existen services reutilizables. Entregable Final ANEXO ENTERPRISE OBLIGATORIO CONTEXTO Este prompt depende de las capacidades previas de seleccion de expediente e instrumentos archivisticos. No debe duplicar capacidades ya definidas; debe ubicar documentacion existente y actualizar documentacion existente. Si no se encuentra, solicitar ruta al usuario. Contrato Del Controller Ruta fisica canonica: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/Expedientes/ Exigir [ApiController] , [Authorize] , ActionResult<AppResponses<T>> , Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . No SQL, no acceso directo a repositories, delegar a service/use case. Contrato De Errores Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con requestId , Code , UserMessage , metaStatus . No exponer SQL, stack traces, rutas fisicas, tokens, passwords, connection strings, contenido documental ni SQL sensible. Repository Repository debe usar DapperCrudEngine , QueryOptions , parametros y DefaultAlias desde backend/claim. Prohibido concatenar SQL. CRITERIOS DE ACEPTACION Controller usa [ApiController] , [Authorize] , Swagger/OpenAPI y AppResponses<T> . Controller no contiene SQL ni repository directo. Repository usa DapperCrudEngine y QueryOptions . Errores incluyen requestId , Code , UserMessage y sanitizacion. Prueba unit y prueba focal pasan. Build pasa. Documentacion tecnica queda actualizada. DOCUMENTACION TECNICA Ruta obligatoria: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/Expedientes/Core/SCRUM-000-catalogos-expediente/ Debe contener 01-Resumen.md , 02-Cambios-Tecnicos.md , 04-Funciones.md , 05-Pruebas.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md , Diagramas/04-Clases.md . Documentar funciones, parametros, retorno y errores. Observabilidad Registrar requestId , usuarioId , fase/stage , durationMs , errorCode , metaStatus . No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. El cierre debe incluir endpoints por dominio, service orquestador, DTOs, permisos, pruebas, build y documentacion de separacion de responsabilidades.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-400-api-pintar-formulario-expedient.

## Decisiones de pruebas E2E reales

### D-01 Reutilizar el agente E2E existente

La prueba viva de SCRUM-400 debe extender `Tools/e2e-agent` y reutilizar el patrón probado por
`test/scrum394ExpedientesSeleccion.live.e2e.test.js`, `run-scrum396-real.ps1` y la evidencia de
`test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js`. No se crea un framework,
cliente HTTP, mecanismo de autenticación ni ejecutor de consultas paralelo.

La implementación reutiliza obligatoriamente:

- `src/auth` para obtener un JWT real.
- `src/config` y `config.local.json` para resolver configuración sin versionar secretos.
- `src/httpClient` y `src/utils.joinUrl` para consumir la API real.
- `src/mysqlQuery.ps1` para descubrir y contrastar fixtures reales mediante una conexión resuelta
  por alias; las credenciales o cadenas no se escriben en reportes.
- `node:test` y `node:assert/strict` para las aserciones.
- compilación aislada, `Start-Process` oculto, espera de Swagger, timeout, cierre de la API y retiro
  de variables sensibles siguiendo `run-scrum396-real.ps1`.
- evidencia sanitizada `summary.json` y `report.html` siguiendo el esquema operativo de SCRUM-405.

### D-02 La E2E viva es un gate y no una prueba opcional

El runner de SCRUM-400 debe fallar cuando falten credenciales, conexión o fixtures obligatorios;
cuando la prueba quede `skip`; cuando la API no inicie; cuando falle un escenario; o cuando no se
genere evidencia con estado `passed`. El inventario `e2e:inventory` es una prevalidación y no
sustituye esta ejecución.

### D-03 Alcance del recorrido real

La prueba debe autenticar contra la API local integrada y recorrer `create-model` y los catálogos
por dominio implementados por SCRUM-400. Debe contrastar con datos reales los filtros que puedan
verificarse de forma determinista, validar autorización y límites defensivos, y comprobar que el
modelo inicial no incluya responsables ni series/subseries masivas. El endpoint de escritura de
expedientes permanece fuera de alcance.

### D-04 Diagrama técnico AS-BUILT en texto

Al finalizar la implementación se debe incorporar, dentro de la documentación técnica de
SCRUM-400, un esquema monoespaciado de texto plano con cajas, flechas y decisiones. No se acepta
Mermaid, una imagen ni un flujo prospectivo. El esquema se construye después de inspeccionar el
código final y representa el recorrido completo `Cliente -> Controller -> Service -> Repository ->
Respuesta` para cada operación implementada.

Cada bloque debe identificar rutas HTTP, atributos de autorización, clases/interfaces, nombres
exactos de métodos, parámetros y tipos, retornos, validaciones, claims, reglas de negocio, filtros,
consultas delegadas y resultados. Las bifurcaciones deben mostrar condiciones reales, caminos por
rol o alcance cuando existan, alternativas, colecciones vacías y errores con sus códigos HTTP y
códigos funcionales. Si una capa no participa en una operación, el esquema debe declararlo en vez
de inventar un componente.

La fuente de cada símbolo será una ruta relativa y verificable del repositorio correspondiente. El
diagrama deberá actualizarse después del último cambio de implementación y revisarse contra las
firmas compiladas y las pruebas finales para evitar documentación desactualizada.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinador

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTOs públicos compilados |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | consultas parametrizadas verificadas |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | reglas, scope y errores verificados |
| 4 | DocuArchi.Api | consumer | architecture_guard | MiApp.DTOs, MiApp.Repository, MiApp.Services | Swagger y composición verificados |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | evidencia viva, documentación, UML y AS-BUILT actualizados |

## Arquitectura confirmada por inspección

### Alcance y repositorios

- `MiApp.DTOs`: contratos públicos del modelo inicial y catálogos.
- `MiApp.Repository`: repositorios de lectura por dominio mediante `IDapperCrudEngine` y
  `QueryOptions`.
- `MiApp.Services`: servicios propietarios y `IExpedienteCreateModelService` como orquestador.
- `DocuArchi.Api`: controllers delgados y extensión DI `AddGestionExpedientes`.
- `DocuArchiCore`: OpenSpec, pruebas focales/E2E y documentación técnica.
- `MiApp.Models`: no participa; no hay entidad persistente nueva.

### Fuentes de datos verificadas

Las consultas se resuelven exclusivamente con el alias autenticado `defaulalias`:

- tipos de expediente: `ra_tipo_expediente`, activos por `ESTADO_TIPO = 1`.
- tipos de unidad documental: `tipos_unidad_documental`.
- unidades de conservación disponibles para expediente: `tipo_unidad_conservacion`, filtradas por
  `ACTIVO_PARA_EXPEDIENTE = 1` (no instancias físicas de `unidad_conservacion`).
- fondos: `ra_de_fondo_documental`, activos por `estado_ciclo_archivo = 1`.
- ciclos: `ra_de_tipos_ciclos_archivo`, activos por `estado_ciclo_archivo = 1`.
- organigramas: `registro_organigrama`, activos por `ESTADO_ORGANIGRAMA = 1`.
- áreas: `areas_depart_radicacion`, pertenecientes al organigrama solicitado y activas según los
  estados públicos existentes; para usuario no manager se intersectan con
  `ra_area_departamento_permitida_usuario_gestion`.
- responsables: `remit_dest_interno`, activos, con búsqueda mínima y límite defensivo; solo se
  proyectan identificador, nombre, identificación, cargo y área.

### Seguridad confirmada

`create-model` exige el permiso existente
`DocuArchiPermissionsGD.GA_REGISTRA_EXPEDIENTES` (`gd.exp.registrar`). Claims y alcance se resuelven
mediante `ICurrentUserService`; el cliente no envía alias, usuario ni permisos. El manager usa
`DocuArchiPermissionsGD.GA_MANAGER_GESTION`. Los instrumentos iniciales se obtienen reutilizando
`IInstrumentoArchivisticoQueryService`, que ya aplica `IInstrumentoArchivisticoScopePolicy`.

### Contratos y no-alcance

Se implementan las rutas propuestas por dominio y `GET /api/gestion-expedientes/create-model`.
No se crea `POST /api/gestion-expedientes`, no se crean rutas
`/api/gestion-expedientes/catalogos/*`, no se cargan responsables ni series/subseries en el modelo
inicial y no se introduce persistencia nueva.
