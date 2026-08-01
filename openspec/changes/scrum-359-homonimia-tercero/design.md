## Context

- Jira issue key: SCRUM-359
- Jira summary: HOMONIMIA-TERCERO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-359

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Terceros/Remitentes BE-14 - Homonimia empresarial revisable para terceros/remitentes ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa soporte de homonimia empresarial revisable para terceros/remitentes dinamicos respetando Controller -> Service -> Repository, AppResponses<T> , seguridad por claims/permisos, DapperCrudEngine , QueryOptions , ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion de errores, Swagger/OpenAPI, extension method modular de DI, pruebas unitarias, E2E real y documentacion enterprise. OBJETIVO Permitir configurar una regla generica de homonimia empresarial por nombre normalizado para cualquier tercero/remitente, sin hardcodear valores como EMSA . El flujo debe detectar casos como: EMSA
EMSA S.A.
E.M.S.A.
EMSA SAS y tambien: ACME
ACME S.A.S.
CONSTRUCCIONES DEL NORTE LTDA
Construcciones del Norte La deteccion debe advertir al usuario y exigir revision explicita antes de crear/editar, sin bloquear definitivamente cuando solo coincide el nombre y no coincide una identificacion fuerte. CONTEXTO La implementacion vive en el flujo moderno de terceros/remitentes de Radicacion. Debe reutilizar la capacidad existente de reglas configurables de duplicidad, normalizadores, comparadores, metadata dinamica de campos_plantilla_validacion , AppResponses<T> y seguridad por claims/permisos. Rutas fisicas canonicas obligatorias: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosDuplicidadReglasRepository.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs PROBLEMA FUNCIONAL Actualmente el motor de duplicidad puede bloquear duplicidad fuerte por identificacion y por reglas compuestas, pero un nombre empresarial equivalente puede pasar si: la identificacion enviada es distinta; la regla simple de nombre usa NOMBRE_TERCERO en lugar de NOMBRE_SIN_SUFIJO_JURIDICO ; el frontend/backend no tienen flujo para confirmar homonimia revisada. Evidencia real reproducida: Existe Nombre_Remitente = EMSA . Se intento crear Nombre_Remitente = EMSA S.A. con identificacion distinta. El backend respondio 200 OK y creo temporalmente el tercero. La prueba E2E focal fallo correctamente porque esperaba homonimia. E2E agregado como evidencia: Tools/e2e-agent/test/scrum000EmsaNombreJuridicoDuplicidad.live.e2e.test.js
Tools/e2e-agent/reports/emsa-tercero-duplicidad-live/summary.json POLITICA FUNCIONAL Separar duplicidad fuerte de homonimia empresarial: Caso Resultado Identificacion/NIT equivalente Bloquear siempre Nombre empresarial equivalente + identificacion equivalente Bloquear siempre Nombre empresarial equivalente + identificacion distinta Requiere revision Nombre empresarial equivalente + identificacion ausente Requiere revision Nombre generico/debil sin otra senal Requiere revision o no aplica segun configuracion El usuario final puede crear el tercero despues de revisar candidatos, pero solo mediante confirmacion explicita. REGLA CONFIGURABLE ESPERADA La regla debe ser generica por campo, no por valor fijo: codigo_regla: HOMONIMIA_NOMBRE_EMPRESARIAL
tipo_regla: HOMONIMIA
accion: PERMITIR_CON_CONFIRMACION
normalizador: NOMBRE_SIN_SUFIJO_JURIDICO
comparador: EXACTO_NORMALIZADO
campo: campo marcado con Campo_nombre_pqr = 1 y Unico_campo = 1
evaluar_creacion: 1
evaluar_edicion: 1
activo: 1 No debe guardar EMSA , ACME ni ningun nombre empresarial concreto en la regla. La regla compara dinamicamente el valor del request contra candidatos existentes. RESTRICCIONES CRITICAS No hardcodear EMSA . No hardcodear Nombre_Remitente , IDENTIFICACION , id_Dest_Ext ni tabla destinatario_externo en logica de negocio. No mover logica de homonimia al controller. No ejecutar SQL ni acceder a repositories desde controller. No aceptar tabla, columna, alias ni SQL desde frontend. No relajar permisos de crear/editar tercero. No permitir saltar duplicidad fuerte con una confirmacion de homonimia. No exponer SQL, connection strings, tokens, rutas fisicas ni stack traces. No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage. No registrar contenido documental. No registrar SQL sensible. No romper reglas existentes de duplicidad configurables. No contaminar DapperCrudEngine con reglas especificas de terceros. CONTRATO CONTROLLER OBLIGATORIO El controller impactado debe conservar: [ApiController] . [Authorize] . claim defaulalias . permisos reales mediante ITercerosPlantillaValidacionPermissionService . requestId desde HttpContext.TraceIdentifier . retorno ActionResult<AppResponses<TerceroOperacionResponseDto>> . delegacion exclusiva a ITercerosPlantillaValidacionService . Controller prohibido: SQL. repositories directos. normalizadores. comparadores. evaluacion de reglas. decisiones de homonimia. Regla canonica obligatoria: No SQL, no repository directo, delegar a service/use case. INYECCION DE DEPENDENCIAS Todo registro nuevo de DI debe hacerse mediante extension method modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs Program.cs debe limitarse a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration);
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration); Prohibido agregar AddScoped , AddTransient , AddSingleton o AddHostedService directos en Program.cs para este modulo. CAMBIOS BACKEND ESPERADOS DTOs Extender requests de crear/editar con confirmacion explicita: public bool ConfirmarHomonimia { get; set; }
public string? CodigoConfirmacionHomonimia { get; set; } Si se prefiere un objeto: public TerceroHomonimiaConfirmacionDto? Homonimia { get; set; }

