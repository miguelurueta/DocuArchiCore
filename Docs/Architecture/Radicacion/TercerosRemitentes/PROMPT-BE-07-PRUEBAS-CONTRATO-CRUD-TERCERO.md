# PROMPT ARQUITECTONICO - Backend Terceros/Remitentes
# BE-07 - Pruebas de contrato CRUD tercero

## ROL ESPERADO

Actua como arquitecto senior .NET, QA backend y desarrollador de pruebas de DocuArchiCore. Define e implementa la suite de pruebas unitarias, focales y de contrato para el CRUD backend de terceros/remitentes, validando `AppResponses<T>`, permisos, errores, `DapperCrudEngine`, `QueryOptions`, Swagger/OpenAPI y documentacion enterprise.

## CONTEXTO

La migracion backend de terceros/remitentes incluye endpoints para:

- formulario;
- crear;
- editar;
- eliminar;
- permisos;
- `rowTom`;
- autocomplete de campos si se implementa.

Ruta legacy validada para los casos de contrato:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\webservice\WebService_plantilla_validacion.asmx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\RadicadorSimplificado\Web_form_radicacion_simpilificada.js
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
```

Metodos legacy cubiertos por la suite:

- `Service_solicita_estructura_formulario_registro_validacion_externo_id`.
- `Service_registra_tercero_plantilla_validacion_simplificada`.
- `Service_update_tercero_plantilla_validacion_simplificada`.
- `Service_delete_tercero_plantilla_validacion_simplificada`.

Las pruebas deben documentar el contrato consumible por frontend y blindar regresiones de permisos, metadata dinamica y errores controlados.

## OBJETIVO

Crear pruebas unitarias, focales y de contrato para la migracion backend de terceros/remitentes.

Debe cubrir:

- controller;
- service/use case;
- repository;
- contrato DTO;
- errores estructurados;
- DI;
- Swagger/OpenAPI;
- permisos;
- `rowTom`;
- metadata dinamica.

## UBICACION ESPERADA

Rutas canonicas por repo:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

Archivos de produccion bajo prueba:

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

Proyecto de tests backend existente:

```text
tests/TramiteDiasVencimiento.Tests/
```

Archivos sugeridos:

```text
TercerosPlantillaValidacionControllerTests.cs
TercerosPlantillaValidacionServiceTests.cs
TercerosPlantillaValidacionRepositoryTests.cs
TercerosPlantillaValidacionContractTests.cs
TercerosPlantillaValidacionDependencyInjectionTests.cs
TercerosPlantillaValidacionSwaggerTests.cs
```

## CONTRATO DEL CONTROLLER BAJO PRUEBA

Los tests deben verificar que los controllers afectados:

- usan `[ApiController]`;
- usan `[Authorize]`;
- retornan `AppResponses<T>`;
- resuelven `requestId`;
- No SQL, no acceso directo a repositories, delegar a service/use case;
- exponen Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

Endpoints bajo prueba:

```text
POST /api/PlantillaRadicado/terceros/formulario
POST /api/PlantillaRadicado/terceros
PUT /api/PlantillaRadicado/terceros/{idRegistro}
DELETE /api/PlantillaRadicado/terceros/{idRegistro}
```

## REPOSITORY Y DATOS BAJO PRUEBA

Las pruebas de repository deben verificar:

- uso de `DapperCrudEngine`;
- uso de `QueryOptions`;
- filtros parametrizados;
- whitelist de campos dinamicos;
- ausencia de acceso a datos desde controller;
- errores controlados cuando falla persistencia.

Usar Testcontainers/MySQL solo si ya existe patron en el repo y el alcance lo permite; si no aplica, justificarlo en `05-Pruebas.md`.

## PATRON DE ERRORES BAJO PRUEBA

La suite debe verificar:

- `ErrorCatalog`;
- `ErrorDescriptor`;
- `ErrorResponseFactory`;
- Sanitizacion de errores tecnicos;
- `requestId` en errores y `meta`;
- `Code` funcional en errores y metadata;
- `UserMessage` apto para frontend;
- `meta.Status` o `metaStatus`;
- respuesta sin trazas, SQL sensible, tokens ni connection strings.

## CASOS MINIMOS

Formulario:

- crear con `idScript` valido;
- editar con valores actuales;
- `idScript` invalido;
- `idRegistro` inexistente;
- permisos insuficientes;
- contrato de `TerceroPermisosDto`.

Crear:

- success con `rowTom`;
- campos obligatorios faltantes;
- campo no permitido;
- duplicado por campo unico;
- error repository;
- permiso insuficiente.

Editar:

- success con `rowTom` actualizado;
- registro inexistente;
- primary key duplicada;
- intento de modificar primary key;
- permiso insuficiente;
- error repository.

Eliminar:

- success con `rowTom.idValue`;
- registro inexistente;
- primary key duplicada;
- permiso insuficiente;
- error repository.

Permisos:

- usuario con todos los permisos;
- usuario solo adicion;
- usuario solo edicion;
- usuario solo eliminacion;
- usuario sin permisos;
- permiso faltante en cada endpoint.

## REGLAS DE PRUEBA

- No probar comportamiento de UI.
- No depender de ASMX.
- Mockear dependencias cuando sea prueba unitaria.
- Validar shape `AppResponses<T>`.
- Validar errores estructurados.
- Validar `requestId`, `Code`, `UserMessage`, `metaStatus`.
- Validar sanitizacion de errores.
- Validar que no se registren tokens, passwords, connection strings, contenido documental ni SQL sensible.

## INYECCION DE DEPENDENCIAS

La DI debe implementarse con extension method modular y ser probada:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a una llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
```

