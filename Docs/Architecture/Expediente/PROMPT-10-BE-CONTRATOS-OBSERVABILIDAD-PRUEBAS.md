# PROMPT-10-BE-CONTRATOS-OBSERVABILIDAD-PRUEBAS

Ruta absoluta de este prompt:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-10-BE-CONTRATOS-OBSERVABILIDAD-PRUEBAS.md
```

## Objetivo

Normalizar contratos, errores, observabilidad, documentacion tecnica y pruebas para todas las APIs backend de Gestion Expediente, Instrumentos Archivisticos y catalogos relacionados.

Este prompt debe aplicarse como estandar transversal a los prompts 01 a 05.

## Rol Esperado

Actua como arquitecto backend senior .NET enterprise del ecosistema DocuArchiCore, responsable de consistencia de contratos, seguridad, observabilidad, pruebas, documentacion tecnica y deuda tecnica cero.

## Alcance

Aplica a:

```http
POST /api/gestion-expedientes/search
GET  /api/gestion-expedientes/{idExpediente}
POST /api/gestion-expedientes/{idExpediente}/validar-seleccion
GET  /api/gestion-expedientes/capabilities
GET  /api/gestion-expedientes/create-model
POST /api/gestion-expedientes
GET  /api/gestion-expedientes/{idExpediente}/edit-model
PUT  /api/gestion-expedientes/{idExpediente}
GET  /api/gestion-expedientes/tipos-expediente
GET  /api/instrumentos-archivisticos
GET  /api/instrumentos-archivisticos/{idInstrumento}
GET  /api/instrumentos-archivisticos/{idInstrumento}/series
GET  /api/instrumentos-archivisticos/{idInstrumento}/ciclos
GET  /api/instrumentos-archivisticos/{idInstrumento}/retencion
GET  /api/archivo/fondos
GET  /api/archivo/ciclos
GET  /api/archivo/unidades-conservacion
GET  /api/archivo/tipos-unidad-documental
GET  /api/estructura-organica/organigramas
GET  /api/estructura-organica/areas
GET  /api/usuarios/responsables/search
```

## Referencia Legacy Obligatoria

Ruta raiz del repo legacy viejo:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Cada implementacion debe documentar que archivos legacy reviso. Minimo para expediente:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaExpediente.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\FormGaAgregarExpediente.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\WebFormGaEditarExpediente.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaGestionInstrumento.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\Class_series_documentales.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
```

## Contrato Obligatorio Del Controller

- Usar `[ApiController]`.
- Usar `[Authorize]` salvo excepcion documentada.
- Retornar `ActionResult<AppResponses<T>>` o patron equivalente existente.
- Validar claims obligatorios con services internos del proyecto.
- Resolver `requestId` desde `HttpContext.TraceIdentifier` o mecanismo estandar.
- No contener SQL.
- No acceder directamente a repositories.
- Delegar reglas a service/use case.
- Documentar request, response y codigos HTTP en Swagger/OpenAPI.

Codigos HTTP esperados:

```text
200 OK para exito funcional
400 BadRequest para request invalido
401 Unauthorized sin autenticacion
403 Forbidden sin permiso
404 NotFound cuando el recurso no existe
409 Conflict para concurrencia o estado incompatible
500 InternalServerError solo para error inesperado sanitizado
```

## Normalizacion De Nombres

Usar nombres publicos normalizados:

```text
IdExpediente
CodigoUnico
NombreExpediente
AliasExpediente
EstadoExpediente
IdTipoExpediente
IdTipoUnidadDocumental
IdInstrumento
NombreInstrumento
IdTipoInstrumento
TipoInstrumento
IdOrganigrama
IdArea
IdSerie
IdSubSerie
IdResponsable
IdUnidadConservacion
FechaExtremaInicial
FechaExtremaFinal
NumeroFolios
ScopeEfectivo
```

No exponer nombres de columnas defectuosas o legacy:

```text
ALEAS_EXPEDIENTE
IDENFICACION_RESPONSABLE_EXPEDIENTE
id_Expediente
Expediente como unico campo textual sin id
```

Compatibilidad permitida:

```text
Radicacion puede seguir recibiendo ExpedienteRelacionadoDto.Expediente + idExpediente mientras se agrega mapper compatible.
```

## Patron De Errores