public sealed class TerceroHomonimiaConfirmacionDto
{
    public bool Confirmada { get; set; }
    public string? CodigoRegla { get; set; }
    public IReadOnlyList<int> CandidatosRevisados { get; set; } = Array.Empty<int>();
} Extender TerceroOperacionResponseDto para incluir detalle de homonimia. Puede reutilizar Duplicidad si el contrato actual ya lo soporta, pero debe diferenciar semantica: Duplicidad fuerte != Homonimia revisable ErrorCatalog Agregar codigos funcionales: TERCEROS_HOMONIMIA_REQUIERE_REVISION
TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA
TERCEROS_HOMONIMIA_CONFIRMADA Mapeo HTTP recomendado: Codigo HTTP Uso TERCEROS_HOMONIMIA_REQUIERE_REVISION 409 Hay candidatos y falta confirmacion TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA 400 Confirmacion incompleta, regla/candidatos no corresponden TERCEROS_HOMONIMIA_CONFIRMADA 200 Operacion exitosa con auditoria de confirmacion Contrato base obligatorio de errores: AppResponses<T> con requestId, Code funcional y UserMessage. Todo error funcional o tecnico sanitizado debe incluir: requestId
Code funcional
UserMessage
meta.Status No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage. El detalle tecnico solo puede quedar en logs sanitizados y nunca en message , errors , meta ni UserMessage . Service Modificar TercerosPlantillaValidacionService.CrearAsync y ActualizarAsync : Validar request, metadata, campos, tipos y obligatorios como hoy. Evaluar duplicidad fuerte. Si hay duplicidad fuerte, bloquear siempre. Evaluar homonimia empresarial. Si hay homonimia y no viene confirmacion valida, retornar TERCEROS_HOMONIMIA_REQUIERE_REVISION con candidatos. Si hay homonimia y viene confirmacion valida, permitir persistencia. Auditar confirmacion con usuario, requestId, regla, candidatos y valores normalizados no sensibles. La confirmacion solo aplica a reglas tipo_regla = HOMONIMIA o accion PERMITIR_CON_CONFIRMACION . No puede desactivar reglas BLOQUEAR . Repository Reutilizar ITercerosDuplicidadReglasRepository si alcanza. Si se crea una interfaz separada, debe seguir el patron: ITercerosHomonimiaRepository
TercerosHomonimiaRepository Debe: usar QueryOptions ; validar identificadores; parametrizar filtros; usar DefaultAlias = defaulalias ; no concatenar valores de usuario; no aceptar nombres de tabla/campo desde request. Auditoria Registrar confirmaciones de homonimia en tabla dedicada o mecanismo existente. Si se agrega tabla, usar SQL compatible MySQL 5.1. Campos minimos: id_auditoria
plantilla_validacion_id_plantilla_validacion
id_script
id_registro_creado_o_editado
codigo_regla
accion_usuario
candidatos_revisados
usuario_id
request_id
fecha_creacion No almacenar tokens, passwords, connection strings ni SQL. CONFIGURACION SQL ESPERADA Crear seed idempotente para la regla generica sobre el campo nombre de cada plantilla que tenga campo de nombre unico: INSERT INTO ra_tercero_regla_duplicidad (
  plantilla_validacion_id_plantilla_validacion,
  codigo_regla,
  nombre_regla,
  tipo_regla,
  accion,
  prioridad,
  umbral_score,
  evaluar_creacion,
  evaluar_edicion,
  activo,
  mensaje_usuario,
  usuario_creacion,
  fecha_creacion
)
SELECT
  cpv.Plantilla_Validacion_Id_Plantilla_Validacion,
  'HOMONIMIA_NOMBRE_EMPRESARIAL',
  'Homonimia empresarial por nombre sin sufijo juridico',
  'HOMONIMIA',
  'PERMITIR_CON_CONFIRMACION',
  25,
  100.00,
  1,
  1,
  1,
  'Existe un tercero con nombre empresarial equivalente. Revise los candidatos antes de continuar.',
  'SQL_BASE',
  NOW()
