## Context

- Jira issue key: SCRUM-357
- Jira summary: REGLAS-VALIDACION-TERCERO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-357

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-12 - Reglas configurables de duplicidad para campos unicos dinamicos ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa deteccion de duplicidad configurable para terceros/remitentes dinamicos respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, DapperCrudEngine , QueryOptions , ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion de errores, Swagger/OpenAPI, extension method modular de DI, pruebas unitarias, integracion, E2E real y documentacion enterprise. RESTRICCIONES CRITICAS No hardcodear plantilla_validacion_id_plantilla_validacion . No hardcodear nombres productivos de campos como Nombre_Remitente , IDENTIFICACION , CORREO_ELECTRONICO o id_Dest_Ext en reglas de negocio. No aplicar reglas de duplicidad bloqueante sobre campos dinamicos que no sean unicos. No usar telefono, direccion, pais, departamento o municipio como bloqueo si Unico_campo = 0 . No mover logica de duplicidad al controller. No ejecutar SQL ni acceder a repositories desde controller. No contaminar DapperCrudEngine con logica difusa o reglas especificas de terceros. No romper la validacion exacta existente de DapperCrudEngine.InsertDynamicWithValidationAsync . No cambiar el flujo de resolucion por IdScript . No crear tablas o reglas dependientes del nombre fisico de la tabla dinamica. No exponer SQL, connection strings, rutas fisicas, tokens, datos sensibles ni excepciones crudas en message , errors o meta . Todo error nuevo debe pasar por ErrorCatalog, ErrorDescriptor y ErrorResponseFactory con requestId , UserMessage sanitizado y meta.Status . CONTRATO CONTROLLER OBLIGATORIO El controller impactado debe conservar obligatoriamente: [ApiController] . [Authorize] . ActionResult<AppResponses<TerceroOperacionResponseDto>> para crear y editar. claim defaulalias . requestId desde HttpContext.TraceIdentifier . validacion de permisos mediante ITercerosPlantillaValidacionPermissionService . delegacion exclusiva a ITercerosPlantillaValidacionService . Swagger/OpenAPI con request, response, codigos HTTP y wrapper AppResponses<T> . El controller debe prohibir SQL, acceso directo a repositories, uso directo de DapperCrudEngine , normalizacion, comparacion, lectura de reglas y cualquier logica de negocio. La unica frontera valida es Controller -> Service/use case. Regla canonica del skill: No SQL, no repository directo, delegar a service/use case. INYECCION DE DEPENDENCIAS Todo registro nuevo de DI debe hacerse mediante extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration);
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration); Prohibido agregar AddScoped , AddTransient , AddSingleton o AddHostedService directos en Program.cs . CONTEXTO ARQUITECTONICO El flujo moderno de terceros/remitentes ya permite crear y actualizar registros dinamicos usando metadata de campos_plantilla_validacion . La unicidad actual se evalua de forma literal a traves de Unico_campo , Campo_Iidenti_pqr , Campo_nombre_pqr y DapperCrudEngine.InsertDynamicWithValidationAsync . La deuda funcional detectada es que valores semanticamente equivalentes pueden pasar como distintos: 900.499.171-8
9004991718
NIT 900 499 171 8
900.499.171 EMSA
E.M.S.A.
EMSA S.A.S.
EMSA SAS Esta deuda no debe resolverse exigiendo que el usuario busque primero. La API debe validar duplicidad antes de crear o actualizar. BASE DE DATOS VALIDADA Ambiente local revisado: MySQL 5.1.37-community
database: docuarchi Tablas reales de configuracion: plantilla_validacion
campos_plantilla_validacion
relacion_script_plantilla Tabla dinamica real observada: destinatario_externo Columnas relevantes reales de campos_plantilla_validacion : Id_campo_Plantilla
Plantilla_Validacion_Id_Plantilla_Validacion
Nombre_Campo
Tipo_Campo
Unico_campo
Visible_Campo
Obligatorio_Campo
Campo_Primari_key
Campo_Iidenti_pqr
Campo_nombre_pqr
Campo_correo_electrnico_pqr
CAMPO_RELACION_GUIA
CAMPO_RELACION_RAD_INTERNA SQL base creado para este cambio: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\TercerosRemitentes\Sql\001-ra-terceros-reglas-duplicidad-mysql51.sql El SQL crea: ra_tercero_duplicidad_normalizador
ra_tercero_duplicidad_comparador
ra_tercero_regla_duplicidad
ra_tercero_regla_duplicidad_campo OBJETIVO FUNCIONAL Implementar una capa backend que evalue reglas configurables de duplicidad para terceros/remitentes antes de insertar o actualizar registros dinamicos. Endpoints impactados: POST /api/PlantillaRadicado/terceros
PUT /api/PlantillaRadicado/terceros/{idRegistro} La validacion debe: Resolver plantilla desde IdScript . Cargar metadata desde campos_plantilla_validacion . Cargar reglas activas desde ra_tercero_regla_duplicidad . Cargar campos de cada regla desde ra_tercero_regla_duplicidad_campo . Aplicar reglas solo sobre campos con Unico_campo = 1 cuando requiere_unico_campo = 1 . Normalizar valores segun codigo_normalizador . Comparar segun codigo_comparador . Buscar candidatos en la tabla dinamica de la plantilla. Bloquear, advertir o permitir segun accion . Ejecutar insert/update solo si la politica de duplicidad lo permite. UBICACION ESPERADA Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Rutas fisicas concretas a revisar/modificar: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs
MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs
tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionRepositoryTests.cs
Tools/e2e-agent/test/ DapperCrudEngine.cs debe revisarse solo para entender el comportamiento actual de unicidad literal. No debe recibir logica especifica de terceros. MODELO DE REGLAS La regla cabecera define alcance y decision: ra_tercero_regla_duplicidad
  id_regla_duplicidad
  plantilla_validacion_id_plantilla_validacion
  codigo_regla
  tipo_regla: SIMPLE | COMPUESTA | CANDIDATO
  accion: BLOQUEAR | ADVERTIR | PERMITIR_CON_CONFIRMACION
  prioridad
  umbral_score
  evaluar_creacion
  evaluar_edicion
  activo El detalle define campos participantes: ra_tercero_regla_duplicidad_campo
  id_regla_duplicidad
  id_campo_plantilla
  rol_campo
  codigo_normalizador
  codigo_comparador
  peso
  orden_llave
  obligatorio_para_regla
  requiere_unico_campo
  activo REGLA DE ALCANCE OBLIGATORIA La validacion bloqueante solo aplica si: campos_plantilla_validacion.Unico_campo = 1 Excepcion defensiva: Campo_Iidenti_pqr = 1 puede evaluarse como identidad critica solo si la regla configurada lo exige explicitamente y queda documentado. Para este ticket, por defecto: requiere_unico_campo = 1 Por lo tanto: Telefono con Unico_campo = 0 -> no bloquea.
