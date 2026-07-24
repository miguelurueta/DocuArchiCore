## Context

- Jira issue key: SCRUM-347
- Jira summary: IMPLEMENTACION-TERCERO-UBICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-347

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-08 - Ubicacion condicional Pais/Departamento/Municipio ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Migra la funcionalidad legacy de ubicacion para terceros/remitentes sin trasladar deuda tecnica WebForms, SQL concatenado, nombres mal escritos ni dependencias de UI al codigo moderno. Implementa API critica respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, DapperCrudEngine , QueryOptions , ErrorCatalog, Swagger/OpenAPI y documentacion enterprise. CONTEXTO La funcionalidad legacy de plantilla de validacion no siempre muestra campos de ubicacion. Los campos Pais , Departemento y Municipio solo aplican cuando la opcion de ubicacion esta habilitada para el script/plantilla. Contexto frontend que debe quedar acoplado al contrato backend: D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion\terceros-remitentes\frontend
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\api\Clienteaxios.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\api\ApiResponse.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\utils\radicacionOptionMappers.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\hooks\useAutocompleteCamposPlantilla.ts El frontend usa clienteApi , React Query y ApiResponse<T> camelCase. El contrato backend debe ser consumible desde: src/modules/radicacion/services/radicacionTerceros.service.ts
src/modules/radicacion/hooks/useRadicacionTerceros.ts
src/modules/radicacion/types/radicacionTerceros.types.ts
src/modules/radicacion/components/TerceroValidacionModal.tsx No disenar el contrato nuevo como extension de CampoPlantillaDTO ni de ConfigServiceDrowlisDTO ; esos tipos existen para flujos legacy de datos especializados. La ubicacion de terceros debe usar DTOs modernos y un mapper de compatibilidad en el borde del frontend. Ruta legacy obligatoria para revisar antes de implementar: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Defaul\Class_config_general_service.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormGestionPlantillasvalidacion.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\radicacion\WebFormGestionPlantillasvalidacion.js Funciones legacy fuente: ClassRadicador.Retorna_Estado_Ubicacion_Plantilla_Validacion . Class_plantilla_validacion.Solicita_estructura_plantilla_validacion_externos . Class_config_general_service.Solicita_datos_drowlist_form_control . WebService_plantilla_validacion.Service_solicita_estructura_formulario_registro_validacion_externo_id . WebFormGestionPlantillasvalidacion.aspx.vb carga server-side de PAIS , DEPARTEMENTO , MUNICIPIO . ANALISIS LEGACY OBLIGATORIO Gate de ubicacion El estado se obtiene con la logica legacy: select Habilita_Ubicacion
from relacion_script_plantilla
inner join plantilla_validacion as pv
  on pv.Id_Plantilla_Validacion = plantilla_validacion_id_Plantilla_Validacion
where script_actividades_id_script = @idScript Regla funcional: Habilita_Ubicacion = 1 : la API puede exponer metadata de ubicacion. distinto de 1 , null o sin registros: la API no debe forzar campos de ubicacion. Catalogos legacy El legacy configuraba dropdowns asi: Pais:
  tabla: pais_radicacion
  primary: Id_Pais_Radicacion
  value: Nombre_Pais
  orden: Nombre_Pais asc
  condicion: Estado_Pais = 1 en clases especificas; sin condicion en algunos paths genericos.
  default legacy: COLOMBIA
  destino: Departemento

Departemento:
  tabla: depart_radicacion
  primary: Id_Depart_Radicacion
  value: Nombre_Departamento
  condicion: Pais_Radicacion_Id_Pais_Radicacion
  orden: Nombre_Departamento asc
  destino: Municipio

Municipio:
  tabla: municipio_radicacion
  primary: id_Municipio_Radicacion
  value: Nombre_Municipio
  condicion: Depart_Radicacion_Id_Depart_Radicacion
  orden: Nombre_Municipio asc DEUDA TECNICA LEGACY QUE NO SE DEBE MIGRAR Prohibicion absoluta No implementar, referenciar ni reintroducir en codigo moderno ninguno de estos elementos legacy: FindControl
