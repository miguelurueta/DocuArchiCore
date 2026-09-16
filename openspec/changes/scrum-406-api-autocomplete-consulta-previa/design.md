## Context

- Jira issue key: SCRUM-406
- Jira summary: API-AUTOCOMPLETE-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-406

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt de implementación — Backend autocomplete de Consulta Previa Rol Actúa como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa de extremo a extremo el autocomplete de campos de Consulta Previa respetando la arquitectura modular, AppResponses<T> , aislamiento multiempresa y código existente. No inventes clases, tablas, campos, permisos ni respuestas. Antes de editar, inspecciona las implementaciones reales citadas. Si la evidencia obliga a cambiar este diseño, justifica y documenta la desviación. Lectura obligatoria Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/EXPLORACION-AUTOCOMPLETE-CAMPOS-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-07-PRUEBAS-CONTRATO-SEGURIDAD-OBSERVABILIDAD.md Código vigente que debes revisar completo: DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Estructura/
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ Referencia reutilizable, no contrato a copiar: DocuArchi.Api/Controllers/PlantillaRadicacionController.cs
MiApp.DTOs/DTOs/General/GeneralDtos.cs
MiApp.Repository/Repositorio/Radicador/CamposDinamicosPlantillaRepository.cs Objetivo Entregar sugerencias de campos habilitados sin permitir que el cliente seleccione alias, tabla o columna física: Cliente autenticado
 -> ConsultaPreviaRadicadoController
 -> ConsultaPreviaRadicadoService (fachada)
 -> servicio específico Autocomplete
 -> resolución servidor de plantilla/campo/proveedor
 -> repository o adaptador autorizado
 -> AppResponses<DTO de sugerencias> Contrato coordinado Ruta objetivo, salvo ajuste exigido por una convención real y documentado: POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete
Authorization: Bearer {token}
Content-Type: application/json Request lógico: {
  "tipo": "entrante",
  "texto": "car",
  "limite": 20,
  "contexto": {}
} Response lógico: {
  "success": true,
  "message": "Sugerencias obtenidas correctamente.",
  "data": {
    "nombreCanonico": "remitente",
    "items": [
      { "value": "CAMARA DE COMERCIO", "label": "Cámara de Comercio" }
    ],
    "hasMore": false
  },
  "errors": []
} Regla crítica: value debe ser el valor almacenado o consultable por ConsultaPreviaRadicadoQueryService mediante Filtros[].Valor . No retornes un ID técnico si el campo del radicado contiene el nombre. label es la representación visible. El JSON debe respetar la política real de serialización; no dupliques casing. Implementación requerida Metadata de estructura Extiende aditivamente el campo de estructura para informar control y configuración: {
  "nombreCanonico": "remitente",
  "tipoDato": "text",
  "control": "autocomplete",
  "autocomplete": {
    "enabled": true,
    "minSearchLength": 2,
    "maxResults": 20
  }
} Determina con evidencia cómo Comportamiento_Campo u otra configuración real identifica el control. No conviertas globalmente los campos text . Si no hay configuración confiable, detén esa decisión y documenta el bloqueo en vez de inferirla. Organización Usa las carpetas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Autocomplete/ La fachada permanece en Core/ . No crees .cs directamente en la raíz ConsultaPrevia/ . El controller no debe inyectar repositories. Nombres orientativos, sujetos a convención real: IConsultaPreviaRadicadoAutocompleteService
ConsultaPreviaRadicadoAutocompleteService
IConsultaPreviaRadicadoAutocompleteRepository
ConsultaPreviaRadicadoAutocompleteRepository Extiende la fachada existente si el controller conserva una sola dependencia. Evita interfaces o providers vacíos sin más de una estrategia real. Validaciones y negocio Implementa y prueba: idPlantilla > 0 ; nombreCanonico no vacío y perteneciente a la plantilla; tipo dentro del catálogo real, inicialmente entrante / saliente ; campo visible y autocomplete habilitado; texto normalizado y longitud mínima configurada; límite acotado por servidor; contexto limitado a claves permitidas; proveedor y fuente autorizados; cero coincidencias retorna éxito con items: [] ; resultados ordenados y sin duplicados; propagación de CancellationToken . No agregues bifurcaciones por rol si no existe un permiso/policy real. Seguridad obligatoria Mantén [Authorize] . Obtén defaulalias y usuarioid mediante IClaimValidationService como el controller actual. Nunca recibas tenant, alias o usuario desde el body. Prohíbe en el contrato defaultDbAlias , tbl_control , name_campo , SQL, tabla y columna. Resuelve identificadores físicos mediante allowlist/configuración del servidor. Parametriza texto y filtros. Conserva aislamiento del tenant en providers/adaptadores. No expongas ex.Message , SQL, conexión, rutas o stack trace. No registres JWT, Authorization ni datos sensibles completos. Aplica rate limit solo si queda configurado y probado realmente. Queda prohibido reutilizar ParameterAutoComplete como request público. Repository Reutiliza IDapperCrudEngine y QueryOptions si corresponden al patrón real: valida metadata de plantilla/campo; traduce nombre canónico mediante allowlist servidor; resuelve fuente entrante/saliente con la misma regla del query vigente; aplica filtros funcionales aprobados; impone orden y límite servidor. Los valores del request nunca se concatenan en SQL. Si tabla/columna no son parametrizables, deben surgir exclusivamente de una lista cerrada. Documenta tabla/vista, columna buscada/retornada, filtros, operador, orden, límite, deduplicación y cancelación finalmente usados. Estrategias No fuerces SELECT DISTINCT para todo. Determina cuáles estrategias existen realmente: catálogo estático; valores históricos distintos; remitente/tercero; destinatario restringido; radicado; sin autocomplete. Si reutilizas servicios legacy, encapsúlalos con un adaptador de dominio, conserva su seguridad y traduce el resultado a value/label . No expongas idValue/texValue sin validar semántica. Errores Extiende ConsultaPreviaRadicadoErrorCatalog y la factory existente. No crees otro formato. Cubre únicamente ramas reales: request/claim inválido, campo no permitido, autocomplete no habilitado, repository y error inesperado. El controller usa el HTTP resuelto por catálogo/factory y declara ProducesResponseType coherente. No anuncies 403 , 404 , 422 o 429 si el código final no los produce. DI y OpenAPI Registra implementaciones en los módulos DI existentes. Agrega prueba de resolución del grafo. Documenta request, response y errores en OpenAPI siguiendo las convenciones del controller. Compatibilidad No rompas estructura ni query actuales. Campos sin autocomplete conservan su control. select y Opciones siguen funcionando. No migres consumidores del endpoint legacy. No cambies el operador del query sin justificar la semántica del valor. No introduzcas WebForms, SQL concatenado ni nombres HTML legacy. Pruebas obligatorias Unitarias validaciones y normalización; campo inexistente/invisible/deshabilitado; longitud y límite; selección de estrategia; mapeo value/label ; cero resultados; errores sanitizados; fachada delega correctamente. Repository/integración fuente física solo desde allowlist; request no altera tabla/columna/alias; query parametrizada; filtros, orden y límite reales; aislamiento tenant y entrante/saliente; duplicados, cancelación y fallo de acceso. Controller/contrato autenticación requerida; claims ausentes/inválidos; caso válido y cada HTTP real; AppResponses<T> , requestId y OpenAPI; composición DI. E2E real Con API desplegada y datos controlados, sin mocks: obtener estructura de una plantilla real; verificar campo control=autocomplete ; consultar sugerencias reales; enviar el value al endpoint query; comprobar el radicado esperado; validar cero resultados y campo no autorizado; probar aislamiento entre empresas; cubrir entrante/saliente; cubrir provider especializado si existe. Si el ambiente impide E2E, deja comando/datos requeridos y bloqueo explícito. No denomines E2E a pruebas con HTTP o repository mockeados. As-built obligatorio Actualiza dentro del mismo cambio: Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md Elimina todos los [POR IMPLEMENTAR] y agrega archivos/líneas, firmas reales, validaciones, decisiones, permisos si existen, filtros, fuente física, respuestas, HTTP y pruebas del commit final. No cierres si el diagrama contradice el código. Tarea obligatoria de documentación técnica verificable Actúa también como arquitecto de software senior responsable del cierre documental. Ejecuta esta tarea después de estabilizar la implementación y antes de declarar terminado el cambio. Esta subtarea debe producir un esquema técnico detallado con cajas, flechas y decisiones que muestre el recorrido completo: Cliente → Controller → Service → Repository/adaptador → Respuesta Dentro de cada bloque especifica las clases y métodos reales, parámetros y tipos, validaciones, reglas de negocio y seguridad, filtros aplicados y resultados. Representa bifurcaciones por rol o condición únicamente cuando existan en el código, caminos alternativos y salidas de error con sus códigos HTTP reales. El esquema debe reflejar fielmente el código finalmente implementado, sin inventar comportamientos ni omitir decisiones. Actualízalo al finalizar la implementación y entrégalo como parte del mismo cambio. 1. Validación contra el código Inspecciona el código fuente final antes de documentar. Define explícitamente los módulos y repositorios incluidos en la revisión. Documenta únicamente componentes y comportamientos implementados. Corrige inconsistencias entre documentación y código. Identifica y enumera todo elemento que no puedas verificar. No presentes nombres orientativos de este prompt como símbolos reales si finalmente no fueron implementados. 2. Diagramas Actualiza los diagramas para representar clases, componentes, relaciones y flujos reales. En diagramas de secuencia, identifica cada clase participante y los nombres exactos de métodos o funciones. Incluye parámetros con sus tipos y retornos según las firmas finales. Representa validaciones, condiciones, errores y flujos alternativos implementados. Mantén trazabilidad entre cada diagrama y los archivos que respaldan su contenido. Define una convención explícita para distinguir: símbolos resolubles del código; actores externos; elementos conceptuales que no corresponden a símbolos del código. No excluyas símbolos internos de la validación automática etiquetándolos indebidamente como conceptuales. Como mínimo, el inventario explícito de diagramas requeridos debe cubrir, cuando apliquen al código final: flujo end-to-end Cliente → API → datos → respuesta
secuencia de solicitud exitosa
secuencia de validación/error
componentes y dependencias
decisiones de proveedor/fuente Si la estructura documental vigente exige nombres o ubicaciones concretas, consérvalos y documenta el inventario definitivo en la prueba. 3. Casos de uso Identifica todos los casos de uso implementados dentro del alcance de autocomplete. Para cada caso documenta actor, precondiciones, flujo principal, alternativos, errores y resultados. Relaciona cada caso con endpoint, controller, servicio, repository/adaptador y métodos participantes. Incluye como mínimo, si existen finalmente: obtener metadata, buscar sugerencias, resolver proveedor, manejar cero resultados, rechazar campo no permitido y aplicar el valor a la consulta. No declares como implementado un caso cubierto solo por diseño o por un mock. 4. Inventario técnico Elabora un inventario completo del alcance implementado: APIs/endpoints, repositories, services, clases, métodos, funciones, DTOs, interfaces e implementaciones. Utiliza esta estructura: Tipo Repositorio Ruta del archivo Clase o interfaz Nombre exacto Parámetros y tipos Retorno Descripción Relaciones o dependencias Reglas: Para endpoints agrega verbo HTTP, ruta completa, autorización y DTOs de entrada/salida. Para DTOs documenta propiedades, tipos, obligatoriedad y validaciones. Usa rutas relativas a la raíz de cada repositorio. Identifica expresamente el repositorio al que pertenece cada archivo. Cuando un campo no aplique escribe No aplica . Distingue interfaz de implementación y registra su relación. Incluye símbolos frontend referenciados por el flujo compartido cuando se actualice el as-built coordinado. 5. Prueba automática de documentación Incorpora una prueba automática que valide diagramas y referencias al código: Reutiliza la infraestructura de pruebas y CI existente. Define en código de prueba un inventario explícito de diagramas requeridos; no valides únicamente los archivos encontrados. Falla cuando falta cualquiera de los diagramas requeridos. Valida la sintaxis del formato de diagrama realmente utilizado. Comprueba que clases, interfaces, métodos, funciones y DTOs referenciados existan. Valida que cada método pertenezca a la clase/interfaz indicada. Valida parámetros, tipos y retornos contra la firma implementada. Distingue correctamente las sobrecargas. Utiliza análisis estructural, Roslyn, TypeScript Compiler API o metadatos del compilador según el lenguaje; no te limites a grep , regex o coincidencias de texto. Excluye de resolución únicamente actores externos y elementos conceptuales identificados por la convención documental. Falla ante sintaxis inválida, símbolo inexistente, pertenencia incorrecta o firma inconsistente. Cada fallo debe indicar archivo de diagrama, símbolo y motivo. Integra la prueba en el pipeline CI real siguiendo su convención. Ejecuta la prueba y documenta comando, ambiente y resultado. Si no puede ejecutarse, explica el bloqueo y no afirmes que pasó. La documentación debe aclarar expresamente que esta prueba valida existencia y correspondencia estructural, pero no demuestra por sí sola fidelidad completa del comportamiento ni cobertura total de casos de uso. 6. Alcance de la subtarea documental Durante esta subtarea de cierre: actualiza la documentación existente respetando estructura y convenciones; no modifiques lógica productiva de la aplicación; solo se permiten cambios en documentación, pruebas de documentación, dependencias estrictamente necesarias para esas pruebas y configuración de CI; si detectas una inconsistencia funcional, repórtala y corrígela mediante la fase funcional correspondiente, no la ocultes cambiando el diagrama; verifica consistencia entre diagramas, casos de uso, inventario y código; no declares cobertura completa si quedan componentes sin revisar; enumera pendientes de validación. Esta limitación aplica a la subtarea documental posterior a la implementación; no elimina el alcance funcional definido en las secciones anteriores del prompt. 7. Entrega documental Entrega junto con el cambio: documentación y diagramas actualizados; inventario técnico completo del alcance revisado; casos de uso trazados al código; prueba automática de documentación; integración CI de esa prueba; comando y resultado real de ejecución; inconsistencias corregidas; elementos no verificables y pendientes; resumen de archivos modificados. Verificación y entrega Ejecuta builds y pruebas focales de cada repositorio satélite modificado y del host API. Ejecuta git diff --check ; respeta cambios ajenos. Entrega: archivos modificados; contrato final; seguridad aplicada; comandos/resultados de build y test; evidencia E2E o bloqueo; enlace al as-built; riesgos residuales. Aceptación Existe recorrido real Controller → Service → Repository/adaptador → Response. El navegador no controla alias, tabla ni columna. Metadata habilita explícitamente el control. value es compatible con Filtros[].Valor . Tenant/usuario proceden de claims. Contrato, errores, DI y OpenAPI están probados. E2E recorre sugerencia y query con dato real. El as-built refleja el commit final y no contiene marcadores.