Direccion con Unico_campo = 0 -> no bloquea.
Correo con Unico_campo = 0 -> no bloquea.
Pais/departamento/municipio con Unico_campo = 0 -> no bloquea. NORMALIZADORES MINIMOS Implementar normalizadores deterministas, sin dependencias externas pesadas: Codigo Uso Ejemplo TEXTO_BASICO Trim, mayusculas, espacios EMSA -> EMSA DOCUMENTO_COLOMBIA Documento/NIT literal normalizado NIT 900.499.171-8 -> 9004991718 NIT_BASE_DV NIT base y DV 900.499.171-8 -> base 900499171 , dv 8 NOMBRE_TERCERO Nombre/razon social E.M.S.A. -> EMSA NOMBRE_SIN_SUFIJO_JURIDICO Razon social sin sufijo EMSA S.A.S. -> EMSA EMAIL Correo CONTACTO@X.COM -> contacto@x.com Reglas de normalizacion: Remover tildes en nombres. Convertir nombres a mayusculas. Colapsar espacios. Remover puntuacion no significativa. No modificar el valor persistido original enviado por el usuario; la normalizacion es solo para comparar. No loguear valores completos de documentos, nombres o correos. COMPARADORES MINIMOS Codigo Uso Decision EXACTO_NORMALIZADO Igualdad despues de normalizar bloqueo/advertencia segun regla BASE_IGUAL Comparar base normalizada, util para NIT bloqueo/advertencia segun regla TOKENS Coincidencia por palabras relevantes candidato/advertencia No implementar fuzzy libre sin control de umbral, pruebas y documentacion. FLUJO SERVICE Integrar en TercerosPlantillaValidacionService : CrearAsync
  -> ValidateCrear
  -> SolicitaScriptFormularioAsync
  -> SolicitaCamposPlantillaValidacionPqr
  -> ValidateCamposGuardar
  -> EvaluarDuplicidadAsync(operacion: crear)
  -> si BLOQUEAR: retornar error controlado
  -> si ADVERTIR: retornar candidato/conflicto funcional sin insertar, salvo politica explicita
  -> CrearRegistroAsync
  -> ObtenerRegistroPorIdAsync
  -> response actual ActualizarAsync
  -> ValidateActualizar
  -> SolicitaScriptFormularioAsync
  -> SolicitaCamposPlantillaValidacionPqr
  -> ValidateCamposGuardar
  -> EvaluarDuplicidadAsync(operacion: editar, excluir idRegistro actual)
  -> si BLOQUEAR: retornar error controlado
  -> si ADVERTIR: retornar candidato/conflicto funcional sin actualizar, salvo politica explicita
  -> ActualizarRegistroAsync
  -> ObtenerRegistroPorIdAsync
  -> response actual REPOSITORY Crear repository especifico para reglas de duplicidad o extender repository existente si mantiene cohesion. Interfaces esperadas: public interface ITercerosDuplicidadReglasRepository
{
    Task<AppResponse<IReadOnlyList<TerceroReglaDuplicidad>>> ObtenerReglasActivasAsync(
        long idPlantillaValidacion,
        string defaultDbAlias,
        string requestId);

    Task<AppResponse<IReadOnlyList<TerceroDuplicidadCandidateRow>>> BuscarCandidatosAsync(
        string nombrePlantillaValidacion,
        string campoPrimaryKey,
        IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata,
        IReadOnlyCollection<TerceroDuplicidadConsultaCampo> camposConsulta,
        string defaultDbAlias,
        int? excluirIdRegistro,
        string requestId);
} Reglas: Usar DapperCrudEngine y QueryOptions para tablas de configuracion cuando sea posible. Para consulta dinamica contra tabla/campos configurados, validar identificadores con regex ^[a-zA-Z0-9_]+$ . Validar existencia de tabla y columnas contra INFORMATION_SCHEMA . Parametrizar valores. No concatenar valores de usuario. No usar nombres de tabla/columna provenientes del request. La tabla dinamica debe resolverse desde plantilla_validacion.Nombre_Plantilla . Los campos dinamicos deben resolverse desde campos_plantilla_validacion.Nombre_Campo . DTOs Y RESPONSE Agregar DTOs internos/externos solo donde sean necesarios. Response de conflicto recomendado: {
  "success": false,
  "message": "Ya existe un tercero con informacion equivalente.",
  "data": {
    "decision": "BLOQUEAR",
    "score": 160,
    "matchedRules": [
      "UNQ_NOMBRE_IDENTIFICACION_NORMALIZADA"
    ],
    "candidates": [
      {
        "idRegistro": 123,
        "displayName": "EMSA",
        "matchedFields": [
          "NOMBRE",
          "IDENTIFICACION"
        ]
      }
    ]
  },
  "errors": [
    {
      "code": "TERCEROS_DUPLICIDAD_DETECTADA",
      "message": "Ya existe un tercero con informacion equivalente."
    }
  ]
} No retornar valores completos sensibles si no son necesarios. Para identificaciones, preferir mascara parcial. ERROR CATALOG Agregar codigos: TERCEROS_DUPLICIDAD_REGLAS_CONFIG_INVALIDA
TERCEROS_DUPLICIDAD_DETECTADA
TERCEROS_DUPLICIDAD_CANDIDATO_REQUIERE_REVISION
TERCEROS_DUPLICIDAD_TABLA_INVALIDA
TERCEROS_DUPLICIDAD_CAMPO_INVALIDO
TERCEROS_DUPLICIDAD_EVALUACION_ERROR Cada error debe tener: HTTP status consistente. UserMessage funcional. Sanitizacion. requestId . meta.Status . OPENAPI / SWAGGER Actualizar documentacion OpenAPI de: POST /api/PlantillaRadicado/terceros
PUT /api/PlantillaRadicado/terceros/{idRegistro} Debe incluir: 200/201 segun contrato actual exitoso. 400 validacion funcional. 409 duplicidad bloqueante. Ejemplo de duplicidad por identificacion normalizada. Ejemplo de duplicidad compuesta por nombre + identificacion. Mantener AppResponses<T> . PRUEBAS OBLIGATORIAS Debe implementar y documentar pruebas focales segun impacto. No basta con pruebas unitarias aisladas; el cambio toca crear, editar, reglas configurables, metadata dinamica y query dinamica segura. Unitarias Service: No carga reglas si no hay plantilla resuelta. Ignora reglas inactivas. Ignora campos con Unico_campo = 0 cuando requiere_unico_campo = 1 . Bloquea identificacion normalizada equivalente. Bloquea NIT base equivalente. Detecta nombre con sufijo juridico si el campo nombre es unico. No bloquea correo si Unico_campo = 0 . No bloquea telefono si Unico_campo = 0 . En editar excluye el mismo idRegistro . Retorna error controlado si regla referencia campo inexistente. Repository: Lee reglas activas por plantilla_validacion_id_plantilla_validacion . Lee detalle ordenado por orden_llave . Valida tabla dinamica contra regex. Valida columna dinamica contra regex. Valida existencia en INFORMATION_SCHEMA . Parametriza valores de consulta. No consulta con nombres provenientes del request. Normalizadores: 900.499.171-8 , 900499171-8 , NIT 900 499 171 8 producen equivalencia. 900.499.171-8 y 900.499.171 coinciden por base. E.M.S.A. , EMSA , EMSA S.A.S. producen candidato segun regla. José  Pérez y JOSE PEREZ producen equivalencia de nombre. Integracion Repository lee reglas reales desde las tablas nuevas. Repository cruza reglas con campos_plantilla_validacion . Repository valida existencia de tabla dinamica en INFORMATION_SCHEMA . Repository valida existencia de columnas dinamicas en INFORMATION_SCHEMA . Service evalua crear y editar con metadata realista. ErrorCatalog retorna codigos controlados. DI resuelve todos los servicios nuevos desde extension method modular. E2E REAL OBLIGATORIO Crear prueba live en: Tools/e2e-agent/test/scrumXXXTercerosDuplicidadReglas.live.e2e.test.js Debe usar: Tools/e2e-agent/src/mysqlQuery.ps1 Debe resolver datos reales asi: SELECT
  rsa.Id_Script,
  pv.Id_Plantilla_Validacion,
  pv.Nombre_Plantilla
