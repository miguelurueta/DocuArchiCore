# Funciones

Este documento describe las funciones de prueba agregadas para SCRUM-355. No se agregan funciones productivas nuevas.

## `Controller_ConsultaPrevia_CumpleContratoSeguridadYDelegacion`

Ruta: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs`

Firma: `public void Controller_ConsultaPrevia_CumpleContratoSeguridadYDelegacion()`

Responsabilidad: inspeccionar por reflection el controller moderno y validar que cada endpoint mantiene `AppResponses<T>`, `[Authorize]`, `[ApiController]`, ruta base, metadata Swagger y ausencia de repository directo.

Parametros: no recibe parametros.

Retorno: test PASS/FAIL.

Errores/excepciones: assertion xUnit con descripcion del contrato roto.

Validaciones: route base, atributos, constructor, campos privados, tipo de retorno y `ProducesResponseType`.

Dependencias: `ConsultaPreviaRadicadoController`, `AppResponses<T>`, DTOs de Consulta Previa y metadata ASP.NET Core.

Observabilidad: falla con mensaje de assertion en la suite focal; no escribe logs productivos.

Pruebas: cubierta por `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"`.

## `ProductCode_ConsultaPrevia_NoMigraArtefactosWebFormsLegacy`

Ruta: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs`

Firma: `public void ProductCode_ConsultaPrevia_NoMigraArtefactosWebFormsLegacy()`

Responsabilidad: escanear codigo productivo en Api, DTOs, Models, Services y Repository para bloquear identificadores legacy WebForms.

Parametros: no recibe parametros.

Retorno: test PASS si no hay ocurrencias en codigo productivo.

Errores/excepciones: assertion xUnit con archivo y termino legacy encontrado.

Validaciones: ausencia de `UpdatePanel`, `__doPostBack`, `FindControl`, `HiddenField`, botones y checks WebForms.

Dependencias: archivos `.cs` productivos bajo los repos satelite.

Observabilidad: evidencia queda en salida de `dotnet test`; evita deuda legacy antes del merge.

Pruebas: cubierta por la suite focal `ConsultaPreviaRadicado`.

## `Services_ConsultaPrevia_MantieneSubestructuraSinCsEnRaiz`

Ruta: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs`

Firma: `public void Services_ConsultaPrevia_MantieneSubestructuraSinCsEnRaiz()`

Responsabilidad: validar que `MiApp.Services/Service/Radicacion/ConsultaPrevia/` contiene solo subcarpetas y no archivos `.cs` planos.

Parametros: no recibe parametros.

Retorno: test PASS si la estructura se mantiene.

Errores/excepciones: assertion xUnit con lista de archivos planos detectados.

Validaciones: existencia de subcarpetas `Core`, `Estructura`, `Query`, `Detalle`, `Acciones` y `Errors`.

Dependencias: estructura fisica de `MiApp.Services`.

Observabilidad: falla temprana en CI/local si se introduce deuda de estructura.

Pruebas: cubierta por la suite focal `ConsultaPreviaRadicado`.

## `Repositories_ConsultaPrevia_UsanDapperCrudEngineQueryOptionsYTransaccionesControladas`

Ruta: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs`

Firma: `public void Repositories_ConsultaPrevia_UsanDapperCrudEngineQueryOptionsYTransaccionesControladas()`

Responsabilidad: validar uso de `IDapperCrudEngine`, `QueryOptions`, parametros, `IDbConnectionFactory`, `BeginTransaction`, `Commit`, `Rollback` y whitelist de tablas de relacion.

Parametros: no recibe parametros.

Retorno: test PASS si el patron de persistencia es compatible con el estandar.

Errores/excepciones: assertion xUnit con patron faltante.

Validaciones: `RawParameters`, filtros `plantillaId/tipo/radicado`, no `IDbConnectionFactory` en query repository, transacciones controladas en action repository y `ResolveRelacionTable`.

Dependencias: repositories de estructura, query y acciones en `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/`.

Observabilidad: protege el estandar de persistencia antes de merge; la evidencia queda en salida de test.

Pruebas: cubierta por la suite focal `ConsultaPreviaRadicado`.

## `ErrorCatalog_ConsultaPrevia_TieneCodigosUnicosYDescriptoresCompletos`

Ruta: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs`

Firma: `public void ErrorCatalog_ConsultaPrevia_TieneCodigosUnicosYDescriptoresCompletos()`

Responsabilidad: validar que el catalogo de errores tiene codigos unicos, `Type`, `UserMessage`, `HttpStatus` y `MetaStatus`.

Parametros: no recibe parametros.

Retorno: test PASS si el catalogo es consistente.

Errores/excepciones: assertion xUnit con codigo duplicado o descriptor incompleto.

Validaciones: unicidad de `Code`, rango HTTP 400-599, `Type`, `UserMessage` y `MetaStatus`.

Dependencias: `ConsultaPreviaRadicadoErrorCatalog`.

Observabilidad: mantiene errores funcionales auditables y aptos para frontend.

Pruebas: cubierta por la suite focal `ConsultaPreviaRadicado`.