UpdatePanel
Hidden
HiddenField
HtmlInputHidden
DropDownList
drowlist
drowlis Estos terminos solo pueden aparecer en documentacion, analisis legacy o pruebas de deuda tecnica que verifiquen su ausencia en codigo productivo. La migracion debe reemplazarlos por DTOs tipados, services, repositories y contratos REST. No trasladar: FindControl , Page , UpdatePanel , Hidden , botones ocultos ni postbacks. jQuery, data.d , funciones llenardepartamento , llenarciudad o estados globales JS. nombres de clases o funciones con errores: drowlist , Departemento , muicipio , Aleas . SQL concatenado con valores. queries que acepten nombre de tabla/campo desde request. defaults hardcodeados como unica fuente de datos; COLOMBIA puede ser default si existe en catalogo, no el unico pais salvo que la base solo retorne ese registro. acoplamiento entre DTO backend y controles HTML. NORMALIZACION DE NOMBRES Usar nombres modernos en codigo: ITercerosPlantillaUbicacionService
TercerosPlantillaUbicacionService
ITercerosPlantillaUbicacionRepository
TercerosPlantillaUbicacionRepository
TerceroUbicacionMetadataDto
TerceroCampoSeleccionDto
TerceroCampoOpcionDto
TerceroCampoDependenciaDto
ObtenerEstadoUbicacionAsync
ObtenerPaisesAsync
ObtenerDepartamentosPorPaisAsync
ObtenerMunicipiosPorDepartamentoAsync Compatibilidad con datos legacy: El campo fisico/dinamico puede seguir llegando como Pais , Departemento , Municipio . No renombrar columnas dinamicas existentes sin migracion de datos. Exponer nombreCampoLegacy cuando sea necesario. Exponer nombreCanonico normalizado: pais , departamento , municipio . En UI/DTO de ayuda usar etiqueta Departamento , no Departemento . OBJETIVO Extender el backend de terceros/remitentes para que el formulario dinamico informe si la ubicacion esta habilitada y, solo en ese caso, exponga metadata y opciones de seleccion para pais, departamento y municipio. El alcance debe integrarse con: POST /api/PlantillaRadicado/terceros/formulario Y puede agregar endpoints especificos para opciones dependientes si el contrato actual no permite resolver cascadas incrementalmente: GET /api/PlantillaRadicado/terceros/ubicacion/paises?idScript={idScript}
GET /api/PlantillaRadicado/terceros/ubicacion/departamentos?idScript={idScript}&idPais={idPais}
GET /api/PlantillaRadicado/terceros/ubicacion/municipios?idScript={idScript}&idDepartamento={idDepartamento} Si el proyecto prefiere POST , usar request DTOs tipados. No recibir alias, tabla, columna ni SQL desde frontend. CONTRATO DE CONTROLLER Y API Controller fisico canonico obligatorio: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
DocuArchi.Api/Controllers/<Dominio>/<Componente>/ El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<TerceroFormularioResponseDto>> para formulario enriquecido; retornar ActionResult<AppResponses<IReadOnlyList<TerceroCampoOpcionDto>>> para cascadas de pais, departamento y municipio; validar claim defaulalias cuando el acceso a datos lo requiera; validar permisos backend cuando el endpoint modifique o exponga datos protegidos; resolver requestId desde HttpContext.TraceIdentifier ; delegar toda la logica al service/use case; no contener SQL; prohibir acceso directo a repositories; No SQL, no acceso directo a repositories, delegar a service/use case; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK : consulta exitosa, incluso con listas vacias. 400 BadRequest : request invalido. 401 Unauthorized : token ausente o invalido. 403 Forbidden : claim o permiso insuficiente. 500 InternalServerError : error tecnico sanitizado mediante factory de errores. Swagger/OpenAPI debe documentar: endpoint, verbo, query/body y response de POST /api/PlantillaRadicado/terceros/formulario ; endpoints de cascada si se agregan; ejemplos de AppResponses<TerceroFormularioResponseDto> ; ejemplos de AppResponses<IReadOnlyList<TerceroCampoOpcionDto>> ; codigos HTTP y errores funcionales. CONTRATO ESPERADO Extender la respuesta de formulario con metadata opcional. El backend debe devolver AppResponses<TerceroFormularioResponseDto> compatible con ApiResponse<T> del frontend: type TerceroFormularioResponseDto = {
  idScript: number;
  idRegistro?: number | null;
  campos: TerceroCampoFormularioDto[];
  ubicacion?: TerceroUbicacionMetadataDto | null;
};