FROM ra_script_actividades rsa
INNER JOIN relacion_script_plantilla rsp
  ON rsp.script_actividades_id_script = rsa.Id_Script
INNER JOIN plantilla_validacion pv
  ON pv.Id_Plantilla_Validacion = rsp.Plantilla_Validacion_Id_Plantilla_Validacion
WHERE rsa.Id_Script = <idScriptConfigurado>
  AND rsa.Estado_Script = 1
  AND pv.Estado_Plantilla = 1
LIMIT 1; Luego consultar metadata real: SELECT *
FROM campos_plantilla_validacion
WHERE Plantilla_Validacion_Id_Plantilla_Validacion = <idPlantillaValidacionResuelto>
  AND Unico_campo = 1; Casos E2E minimos: Crear tercero base con identificacion formateada. Intentar crear tercero duplicado con identificacion sin formato. Intentar duplicado con NIT base sin DV. Intentar nombre equivalente si Campo_nombre_pqr = 1 y Unico_campo = 1 . Validar que campo no unico no dispare bloqueo. Editar tercero para duplicar otro registro y recibir conflicto. Las pruebas E2E deben limpiar datos creados si el ambiente lo permite y documentar cualquier dato residual. Si no se permite limpieza destructiva, usar prefijos controlados y registrar evidencia. DOCUMENTACION TECNICA Falta prohibido omitir documentacion tecnica. Crear documentacion enterprise obligatoria en la ruta: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-XXX-reglas-duplicidad-terceros/ Archivos obligatorios esperados por estandar: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos-Api.md