Para este modulo, usar y probar una llamada equivalente a:

```csharp
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration)
```

## OBSERVABILIDAD

Las pruebas deben verificar o cubrir metadata/logica de observabilidad con:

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

Antes de crear documentos nuevos, ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra.

Crear documentacion tecnica obligatoria en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-pruebas-contrato-crud-tercero/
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

Ejecutar y documentar:

- build segun impacto;
- pruebas unitarias;
- pruebas focales;
- pruebas de controller;
- pruebas de service;
- pruebas de repository;
- pruebas de contrato DTO/AppResponses;
- pruebas de DI;
- pruebas Swagger/OpenAPI;
- pruebas de permisos;
- pruebas de sanitizacion de errores.

## CRITERIOS DE ACEPTACION

- Hay pruebas para los endpoints nuevos.
- Hay pruebas de permisos.
- Hay pruebas de validacion de metadata.
- Hay pruebas de `rowTom`.
- Las pruebas documentan el contrato para frontend.
- Controller ubicado en ruta fisica canonica.
- Controller usa `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Controller no contiene SQL ni repositories directos.
- Swagger/OpenAPI documenta request, response y codigos HTTP.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- Errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y Sanitizacion.
- Documentacion tecnica y diagramas quedan completos.
- Pruebas obligatorias pasan o quedan justificadas si alguna no aplica.

## RESTRICCIONES CRITICAS

- No probar comportamiento de UI.
- No depender de ASMX.
- No construir HTML en backend.
- No exponer SQL, stack traces, tokens, passwords, connection strings ni contenido documental sensible.
- No armar consultas por interpolacion con datos de usuario.
- No acceder a repositories desde controller.
- No relajar autorizacion: la seguridad real debe estar en backend.
- No omitir `AppResponses<T>`.
- No omitir `requestId`, `Code`, `UserMessage` ni metadata de error.
- No omitir pruebas de permisos.
- No omitir pruebas de `rowTom`.

## ENTREGABLE FINAL

Entregar:

- suite de pruebas implementada;
- fixtures/mocks necesarios;
- pruebas de controller, service, repository, contrato, DI y Swagger;
- documentacion tecnica en la ruta obligatoria;
- diagramas renderizables;
- evidencia de build/test ejecutado;
- resumen de riesgos residuales si aplica.