FROM campos_plantilla_validacion cpv
WHERE cpv.Unico_campo = 1
  AND cpv.Campo_nombre_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad r
    WHERE r.plantilla_validacion_id_plantilla_validacion = cpv.Plantilla_Validacion_Id_Plantilla_Validacion
      AND r.codigo_regla = 'HOMONIMIA_NOMBRE_EMPRESARIAL'
  ); Campo de la regla: INSERT INTO ra_tercero_regla_duplicidad_campo (
  id_regla_duplicidad,
  id_campo_plantilla,
  rol_campo,
  codigo_normalizador,
  codigo_comparador,
  peso,
  orden_llave,
  obligatorio_para_regla,
  requiere_unico_campo,
  activo,
  fecha_creacion
)
SELECT
  r.id_regla_duplicidad,
  cpv.Id_campo_Plantilla,
  'NOMBRE',
  'NOMBRE_SIN_SUFIJO_JURIDICO',
  'EXACTO_NORMALIZADO',
  100.00,
  1,
  1,
  1,
  1,
  NOW()
FROM ra_tercero_regla_duplicidad r
INNER JOIN campos_plantilla_validacion cpv
  ON cpv.Plantilla_Validacion_Id_Plantilla_Validacion = r.plantilla_validacion_id_plantilla_validacion