05-Pruebas.md
06-Observabilidad.md
07-Riesgos-Y-Compatibilidad.md
08-Diccionario-Datos.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Tambien puede incluir, si el ticket lo amerita: 02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
10-Diccionario-Datos.md La documentacion de funciones debe exigir funciones, parametros, retorno y errores: nombre de funcion/metodo
ruta fisica
responsabilidad
parametros
retorno
errores controlados
dependencias
reglas de seguridad Debe documentar: SQL aplicado o pendiente. Tablas nuevas. Relacion con campos_plantilla_validacion . Por que solo aplica sobre Unico_campo = 1 . Decision de no tocar DapperCrudEngine para reglas especificas. Casos reales validados. Riesgo de duplicados historicos ya existentes. Estrategia de backfill posterior si se requiere. OBSERVABILIDAD Agregar logs estructurados con: requestId alias usuarioId idScript idPlantillaValidacion nombrePlantilla operacion: crear/editar cantidadReglas cantidadCandidatos decision reglasCoincidentes durationMs errorCode metaStatus No loguear: documento completo correo completo nombre completo si es dato sensible SQL completo con valores SQL sensible connection strings passwords tokens contenido documental rutas fisicas sensibles CRITERIOS DE ACEPTACION SQL de configuracion versionado y compatible con MySQL 5.1. Backend lee reglas desde BD. Backend aplica reglas solo a campos unicos. Crear tercero bloquea duplicidad por identificacion normalizada. Crear tercero bloquea o advierte duplicidad compuesta segun configuracion. Editar tercero valida duplicidad excluyendo su propio id. Campos no unicos no bloquean. No hay hardcode de campos productivos. No hay logica de negocio en controller. No se modifica DapperCrudEngine con reglas especificas de terceros. Errores nuevos pasan por catalogo/factory. Swagger/OpenAPI actualizado. Pruebas unitarias, integracion y E2E real documentadas. Documentacion enterprise completa. Build y tests en verde. ENTREGABLE FINAL El entregable final debe incluir: SQL versionado y validado para MySQL 5.1. Modelos/DTOs internos y externos necesarios. Repository de reglas de duplicidad. Service o motor de duplicidad. Normalizadores y comparadores. Integracion en CrearAsync . Integracion en ActualizarAsync . ErrorCatalog, ErrorDescriptor y ErrorResponseFactory actualizados. Swagger/OpenAPI actualizado. Extension method modular de DI. Pruebas unitarias. Pruebas de integracion. E2E real con datos de MySQL. Documentacion tecnica enterprise en la ruta obligatoria. Evidencia de build/tests. Evidencia de prompt-review PASS si el flujo del ticket lo exige. INSTRUCCION FINAL Implementar la deteccion configurable de duplicidad de terceros/remitentes como capacidad de dominio, no como parche en el controller ni en el CRUD generico. La fuente de verdad para saber que campos participan es la metadata dinamica y las reglas en BD. Por defecto, solo campos con Unico_campo = 1 pueden producir bloqueo de duplicidad.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-357-reglas-validacion-tercero.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR validates OpenSpec, docs, E2E evidence and final orchestration after satellite repos are merged.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build succeeds and DTO contract compiles |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | build succeeds and models compile |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | build succeeds; DapperCrudEngine unchanged; dynamic identifiers validated |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | build succeeds; duplicate validation integrated before create/update |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | DI resolves services; API build succeeds |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all implementation repos | OpenSpec strict valid; E2E live passed; docs complete |