## Approach

- **D-01 Catálogo híbrido:** metadata real de `detalle_plantilla_radicado` prueba pertenencia/estado/comportamiento; un catálogo interno versionado autoriza estrategia y columna. Ninguna fuente habilita autocomplete por sí sola.
- **D-02 Campos dinámicos:** solo son candidatos los campos activos/visibles, `campo_sistema != 1`, `Comportamiento_Campo = DIGITACION` y autorizados. `campo_sistema = null` no habilita.
- **D-03 Campos fijos:** todos permanecen en alcance. `fechaRadicacion` conserva rango sin autocomplete; `remitente`, `destinatario` y `radicado` usan proveedores especializados; los restantes usan la estrategia autorizada individualmente.
- **D-04 Fuente física:** la fuente histórica es `rad_gestion AS r`; `tipo` se traduce a `Tipo_radicado_plantilla = 1|2` y siempre se filtra `idPlantilla`. Query y Autocomplete compartirán un resolvedor.
- **D-05 Frontera pública:** el navegador solo envía plantilla/campo canónico en ruta y `tipo`, `texto`, `limite`, `contexto` en body. En v1 `contexto` debe ser `{}`. Claims, proveedor, tabla y columna son internos.
- **D-06 Seguridad:** `[Authorize]`; `IClaimValidationService` obtiene `defaulalias` y `usuarioid`. JWT inválido produce `401`; claim ausente/inválido conserva el patrón actual `400`. No se inventan políticas o roles.
- **D-07 Resultados y datos:** `{value,label}`, donde `value` es filtrable por Query; límite default 20, máximo 50, fuera de rango `400`; `hasMore` usa `limit + 1`; `distinct_values` usa `IDapperCrudEngine`, `QueryOptions` y `RawParameters`.
- **D-08 Cierre:** el AS-BUILT se actualiza desde el commit final después de pruebas; no se publica con marcadores o contradicciones.

