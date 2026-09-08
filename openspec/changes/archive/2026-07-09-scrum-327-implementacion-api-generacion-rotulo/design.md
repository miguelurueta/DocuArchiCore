## Context

- Jira issue key: SCRUM-327
- Jira summary: IMPLEMENTACION-API-GENERACION-ROTULO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-327

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core API 06 - Generacion de rotulo de radicacion en PDF ROL ESPERADO Actua como Arquitecto Backend .NET senior especializado en: migracion legacy VB/WebForms hacia API .NET moderna; radicacion documental; arquitectura Controller -> Service -> Repository; DapperCrudEngine, QueryOptions, Dapper y consultas parametrizadas; validacion estricta de tablas dinamicas; contratos de archivo binario desde API REST; generacion PDF en memoria; claims de usuario ( defaulalias , defaulaliaswf , usuarioid ); observabilidad y errores funcionales; paridad funcional legacy sin copiar implementacion insegura. OBJETIVO Crear la API moderna: GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf Debe generar y retornar el PDF del rotulo de radicacion usando datos reales del radicado. La respuesta exitosa debe ser un archivo PDF listo para descargar o imprimir desde frontend con Print.js: Content-Type: application/pdf
Content-Disposition: inline; filename="rotulo-{consecutivoRadicado}.pdf"
Cache-Control: no-store Esta API reemplaza la generacion legacy acoplada a WebForms, Session, handlers .ashx , WebClientPrint e impresion directa desde backend. CONTEXTO LEGACY Archivo de entrada revisado: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormRadicacion.aspx Ese archivo no genera el rotulo directamente. Solo abre paneles legacy con iframes hacia: ../radicador/WebFormImprimir.aspx
../radicador/WebFormImprimirfiles.aspx La generacion real del rotulo esta en: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb Funcion legacy fuente: Genera_Rotulo_Impresion(
  Datos_Rotulo,
  archivo,
  ByRef _Plantilla_Impresion(),
  tipo_impresion,
  Optional ByRef datos_post = ""
) Estructura legacy de Datos_Rotulo : 0 = codigo destinatario
1 = codigo remitente
2 = id usuario
3 = codigo plantilla
4 = consecutivo radicado
5 = codigo barra Comportamiento legacy relevante: consulta plantilla_impresion_radicacion ; consulta system_plantilla_radicado para resolver la tabla dinamica de la plantilla; consulta la tabla dinamica por consecutivo radicado; para tipo_impresion = "2" genera PDF con iTextSharp; pagina legacy aproximada de 283 x 283 puntos; imprime pares Campo_Plantilla: VALOR ; para tipo_impresion = "1" genera texto plano, flujo que no aplica a Print.js. DECISION ARQUITECTONICA No migrar: .aspx ; .ashx ; Session ; WebClientPrint; dependencia directa de impresora en backend; generacion TXT para impresora matricial en esta fase; reconstruccion manual de consecutivos si ya existen persistidos. Si implementar: endpoint REST autenticado; controller delgado; servicio de aplicacion; repositorio Dapper; generador PDF aislado; lectura consistente de datos reales; PDF generado en memoria; respuesta File(bytes, "application/pdf", fileName) ; contrato estable para que frontend imprima el blob con Print.js. Decision PDF: usar iText inicialmente para paridad con legacy; no introducir otro motor para este caso si iText ya esta instalado; encapsular iText detras de IRotuloRadicacionPdfGenerator para evitar acoplar el servicio a detalles de render. RESTRICCIONES CRITICAS Estas restricciones son obligatorias y bloqueantes: SQL concatenado con valores dinamicos: prohibido; valores dinamicos: siempre parametrizados con Dapper; no aceptar nombres de tabla desde cliente; no interpolar idEstadoRadicado , claims, usuario, alias, consecutivo ni filtros dentro de SQL; tabla dinamica solo puede resolverse desde system_plantilla_radicado ; tabla dinamica solo puede usarse despues de validacion estricta por helper compartido; no duplicar validadores privados existentes para nombres de tabla; no usar Session legacy; no consumir .asmx ; no consumir .ashx ; no escribir archivos temporales salvo exigencia tecnica justificada y con limpieza garantizada; no devolver SQL ni excepciones crudas al frontend; no registrar JWT, Authorization , passwords, connection strings, contenido documental ni SQL sensible; no registrar tokens, JWT, Authorization , passwords, connection strings, contenido documental ni SQL sensible; no envolver la respuesta exitosa en AppResponses<T> porque es archivo binario. Controller boundary: No SQL, no repository directo, delegar a service/use case. el controller no debe ejecutar SQL; el controller no debe acceder directo a tablas ni repositories; el controller no debe acceder directo a repositories; el controller debe validar claims obligatorios y delegar al service/use case; el controller debe delegar toda operacion de negocio en service/use case; el endpoint debe declarar [ApiController] ; el endpoint debe declarar [Authorize] ; documentar Swagger/OpenAPI y XML comments si el modulo lo exige. Errores: para respuesta exitosa usar File(...) ; para errores funcionales retornar JSON con el patron existente del API; si el modulo ya usa AppResponses<T> , ErrorCatalog , ErrorDescriptor o ErrorResponseFactory , reutilizarlos; no crear un DTO de error aislado si rompe el contrato canonico del repo; exigir Sanitizacion de errores antes de retornar respuesta publica; errores y metadata deben incluir requestId cuando el patron del modulo lo soporte; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; errores tecnicos internos deben quedar en logs sanitizados. Observabilidad minima: registrar requestId ; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar operacion Radicacion.RotuloPdf.Generar ; registrar idEstadoRadicado ; registrar consecutivo radicado cuando se resuelva; registrar idPlantilla cuando se resuelva; registrar resultado funcional; no registrar tokens, JWT, Authorization , passwords, connection strings, contenido completo de campos dinamicos ni PDF. RUTAS CANONICAS Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\Radicacion\Tramite\RotuloRadicacionController.cs
MiApp.Services\Service\Radicacion\Tramite\RotuloRadicacionService.cs
MiApp.Services\Service\Radicacion\Tramite\RotuloRadicacionPdfGenerator.cs
MiApp.Repository\Repositorio\Radicador\Tramite\RotuloRadicacionRepository.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\RotuloRadicacionDtos.cs
MiApp.Models\Models\Radicacion\Tramite\PlantillaImpresionRadicacion.cs Si existe una convencion mas especifica para Radicacion\\Tramite , respetarla antes de crear una nueva. Ruta API canonica: GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf Controller sugerido: [ApiController]
[Authorize]
[Route("api/radicacion/rotulos")]
public sealed class RotuloRadicacionController : ControllerBase
{
    [HttpGet("{idEstadoRadicado:int}/pdf")]
    public async Task<IActionResult> ObtenerPdf(int idEstadoRadicado, CancellationToken cancellationToken)
} DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Regla DI: preferir extension method modular de Radicacion si existe; exigir extension method modular para registrar controller dependencies/services/repositories; crear o actualizar DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs ; Program.cs debe quedar limitado a una llamada de alto nivel del tipo builder.Services.AddRadicacion...(builder.Configuration) ; Program.cs debe quedar limitado a llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) ; evitar seguir creciendo Program.cs con registros individuales salvo que sea la convencion actual y quede documentado. CONTEXTO BACKEND ACTUAL REUTILIZABLE Controllers y patrones revisados: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\TramiteController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\WorkflowInboxController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\Documentos\VisualizacionDocumentoController.cs Patrones utiles: VisualizacionDocumentoController para respuesta File(bytes, contentType, fileName) ; controllers de Radicacion para [Authorize] , claims y respuestas funcionales; RadicacionPendienteEstadoActivoRepository y TomarRadicadoPendienteRepository para resolver contexto por id_estado_radicado ; SystemPlantillaRadicado y repositorios de plantilla para resolver Nombre_Plantilla_Radicado ; servicios existentes de PDF/iText para referencia de dependencias y uso seguro. Piezas existentes utiles: RegistrarRadicacionEntranteRepository
ResolvePlantillaTableName(...)
SolicitaCuerpoRadicado(...)
SolicitaCuerpoRadicadoService
MiApp.Models\Models\Radicacion\PlantillaRadicado\SystemPlantillaRadicado.cs Regla de reutilizacion: ResolvePlantillaTableName(...) no debe copiarse si esta privado; debe extraerse a helper compartido; SolicitaCuerpoRadicado(...) no debe usarse para regenerar consecutivos ya persistidos; si se requiere logica de cuerpo/consecutivo, preferir SolicitaCuerpoRadicadoService o el dato real persistido. Dependencias PDF disponibles: MiApp.Services.csproj
  itext 9.6.0
  itext.bouncy-castle-adapter 9.6.0
  QuestPDF 2024.12.1 Decision recomendada: Usar iText inicialmente para paridad con legacy.