Usar el patron enterprise existente si ya esta en el proyecto:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
requestId
UserMessage
Code/errorCode
metaStatus
```

Codigos funcionales minimos sugeridos:

```text
EXPEDIENTE_REQUEST_INVALID
EXPEDIENTE_PERMISSION_DENIED
EXPEDIENTE_NOT_FOUND
EXPEDIENTE_ESTADO_INVALIDO
EXPEDIENTE_SCOPE_INVALIDO
EXPEDIENTE_CLASIFICACION_INVALIDA
EXPEDIENTE_CONCURRENCY_CONFLICT
EXPEDIENTE_REPOSITORY_ERROR
EXPEDIENTE_UNEXPECTED
INSTRUMENTO_REQUEST_INVALID
INSTRUMENTO_PERMISSION_DENIED
INSTRUMENTO_NOT_FOUND
INSTRUMENTO_SCOPE_INVALIDO
INSTRUMENTO_REPOSITORY_ERROR
CATALOGO_REQUEST_INVALID
CATALOGO_PERMISSION_DENIED
CATALOGO_REPOSITORY_ERROR
```

No exponer:

```text
ex.Message tecnico al usuario final
stack trace
SQL
parametros sensibles
connection strings
tokens
contenido documental
```

## Observabilidad Y Logs

Agregar observabilidad controlada con:

```text
requestId
usuarioId si esta disponible
idExpediente cuando aplique
idInstrumento cuando aplique
operation
stage
durationMs
errorCode
metaStatus
conteo de resultados
```

Fases sugeridas para logs:

```text
validacion_request
validacion_permiso
resolucion_scope
consulta_repository
validacion_dominio
calculo_retencion
generacion_codigo
inicializacion_xml
transaccion_commit
transaccion_rollback
```

Prohibido registrar:

```text
tokens
passwords
connection strings
SQL sensible
stack traces completos en respuesta
contenido documental
valores completos con datos personales
```

## Repository

Todo acceso a datos debe usar patrones existentes del proyecto:

```text
DapperCrudEngine
QueryOptions
parametros
transacciones cuando haya escritura
whitelist de campos si se construyen filtros dinamicos
```

Prohibiciones:

```text
SQL concatenado con entrada de usuario
SQL interpolado con columnas dinamicas sin whitelist
repositories llamados desde controller
Session legacy
ASMX legacy
```

## Documentacion Tecnica Obligatoria

Crear documentacion por capacidad implementada en:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestionDocumental\Expedientes\Core\<Nombre-Capacidad>\
```

Archivos minimos:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Paridad-Legacy.md
05-Contratos-Api.md
06-Pruebas.md
Diagramas\01-Casos-De-Uso.md
Diagramas\02-Secuencia.md
Diagramas\03-Estados.md
Diagramas\04-Clases.md
```

Cada funcion documentada debe incluir:

```text
nombre
responsabilidad
parametros
retorno
errores funcionales
errores tecnicos sanitizados
dependencias
observabilidad
```

## Pruebas Enterprise Minimas

Para cada endpoint:

1. Request invalido.
2. Sin autenticacion.
3. Sin permiso.
4. Caso exitoso.
5. No encontrado cuando aplique.
6. Error repository sanitizado.
7. Contrato `AppResponses<T>`.
8. Swagger/OpenAPI actualizado si aplica.

Para crear/editar expediente:

1. Validaciones archivisticas.
2. Politicas de permisos, estado, propiedad y auto-registro.
3. Retencion TRD/TVD.
4. Transaccion y rollback.
5. Logs.
6. Concurrencia si existe patron.

Build minimo:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

E2E cuando exista flujo completo:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\Tools\e2e-agent\
```

Si no se puede ejecutar E2E, dejar justificacion formal con:

```text
comando intentado
bloqueo exacto
dato faltante
evidencia del fallo
plan de desbloqueo
```

## RESTRICCIONES CRITICAS

- No crear arquitectura paralela.
- No acceder a repository desde controller.
- No poner SQL en controller.
- No concatenar SQL con entrada de usuario.
- No consumir ASMX legacy.
- No usar Session legacy.
- No aceptar alias de base de datos ni scope global desde frontend.
- No omitir permisos.
- No omitir Swagger/OpenAPI en endpoints nuevos.
- No omitir documentacion tecnica.
- No mezclar dominios en mega catalogos.

## Entregable Final

## ANEXO ENTERPRISE OBLIGATORIO

## CONTEXTO

Cierre transversal de Gestion Expediente. Debe ubicar documentacion existente y actualizar documentacion existente; si no se encuentra, solicitar ruta al usuario.

## Contrato Del Controller

Ruta fisica canonica:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/Expedientes/
```

Validar `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`. No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Validar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con `requestId`, `Code`, `UserMessage`, `metaStatus`. No exponer SQL, stack traces, rutas fisicas, tokens, passwords, connection strings, contenido documental ni SQL sensible.

## Repository

Validar `DapperCrudEngine`, `QueryOptions`, parametros y `DefaultAlias` desde backend/claim. Prohibido concatenar SQL.

## Inyeccion De Dependencias

Validar extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddGestionExpedientes(builder.Configuration)
```

## CRITERIOS DE ACEPTACION

- Swagger/OpenAPI expone endpoints.
- Controllers usan `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Controllers no contienen SQL ni repository directo.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- Errores incluyen `requestId`, `Code`, `UserMessage` y sanitizacion.
- Prueba unit, prueba focal y E2E real pasan o tienen justificacion formal.
- Build pasa.
- Documentacion tecnica queda actualizada.

## PRUEBAS OBLIGATORIAS

- Prueba unit de ErrorCatalog/ErrorDescriptor/ErrorResponseFactory.
- Prueba focal de controller por endpoint implementado.
- Prueba focal de seguridad y permisos.
- Prueba focal de Swagger/OpenAPI.
- Prueba focal de DI.
- E2E real o justificacion formal documentada en `05-Pruebas.md`.

## DOCUMENTACION TECNICA

Ruta obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/Expedientes/Core/SCRUM-000-contratos-observabilidad-pruebas/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## Observabilidad

Validar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

El cierre debe incluir archivos modificados por proyecto, endpoints, DTOs, services, repositories, permisos, errores, observabilidad, pruebas, build, E2E o justificacion formal, documentacion tecnica y riesgos residuales.