WHERE r.codigo_regla = 'HOMONIMIA_NOMBRE_EMPRESARIAL'
  AND cpv.Unico_campo = 1
  AND cpv.Campo_nombre_pqr = 1
  AND NOT EXISTS (
    SELECT 1
    FROM ra_tercero_regla_duplicidad_campo rc
    WHERE rc.id_regla_duplicidad = r.id_regla_duplicidad
      AND rc.orden_llave = 1
  ); CONTRATO API ESPERADO Request sin confirmacion {
  "idScript": 794,
  "campos": {
    "Nombre_Remitente": "EMSA S.A.",
    "IDENTIFICACION": "999123456"
  }
} Response requiere revision {
  "success": false,
  "message": "Existe un tercero con nombre empresarial equivalente. Revise los candidatos antes de continuar.",
  "data": {
    "idScript": 794,
    "idRegistro": 0,
    "duplicidad": {
      "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
      "accion": "PERMITIR_CON_CONFIRMACION",
      "comparador": "EXACTO_NORMALIZADO",
      "campos": [
        {
          "nombreCampo": "Nombre_Remitente",
          "normalizador": "NOMBRE_SIN_SUFIJO_JURIDICO",
          "valorNormalizado": "EMSA",
          "requiereUnicoCampo": true
        }
      ],
      "candidatos": [
        {
          "idRegistro": 7,
          "texto": "EMSA",
          "valores": {
            "Nombre_Remitente": "EMSA"
          }
        }
      ]
    }
  },
  "meta": {
    "status": "TERCEROS_HOMONIMIA_REQUIERE_REVISION"
  },
  "errors": []
} Request con confirmacion {
  "idScript": 794,
  "confirmarHomonimia": true,
  "codigoConfirmacionHomonimia": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "campos": {
    "Nombre_Remitente": "EMSA S.A.",
    "IDENTIFICACION": "999123456"
  }
} PRUEBAS OBLIGATORIAS Agregar o actualizar pruebas focales: crear con NIT duplicado bloquea aunque confirmarHomonimia = true ; crear con nombre equivalente y NIT distinto retorna TERCEROS_HOMONIMIA_REQUIERE_REVISION ; crear con nombre equivalente y confirmacion valida permite persistir; editar con nombre equivalente y confirmacion faltante requiere revision; editar excluye el mismo registro como candidato; confirmacion invalida no permite persistir; reglas BLOQUEAR no se pueden saltar; no se hardcodean nombres fisicos en service; ErrorCatalog expone codigos nuevos; Swagger/OpenAPI muestra campos de confirmacion. Pruebas existentes a considerar: tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs
tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionControllerTests.cs
tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionRepositoryTests.cs
Tools/e2e-agent/test/scrum357TercerosDuplicidadReglas.live.e2e.test.js
Tools/e2e-agent/test/scrum000EmsaNombreJuridicoDuplicidad.live.e2e.test.js E2E REAL OBLIGATORIO Crear E2E live generico: Tools/e2e-agent/test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js Casos: Descubrir plantilla y campo nombre por metadata. Crear tercero base descartable E2E HOMONIMIA {marker} . Intentar crear E2E HOMONIMIA {marker} S.A. con identificacion distinta. Verificar 409 TERCEROS_HOMONIMIA_REQUIERE_REVISION . Reenviar con confirmacion. Verificar 200 OK . Limpiar registros creados. Dejar evidencia JSON sanitizada. El E2E debe limpiar datos incluso si falla. OBSERVABILIDAD Logs/eventos esperados: terceros_homonimia_detected
terceros_homonimia_confirmation_invalid
terceros_homonimia_confirmed Campos: requestId
usuarioId
idScript
idPlantillaValidacion
codigoRegla
candidatos
fase/stage
durationMs
errorCode
metaStatus No registrar valores sensibles completos, contenido documental, SQL sensible, tokens, passwords, connection strings ni rutas fisicas. DOCUMENTACION OBLIGATORIA Crear documentacion tecnica en: Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-homonimia-empresarial-tercero/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Si este trabajo se implementa como FIX, correccion o actualizacion de una capacidad existente, se debe ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra. Archivos minimos: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Modelo-De-Requerimientos.md
04-Funciones.md
05-Pruebas.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Riesgos-Y-Compatibilidad.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md 04-Funciones.md debe documentar funciones, parametros, retorno y errores. VALIDACIONES OBLIGATORIAS Ejecutar y reportar: dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosDuplicidad|Homonimia"
RUN_EMSA_TERCERO_DUPLICIDAD_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum000EmsaNombreJuridicoDuplicidad.live.e2e.test.js Si un E2E real no aplica por entorno, dejar justificacion formal y evidencia de la limitacion. CRITERIOS DE ACEPTACION Regla generica de homonimia empresarial configurada por metadata, no por nombre fijo. EMSA vs EMSA S.A. retorna revision, no crea silenciosamente. Usuario puede confirmar creacion solo para homonimia revisable. Confirmacion no omite duplicidad fuerte por NIT/documento. Crear y editar soportan el mismo flujo. Controller sigue sin logica de negocio. Errores nuevos pasan por ErrorCatalog y ErrorResponseFactory. Respuesta incluye candidatos suficientes para revision. Confirmacion queda auditada. E2E live demuestra deteccion, confirmacion y cleanup. No se exponen datos sensibles ni excepciones crudas. ENTREGABLE FINAL Entregar: Codigo backend implementado en DTOs, service/use case, errores, repository si aplica y DI modular. SQL de configuracion idempotente para HOMONIMIA_NOMBRE_EMPRESARIAL . Swagger/OpenAPI actualizado con request, response, codigos HTTP y AppResponses<T> . Pruebas unitarias/focales, contract, DI, repository y E2E real. Documentacion tecnica completa en la ruta obligatoria. Evidencia de build, tests y E2E ejecutados. Reporte de riesgos residuales, especialmente concurrencia sin indice fisico normalizado.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-359-homonimia-tercero.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR SCRUM-359 with OpenSpec, tests, E2E and documentation evidence.

Full reconstruct policy: not_required_before_publish; run focused build/tests/E2E evidence for this compatible additive backend change.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | compatible_model | build_and_tests | none | no breaking public API |
| 2 | MiApp.DTOs | compatible_contract | contract_tests | MiApp.Models | backward compatible DTOs |
| 3 | MiApp.Repository | compatible_persistence | build_and_e2e | MiApp.Models | DapperCrudEngine + QueryOptions |
| 4 | MiApp.Services | compatible_business_logic | unit_tests | MiApp.Models, MiApp.DTOs, MiApp.Repository | no strong duplicate bypass |
| 5 | DocuArchi.Api | compatible_api_surface | controller_di_tests | MiApp.DTOs, MiApp.Services | Swagger/AppResponses 409 documented |
| 6 | DocuArchiCore | final_integration | focused_tests_and_live_e2e | all satellite repos | architecture review + OpenSpec valid |