type TerceroUbicacionMetadataDto = {
  habilitada: boolean;
  camposRequeridos: string[];
  campos: TerceroCampoSeleccionDto[];
};

type TerceroCampoSeleccionDto = {
  nombreCampoLegacy: "Pais" | "Departemento" | "Municipio";
  nombreCanonico: "pais" | "departamento" | "municipio";
  etiqueta: "Pais" | "Departamento" | "Municipio";
  control: "select";
  valorActual?: string | null;
  idValorActual?: number | null;
  opciones?: TerceroCampoOpcionDto[];
  dependencia?: TerceroCampoDependenciaDto | null;
};

type TerceroCampoOpcionDto = {
  id: number;
  valor: string;
  seleccionado: boolean;
};

type TerceroCampoDependenciaDto = {
  campoPadreCanonico: "pais" | "departamento";
  endpointOpciones: string;
  parametroPadre: "idPais" | "idDepartamento";
}; Forma HTTP esperada por frontend: {
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 123,
    "idRegistro": null,
    "campos": [],
    "ubicacion": {
      "habilitada": true,
      "camposRequeridos": ["Pais", "Departemento", "Municipio"],
      "campos": []
    }
  },
  "errors": []
} Reglas: Si Habilita_Ubicacion != 1 , ubicacion.habilitada = false o ubicacion = null , y no devolver opciones de ubicacion. Si Habilita_Ubicacion = 1 , devolver opciones iniciales de pais. Departamentos se cargan filtrando por pais. Municipios se cargan filtrando por departamento. En modo editar, reconstruir idValorActual buscando por texto guardado cuando la tabla dinamica guarda Nombre_* . Persistir de forma compatible con el contrato CRUD existente. Si hoy se guardan textos visibles, mantener texto visible y documentarlo; no cambiar a ID sin migracion de datos. Las opciones deben usar nombres modernos id , valor , seleccionado . No usar id_value , value_campo , ilist_row_drowlist ni drowlist en el contrato publico nuevo. El frontend debe poder renderizar Select de Ant Design con value = String(id) y label = valor , pero el payload de guardar debe preservar el valor contractual definido por backend. ACOPLE FRONTEND OBLIGATORIO El contrato debe permitir que el frontend implemente: src/modules/radicacion/types/radicacionTerceros.types.ts
src/modules/radicacion/services/radicacionTerceros.service.ts
src/modules/radicacion/hooks/useRadicacionTerceros.ts
src/modules/radicacion/components/TerceroValidacionModal.tsx Reglas de acople: Backend decide si ubicacion existe; frontend no hardcodea Pais , Departemento , Municipio . Backend entrega nombreCampoLegacy para persistencia y compatibilidad. Backend entrega nombreCanonico para estado UI: pais , departamento , municipio . Backend entrega etiqueta = Departamento aunque el campo legacy sea Departemento . Backend entrega endpoints o claves de dependencia para cargar cascadas. Backend no requiere que frontend envie alias, tabla, columna, estado de UI, Hidden ni datos de controles legacy. Backend debe documentar si al guardar se espera texto visible o ID para cada campo. La recomendacion compatible con legacy es guardar texto visible en los campos dinamicos y usar ID solo para cargar cascadas. UBICACION ESPERADA DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaUbicacionRepository.cs
MiApp.Models/Models/Radicacion/PlantillaValidacion/
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs INYECCION DE DEPENDENCIAS La DI debe implementarse con extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Para este modulo: builder.Services.AddTercerosPlantillaValidacion(builder.Configuration) Reglas: registrar controller/service/repository/errores desde el extension method modular; no registrar servicios individuales de este modulo directamente en Program.cs ; cubrir DI con prueba focal que resuelva controller, service, repository y factories de error. REGLAS DE ACCESO A DATOS El repository debe: usar IDapperCrudEngine y QueryOptions ; usar DefaultAlias = defaulalias resuelto desde claims cuando aplique; parametrizar idScript , idPais , idDepartamento ; no concatenar valores de usuario; no aceptar nombres de tabla/campo desde request; proyectar columnas explicitas; aplicar filtros de estado cuando existan en el modelo legacy verificado. Consultas objetivo normalizadas: Estado ubicacion:
  relacion_script_plantilla + plantilla_validacion
  filtro script_actividades_id_script = @idScript
  select Habilita_Ubicacion

