# PROMPT ARQUITECTONICO - Backend Terceros/Remitentes
# BE-02 - API crear tercero

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa la API critica de creacion de terceros/remitentes respetando Controller -> Service -> Repository, `AppResponses<T>`, seguridad por claims/permisos, `DapperCrudEngine`, `QueryOptions`, ErrorCatalog y documentacion enterprise.

## CONTEXTO ARQUITECTONICO

Este prompt migra la capacidad de crear tercero/remitente desde el flujo legacy de radicacion simplificada.

Servicio legacy origen:

```text
WebService_plantilla_validacion.asmx/Service_registra_tercero_plantilla_validacion_simplificada
```

Ruta legacy validada:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\RadicadorSimplificado\Web_form_radicacion_simpilificada.js
```

Evidencia legacy:

- `WebService_plantilla_validacion.asmx.vb`: metodo `Service_registra_tercero_plantilla_validacion_simplificada`.
- `Web_form_radicacion_simpilificada.js`: llamada Ajax a `../webservice/WebService_plantilla_validacion.asmx/Service_registra_tercero_plantilla_validacion_simplificada`.
- Permiso legacy asociado: `RA_VALIDACION_AGREGAR`.

El legacy agregaba el resultado al TomSelect con `row_tom`. El backend moderno no debe manipular UI; solo debe persistir y retornar contrato.

## OBJETIVO

Crear API REST:

```text
POST /api/PlantillaRadicado/terceros
```

Debe crear un registro en la plantilla de validacion asociada al `idScript` y retornar `rowTom`.

## UBICACION ESPERADA

Rutas canonicas por repo:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

Archivos esperados:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionDtos.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorDescriptor.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorResponseFactory.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
```

## CONTRATO DEL CONTROLLER

El controller debe:

- usar `[ApiController]`;
- usar `[Authorize]`;
- retornar `ActionResult<AppResponses<TerceroOperacionResponseDto>>`;
- validar claim `defaulalias`;
- validar permiso `DocuArchiRAClaims.TerceroAdicionar`;
- resolver `requestId` desde `HttpContext.TraceIdentifier`;
- No SQL, no acceso directo a repositories, delegar a service/use case;
- exponer Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

Codigos HTTP esperados:

- `200 OK` cuando el tercero se crea correctamente;
- `400 BadRequest` para validaciones funcionales, claims invalidos o permisos insuficientes;
- `500 InternalServerError` solo para errores inesperados controlados y sanitizados.

## CONTRATO

Request:

```ts
type TerceroGuardarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
};
```

Response:

```ts
type TerceroOperacionResponseDto = {
  idScript: number;
  idRegistro: number;
  rowTom: {
    idValue: number | string;
    texValue: string;
  };
};
```

La respuesta debe estar envuelta en:

```text
AppResponses<TerceroOperacionResponseDto>
```

Los errores deben incluir `requestId`, `Code`, `UserMessage` y metadata con `metaStatus`.

## REGLAS FUNCIONALES

- Validar `idScript > 0`.
- Validar claim `defaulalias`.
- Validar permiso `DocuArchiRAClaims.TerceroAdicionar`.
- Resolver nombre de plantilla, campo primary key y metadata por `idScript`.
- Filtrar `campos` entrantes contra `campos_plantilla_validacion`.
- Rechazar campos que no pertenecen a la plantilla o registrarlo como error funcional explicito.
- Aplicar reglas de obligatoriedad segun metadata.
- Aplicar reglas de unicidad de negocio segun `Unico_campo_pqr` o metadata equivalente.
- Usar `IDapperCrudEngine` y `QueryOptions`.
- Usar consultas parametrizadas.
- No aceptar `texValue` como identificador.
- No escribir en `Campos[]` del registro de radicacion.
- No consumir ASMX.
- No construir HTML ni devolver ids DOM legacy.

## CONSTRUCCION DE ROWTOM

Despues de insertar:

1. Obtener el id generado o primary key efectivo.
2. Consultar el registro persistido.
3. Construir `rowTom` con la misma regla del autocomplete:
   - `idValue` = primary key.
   - `texValue` = campos de nombre/identificacion o `TomPParameterTomSelelect.CamposTomList`.
   - separador `" | "`.

## REPOSITORY Y DATOS

El repository debe:

- usar `DapperCrudEngine`;
- usar `QueryOptions`;
- usar filtros parametrizados;
- prohibir consultas armadas por interpolacion con datos del usuario;
- usar `RawSelect` solo cuando la consulta requiera expresiones SQL o alias complejos;
- validar whitelist de campos contra metadata antes de persistir;
- mantener el acceso a datos fuera del controller y fuera del DTO;
- devolver errores controlados mediante el patron de errores definido.

## INYECCION DE DEPENDENCIAS