### Componentes

```text
Cliente autenticado
  -> ConsultaPreviaRadicadoController
  -> IConsultaPreviaRadicadoService (fachada)
  -> IConsultaPreviaRadicadoAutocompleteService
  -> resolvedor/catálogo de campos y proveedores
  -> DistinctValuesRepository o adaptador especializado
  -> AppResponses<ConsultaPreviaAutocompleteResponseDto>
```

Los DTO públicos residen en `MiApp.DTOs`. Los tipos internos se ubican en la capa propietaria; `MiApp.Models` cambia únicamente para metadata/modelos de repository demostrados. La DI se amplía en `ConsultaPreviaRadicadoServiceCollectionExtensions`, nunca directamente en `Program.cs`.

### Compatibilidad y frontend

El backend no cambia el endpoint legacy ni sus consumidores. La integración frontend posterior pertenece únicamente a `src/modules/radicacion/consulta`, con adaptador estricto de estructura; no modifica `CampoPlantillaDTO`, `useAutocompleteCamposPlantilla`, su renderer ni `documentalWorkbench`.

### Riesgos y mitigación

- Semántica `value/label` de tercero/destinatario: no se reutilizan los servicios legacy que retornan IDs técnicos o requieren contexto ajeno al contrato. Providers especializados validan las columnas cerradas `r.Remitente_Cor` y `r.Destinatario_Cor` y devuelven el texto histórico que Query filtra directamente.
- Columnas dinámicas: doble validación en Service y Repository.
- `IDapperCrudEngine.GetAllAsync` no acepta `CancellationToken`: comprobar antes/después y no documentar cancelación SQL activa.
- Rendimiento de descripciones largas: habilitación individual, mínimo de búsqueda y límites estrictos.
- E2E dependiente de ambiente/datos: inventario previo y bloqueo formal si no existe escenario real.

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

Final integration PR: required in `DocuArchiCore` after satellite PRs merge.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contract/tests and backward-compatible structure metadata pass |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs merged | metadata model build/tests pass |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs + MiApp.Models merged | allowlist, QueryOptions and repository focal tests pass |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs + MiApp.Models + MiApp.Repository merged | resolver/providers/facade/error tests pass |
| 5 | DocuArchi.Api | implementation | repo_build | functional satellites merged | controller, claims, OpenAPI and DI tests pass |
| 6 | DocuArchiCore | final_integration | full_reconstruct | functional satellites merged | strict OpenSpec, focal/integration tests, E2E evidence, AS-BUILT and architecture review pass |