No introducir un motor nuevo si iText ya esta instalado y el rotulo legacy usaba iTextSharp. CONTRATO Request: GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf
Authorization: Bearer <token> Parametros: type ObtenerRotuloRadicacionPdfParams = {
  idEstadoRadicado: number;
}; Response exitosa: HTTP 200
Content-Type: application/pdf
Content-Disposition: inline; filename="rotulo-{consecutivoRadicado}.pdf"
Cache-Control: no-store Response funcional de error: HTTP 400 | 404 | 409 | 500
Content-Type: application/json El cuerpo de error debe seguir el patron existente del API. Si el modulo usa AppResponses<T> , mantener ese contrato para errores. No envolver la respuesta exitosa en AppResponses<T> . MODELO DE DATOS A RESOLVER Desde idEstadoRadicado , el backend debe resolver: consecutivo del radicado; id del radicado; codigo/id de plantilla del radicado; usuario autenticado desde claim usuarioid ; empresa/alias desde claim defaulalias ; tabla dinamica asociada a system_plantilla_radicado ; campos y valores guardados del radicado; filas de plantilla_impresion_radicacion . Fuentes esperadas: ra_rad_estados_modulo_radicacion
ra_registro_general_radicacion
system_plantilla_radicado
plantilla_impresion_radicacion
tabla dinamica indicada por Nombre_Plantilla_Radicado Flujo recomendado: idEstadoRadicado
 -> ra_rad_estados_modulo_radicacion
 -> ra_registro_general_radicacion
 -> system_plantilla_radicado
 -> validar Nombre_Plantilla_Radicado
 -> tabla dinamica del radicado
 -> plantilla_impresion_radicacion
 -> PDF iText en memoria Pendiente obligatorio antes de implementar: confirmar esquema real de plantilla_impresion_radicacion ; confirmar columnas de orden, etiqueta/campo, coordenadas, estado/activo e id de plantilla; confirmar regla exacta de pertenencia del radicado al usuario/empresa. ARQUITECTURA DE IMPLEMENTACION Separacion obligatoria: RotuloRadicacionController
  -> IRotuloRadicacionService
     -> IRotuloRadicacionRepository
     -> IRotuloRadicacionPdfGenerator Responsabilidades: controller: claims, validacion superficial, response HTTP; service: orquestacion, validaciones funcionales, decision de errores; repository: lectura de datos y mapeo a read models; pdf generator: render PDF en memoria, sin SQL ni claims; DTOs: contratos publicos y modelos internos de resultado, sin mezclar archivo exitoso con JSON. Resultado interno sugerido: public sealed record RotuloRadicacionPdfResult(
    byte[] PdfBytes,
    string ContentType,
    string FileName,
    string ConsecutivoRadicado); Read model sugerido: public sealed record RotuloRadicacionData(
    int IdEstadoRadicado,
    int IdRadicado,
    int IdPlantilla,
    string ConsecutivoRadicado,
    string? CodigoBarras,
    IReadOnlyList<RotuloRadicacionCampo> Campos); El repository no debe generar PDF. El pdf generator no debe consultar base de datos. Repository boundary: repository debe usar DapperCrudEngine cuando aplique a tablas con estructura estable; repository debe usar QueryOptions cuando aplique a filtros, ordenamientos o consultas compatibles con el patron del repo; si una consulta requiere tabla dinamica, documentar por que no puede expresarse completamente con QueryOptions; aun con tabla dinamica validada, todos los valores deben parametrizarse con Dapper; el unico identificador dinamico permitido es el nombre de tabla resuelto desde system_plantilla_radicado y validado por helper compartido. REGLAS DE SEGURIDAD Rechazar idEstadoRadicado <= 0 . Rechazar claims faltantes o invalidos. Validar que el radicado exista. Validar que el radicado pertenece al contexto del usuario/empresa segun regla real del modulo. No permitir nombres de tabla dinamica provenientes del cliente. Resolver y validar el nombre de tabla desde system_plantilla_radicado . Usar parametros Dapper para todos los valores. Para tabla dinamica, usar helper compartido de resolucion/validacion de nombre. No retornar SQL ni detalles internos en errores funcionales. Regla pendiente de definicion: La pertenencia por usuario debe quedar explicitada antes de implementar:
- usuario radicador;
- usuario gestor activo;
- rol administrativo;
- alias/empresa;
- combinacion de los anteriores. REGLAS DE GENERACION PDF Generar PDF en memoria. No escribir archivos temporales salvo dependencia tecnica justificada. Si se usa temporal, limpiarlo siempre. Mantener formato inicial compatible con legacy: pagina cuadrada aproximada de 283 x 283 puntos; fuente legible; filas Campo_Plantilla: Valor ; incluir consecutivo/codigo de barras como texto si no existe generador de barcode validado. Ordenar campos por configuracion de plantilla_impresion_radicacion . Si existen coordenadas Eje_X / Eje_Y , dejarlas preparadas para fase posterior. No bloquear esta fase por coordenadas si el legacy imprimia secuencialmente. Si un campo configurado no tiene valor, aplicar politica legacy o imprimir etiqueta con valor vacio, documentando la decision. INTEGRACION CON FRONTEND Frontend consumira el PDF como Blob . Contrato esperado: async function obtenerRotuloPdf(idEstadoRadicado: number): Promise<Blob> {
  const response = await api.get(
    `/api/radicacion/rotulos/${idEstadoRadicado}/pdf`,
    { responseType: "blob" }
  );

  return response.data;
} Impresion esperada: printJS({
  printable: URL.createObjectURL(blob),
  type: "pdf"
}); No enviar al frontend: nombre de tabla dinamica; SQL; estructura interna de plantillas; datos de Session legacy. ERRORES FUNCIONALES ESPERADOS Errores minimos: 400: id invalido.
401: usuario no autenticado.
403: usuario sin permiso para el radicado.
404: radicado no encontrado.
404: plantilla de impresion no encontrada.
409: radicado sin datos suficientes para generar rotulo.
500: error tecnico controlado con log interno. Mensajes funcionales sugeridos: No fue posible generar el rotulo porque el radicado no existe.
No existe plantilla de impresion configurada para este tipo de radicado.
No fue posible resolver los datos del rotulo para el radicado seleccionado.
No tiene permisos para generar el rotulo del radicado seleccionado. PRUEBAS OBLIGATORIAS Cubrir como minimo: idEstadoRadicado <= 0 ; claims faltantes; radicado inexistente; usuario sin permiso; plantilla de impresion inexistente; tabla dinamica no resoluble; tabla dinamica rechazada por validador; generacion exitosa retorna application/pdf ; bytes del PDF empiezan con %PDF ; nombre de archivo contiene consecutivo; respuesta exitosa no usa AppResponses<T> ; servicio no usa Session; repositorio parametriza valores; repositorio no acepta tabla dinamica desde cliente; generator no accede a base de datos. E2E real: crear o actualizar prueba E2E en Tools/e2e-agent ; usar un idEstadoRadicado existente en la base de pruebas o crear semilla real documentada; generar PDF real contra datos reales; validar HTTP 200; validar Content-Type = application/pdf ; validar que el blob inicia con %PDF ; validar nombre de archivo; no requiere cleanup porque es lectura, salvo que el caso E2E cree radicado semilla; si no se puede ejecutar E2E real, dejar justificacion formal en 05-Pruebas.md y bloquear cierre hasta contar con datos/conexion. Validaciones de build y pruebas: ejecutar dotnet build DocuArchiCore.sln ; ejecutar pruebas focales de controller/service/repository/generator impactados; ejecutar pruebas E2E reales desde Tools/e2e-agent o documentar bloqueo formal; registrar comandos, resultado, fecha, ambiente y evidencia en 05-Pruebas.md ; no marcar implementacion como completa sin build y pruebas focales exitosas. DOCUMENTACION TECNICA OBLIGATORIA Crear documentacion tecnica de implementacion en carpeta propia: Docs/<Dominio>/<Componente>/Core/SCRUM-000-generacion-rotulo-radicacion-pdf/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Tramite/Core/SCRUM-000-generacion-rotulo-radicacion-pdf/ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
07-Documento-Tecnico-Frontend.md
08-Riesgos-Y-Compatibilidad.md
09-Modelo-De-Requerimientos.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar y actualizar documentacion existente relacionada si ya existe; si no se encuentra documentacion existente, dejarlo indicado en 01-Resumen.md ; si la tarea es FIX/actualizacion y no se puede ubicar documentacion previa, solicitar ruta antes de cerrar; indicar contexto legacy revisado; indicar que no se migran WebForms, Session ni .ashx ; documentar contrato API completo; documentar claims requeridos; documentar regla de autorizacion aplicada; documentar helper usado para validar tabla dinamica; documentar esquema real de plantilla_impresion_radicacion ; documentar funciones, parametros, retorno y errores; documentar pruebas unitarias, integracion y E2E reales; incluir evidencia del PDF real generado; incluir riesgos y deuda tecnica remanente; cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ENTREGABLE FINAL El cierre debe entregar: resumen de archivos creados/modificados; endpoint final y contrato de respuesta; helper usado para validar tabla dinamica; regla de autorizacion aplicada; evidencia de build; evidencia de pruebas focales; evidencia de E2E real en Tools/e2e-agent o bloqueo formal; ruta de documentacion tecnica creada; riesgos o deuda tecnica remanente; estado de git y rama usada. DEUDA TECNICA A EVITAR No introducir: duplicacion de ResolvePlantillaTableName(...) ; SQL dinamico sin validador centralizado; PDF generado dentro del controller; repositorio que genere archivos; servicio que consulte tablas directamente; DTO de error aislado que rompa patron del API; respuesta exitosa PDF envuelta en JSON; dependencia nueva de impresora/backend; rutas PascalCase nuevas; crecimiento innecesario de Program.cs ; logs con contenido documental sensible. Deuda existente a reconocer: tablas dinamicas por plantilla; helpers privados reutilizables en repositories; coexistencia de iText y QuestPDF; rutas y convenciones historicas mixtas; posible duplicidad de modelos para tablas legacy de radicacion. La implementacion debe reducir deuda extrayendo validadores compartidos y aislando la generacion PDF. CRITERIOS DE ACEPTACION Existe GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf . El endpoint esta protegido con [Authorize] . El controller es delgado y delega en servicio. Claims defaulalias y usuarioid se validan. El backend genera PDF desde datos reales del radicado. El PDF se genera en memoria. La respuesta exitosa es application/pdf . El nombre de archivo contiene el consecutivo del radicado. No se migran WebForms ni handlers .ashx . No se usa Session. No se usa WebClientPrint en backend. No se acepta nombre de tabla dinamica desde cliente. La tabla dinamica se resuelve desde system_plantilla_radicado y se valida con helper compartido. Tests backend cubren exito y errores funcionales principales. E2E real valida PDF contra base de pruebas. La respuesta puede imprimirse desde frontend con Print.js.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-327-implementacion-api-generacion-rotulo.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | models compile and expose rotulo read models |
| 2 | MiApp.DTOs | implementation | repo_build | none | DTO contract compiles |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | repository uses DapperCrudEngine/QueryOptions and tests pass |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | service/generator tests pass |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | controller/DI tests pass |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all implementation repos | OpenSpec, docs, E2E evidence and solution build pass |