La DI debe implementarse con extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a una llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
```

Para este modulo, usar una llamada equivalente a:

```csharp
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration)
```

## PATRON DE ERRORES

La API critica debe implementar y probar:

- `ErrorCatalog`;
- `ErrorDescriptor`;
- `ErrorResponseFactory`;
- Sanitizacion de errores tecnicos;
- `requestId` en errores y `meta`;
- `Code` funcional en errores y metadata;
- `UserMessage` apto para frontend;
- `meta.Status` o `metaStatus`;
- respuesta sin trazas, SQL sensible, tokens ni connection strings.

Codigos funcionales minimos:

```text
TERCEROS_CREAR_VALIDATION
TERCEROS_CREAR_CLAIM_REQUIRED
TERCEROS_CREAR_FORBIDDEN
TERCEROS_CREAR_FIELD_NOT_ALLOWED
TERCEROS_CREAR_REQUIRED_FIELD
TERCEROS_CREAR_DUPLICATED_FIELD
TERCEROS_CREAR_REPOSITORY_ERROR
TERCEROS_CREAR_UNEXPECTED
```

## OBSERVABILIDAD

Agregar logs y metadata controlada con:

- `requestId`;
- `usuarioId` si esta disponible;
- `fase` o `stage`;
- `durationMs`;
- `errorCode`;
- `metaStatus`.

Prohibido registrar:

- tokens;
- passwords;
- connection strings;
- contenido documental sensible;
- SQL sensible con parametros de usuario.

## DOCUMENTACION TECNICA

Crear documentacion tecnica obligatoria en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-crear-tercero/
```

Archivos obligatorios:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Los diagramas deben ser Mermaid o representacion renderizable.

Documentar funciones impactadas con:

```text
Funciones, parametros, retorno y errores.
```

- nombre;
- parametros;
- retorno;
- errores;
- dependencias;
- observabilidad.

## PRUEBAS OBLIGATORIAS

Cubrir:

- build segun impacto;
- pruebas unitarias del service;
- pruebas focales del controller;
- pruebas del repository con `QueryOptions`;
- pruebas de contrato `AppResponses<TerceroOperacionResponseDto>`;
- pruebas de DI para controller/service/repository;
- Swagger/OpenAPI expone request/response;
- pruebas E2E reales en `Tools/e2e-agent` para la API completa y el flujo completo del endpoint;
- crear tercero exitoso;
- `idScript` invalido;
- campos obligatorios faltantes;
- campo no perteneciente a metadata;
- duplicado por campo unico;
- permiso insuficiente;
- falta claim `defaulalias`;
- error repository controlado;
- `rowTom` construido con primary key y texto esperado;
- sanitizacion de errores;
- `requestId`, `Code`, `UserMessage` y `metaStatus` presentes en errores.

## CRITERIOS DE ACEPTACION

- Existe endpoint `POST /api/PlantillaRadicado/terceros`.
- Controller ubicado en ruta fisica canonica.
- Controller usa `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Controller no contiene SQL ni repositories directos.
- Swagger/OpenAPI documenta request, response y codigos HTTP.
- Inserta registro en la plantilla dinamica correcta.
- Retorna `rowTom.idValue`.
- Retorna `rowTom.texValue`.
- Rechaza campos no permitidos.
- Rechaza duplicados de campos unicos.
- Rechaza usuario sin permiso adicionar.
- No consume ASMX.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- Errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y Sanitizacion.
- Documentacion tecnica y diagramas quedan completos.
- Pruebas E2E reales en `Tools/e2e-agent` pasan o queda justificacion formal si el endpoint no aplica.
- Pruebas obligatorias pasan o quedan justificadas si alguna no aplica.

## RESTRICCIONES CRITICAS

- No migrar jQuery, TomSelect, `data.d`, modales, ids HTML ni estados globales.
- No construir HTML en backend.
- No consumir ASMX.
- No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible.
- No armar consultas por interpolacion con datos de usuario.
- No acceder a repositories desde controller.
- No romper contratos existentes fuera del alcance.
- No cambiar nombres de tablas ni estructura fisica de base de datos.
- No relajar autorizacion: la seguridad real debe estar en backend.
- No aceptar `texValue` como identificador.
- No omitir `AppResponses<T>`.
- No omitir `requestId`, `Code`, `UserMessage` ni metadata de error.

## ENTREGABLE FINAL

Entregar:

- codigo implementado en Controller, Service, Repository, DTOs y errores;
- DI actualizado;
- Swagger/OpenAPI actualizado;
- pruebas unitarias, focales, contrato, repository y DI;
- documentacion tecnica en la ruta obligatoria;
- diagramas renderizables;
- evidencia de build/test ejecutado;
- evidencia de pruebas E2E reales ejecutadas en `Tools/e2e-agent`;
- resumen de riesgos residuales si aplica.