Paises:
  pais_radicacion
  select Id_Pais_Radicacion, Nombre_Pais
  where Estado_Pais = 1
  order by Nombre_Pais asc

Departamentos:
  depart_radicacion
  select Id_Depart_Radicacion, Nombre_Departamento
  where Pais_Radicacion_Id_Pais_Radicacion = @idPais
  order by Nombre_Departamento asc

Municipios:
  municipio_radicacion
  select id_Municipio_Radicacion, Nombre_Municipio
  where Depart_Radicacion_Id_Depart_Radicacion = @idDepartamento
  order by Nombre_Municipio asc Decision de implementacion: no se filtro `Estado_Departamento` porque no fue columna legacy confirmada en el analisis; no se inventan columnas de estado fuera de `pais_radicacion.Estado_Pais`. Si una columna de estado existe en un entorno especifico, debe agregarse con evidencia de schema. VALIDACIONES El service debe validar: idScript > 0 ; idPais > 0 para departamentos; idDepartamento > 0 para municipios; ubicacion habilitada antes de devolver cascadas; existencia del campo legacy en la metadata de plantilla cuando se vayan a enriquecer opciones; sin resultados: retornar success=true con lista vacia y mensaje funcional, no excepcion. Errores sugeridos: TERCEROS_UBICACION_ID_SCRIPT_INVALIDO
TERCEROS_UBICACION_NO_HABILITADA
TERCEROS_UBICACION_CAMPO_NO_CONFIGURADO
TERCEROS_UBICACION_PAIS_INVALIDO
TERCEROS_UBICACION_DEPARTAMENTO_INVALIDO
TERCEROS_UBICACION_REPOSITORY_ERROR PATRON DE ERRORES Y OBSERVABILIDAD La API critica debe implementar y probar: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; Sanitizacion de errores tecnicos; Tests del catalogo y factory. Los errores deben incluir requestId , Code , UserMessage y metadata con metaStatus . La metadata/logs deben permitir trazabilidad con: requestId ; usuarioId ; fase/stage; durationMs ; errorCode ; metaStatus . No registrar en logs: tokens; passwords; connection strings; contenido documental; SQL sensible con parametros de usuario. Las excepciones tecnicas no deben exponerse al frontend. Convertirlas con ErrorResponseFactory a mensajes funcionales sanitizados. DOCUMENTACION TECNICA Crear documentacion tecnica obligatoria en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-ubicacion-condicional-tercero/ Si es una actualizacion o FIX, ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra. Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Debe incluir: arquitectura; implementacion detallada; integracion frontend; pruebas; riesgos y compatibilidad; evidencia legacy con rutas exactas; contrato request/response de cada endpoint; codigos HTTP; ejemplos AppResponses<T> ; documentacion de funciones, parametros, retorno y errores; observabilidad. Los diagramas deben ser Mermaid o representacion renderizable. PRUEBAS OBLIGATORIAS Cubrir: build de la solucion/proyecto impactado; pruebas unitarias del service; pruebas focales del controller; pruebas del repository con QueryOptions ; pruebas de contrato AppResponses<TerceroFormularioResponseDto> ; pruebas de contrato AppResponses<IReadOnlyList<TerceroCampoOpcionDto>> ; pruebas de DI para controller/service/repository; Swagger/OpenAPI expone request/response; pruebas E2E reales en Tools/e2e-agent para la API completa si el entorno lo permite; ubicacion deshabilitada no devuelve opciones; ubicacion habilitada devuelve metadata y paises; departamentos filtrados por pais; municipios filtrados por departamento; request invalido retorna error funcional con requestId , Code , UserMessage y metaStatus ; pruebas de ausencia de deuda tecnica en codigo productivo: FindControl , Hidden , UpdatePanel , DropDownList , drowlist , drowlis . Si alguna prueba no aplica por limitacion del entorno, dejar justificacion formal y evidencia. CRITERIOS DE ACEPTACION Controller ubicado en ruta fisica canonica. Controller usa [ApiController] , [Authorize] y AppResponses<T> . Controller no contiene SQL ni repositories directos. Swagger/OpenAPI documenta request, response y codigos HTTP. Backend no devuelve ubicacion cuando Habilita_Ubicacion != 1 . Backend devuelve metadata y paises cuando Habilita_Ubicacion = 1 . Departamentos dependen de pais. Municipios dependen de departamento. No hay referencias a FindControl , Hidden , UpdatePanel , DropDownList , drowlist ni nombres de funciones legacy en codigo moderno. No hay SQL concatenado con valores. Los nombres publicos nuevos estan normalizados. La compatibilidad con columnas legacy Pais , Departemento , Municipio queda documentada. Errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. Errores incluyen requestId , Code , UserMessage y metadata con metaStatus . Observabilidad incluye requestId , usuarioId , fase/stage, durationMs , errorCode y metaStatus . Documentacion tecnica y diagramas quedan completos. Pruebas obligatorias pasan o quedan justificadas si alguna no aplica. RESTRICCIONES CRITICAS No migrar jQuery, data.d , WebForms, ASMX, ids HTML ni estados globales. No construir HTML en backend. No introducir FindControl , UpdatePanel , Hidden , HiddenField , HtmlInputHidden , DropDownList , drowlist ni drowlis en codigo productivo. No aceptar alias, tabla, columna ni SQL desde frontend. No concatenar SQL con valores de request. No exponer excepciones tecnicas crudas. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. No relajar autorizacion: la seguridad real debe estar en backend. No cambiar nombres de tablas ni estructura fisica de base de datos sin migracion explicita. No omitir AppResponses<T> . No omitir requestId , Code , UserMessage ni metadata de error. No usar CampoPlantillaDTO , ConfigServiceDrowlisDTO ni contratos drowlist como modelo backend moderno de ubicacion. ENTREGABLE FINAL Entregar: codigo implementado en Controller, Service, Repository, DTOs y errores; DI actualizado; Swagger/OpenAPI actualizado; pruebas unitarias, focales, contrato, repository y DI; documentacion tecnica en la ruta obligatoria; diagramas renderizables; evidencia de build/test ejecutado; evidencia de pruebas E2E reales ejecutadas en Tools/e2e-agent o justificacion formal si no aplica; reporte de deuda legacy evitada; rutas legacy consultadas y decision tecnica sobre cada query migrada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-347-implementacion-tercero-ubicacion.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Final integration PR: DocuArchiCore #455

Full reconstruct policy: required before publish/archive

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation_required | repo_build | none | DTO contract compiles |
| 2 | MiApp.Repository | implementation_required | repo_build + repository tests | MiApp.DTOs | QueryOptions tests pass |
| 3 | MiApp.Services | implementation_required | repo_build + service tests | MiApp.DTOs, MiApp.Repository | service tests pass |
| 4 | DocuArchi.Api | implementation_required | repo_build + controller/DI tests | MiApp.DTOs, MiApp.Services, MiApp.Repository | controller/DI tests pass |
| 5 | DocuArchiCore | final_integration | full_reconstruct + openspec validate | all above | orchestrate publish/archive |
