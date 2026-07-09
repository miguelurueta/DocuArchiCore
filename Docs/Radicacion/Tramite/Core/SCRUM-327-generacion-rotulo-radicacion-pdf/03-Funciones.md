# Funciones

## RotuloRadicacionController.ObtenerPdf

| Campo | Detalle |
| --- | --- |
| Repo | `DocuArchi.Api` |
| Ruta | `Controllers/Radicacion/Tramite/RotuloRadicacionController.cs` |
| Namespace | `DocuArchi.Api.Controllers.Radicacion.Tramite` |
| Clase | `RotuloRadicacionController` |
| Firma | `Task<IActionResult> ObtenerPdf(long idEstadoRadicado, CancellationToken cancellationToken)` |
| Endpoint | `GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf` |
| Responsabilidad | Exponer el contrato HTTP para generar PDF usando `idEstadoRadicado`. |

### Parametros

| Nombre | Tipo | Origen | Regla |
| --- | --- | --- | --- |
| `idEstadoRadicado` | `long` | Route | Debe ser mayor que cero. |
| `cancellationToken` | `CancellationToken` | ASP.NET Core | Propaga cancelacion de request. |

### Retorno

| Escenario | Retorno |
| --- | --- |
| Exito | `FileContentResult` con `application/pdf`, `Content-Disposition: inline` y `Cache-Control: no-store`. |
| Error funcional | JSON `AppResponses` con status HTTP correspondiente. |

### Validaciones

- Claim `defaulalias` requerido.
- Claim `usuarioid` requerido y numerico.
- `idEstadoRadicado` requerido y positivo.

### Dependencias

- `IRotuloRadicacionService`
- Infraestructura de autenticacion `[Authorize]`

### Pruebas que la cubren

- `RotuloRadicacionControllerTests` valida exito por estado.
- `RotuloRadicacionControllerTests` valida claims invalidos.
- `RotuloRadicacionControllerTests` valida mapeo de no encontrado.

## RotuloRadicacionController.ObtenerPdfPorRadicado

| Campo | Detalle |
| --- | --- |
| Repo | `DocuArchi.Api` |
| Ruta | `Controllers/Radicacion/Tramite/RotuloRadicacionController.cs` |
| Namespace | `DocuArchi.Api.Controllers.Radicacion.Tramite` |
| Clase | `RotuloRadicacionController` |
| Firma | `Task<IActionResult> ObtenerPdfPorRadicado(string consecutivoRadicado, CancellationToken cancellationToken)` |
| Endpoint | `GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf` |
| Responsabilidad | Exponer el contrato HTTP alterno cuando la pantalla solo conoce el numero de radicado. |

### Parametros

| Nombre | Tipo | Origen | Regla |
| --- | --- | --- | --- |
| `consecutivoRadicado` | `string` | Route | No debe estar vacio. Debe conservar formato exacto del radicado. |
| `cancellationToken` | `CancellationToken` | ASP.NET Core | Propaga cancelacion de request. |

### Retorno

| Escenario | Retorno |
| --- | --- |
| Exito | `FileContentResult` PDF. |
| Radicado no encontrado | JSON funcional 404. |
| Datos insuficientes | JSON funcional 409. |

### Validaciones

- No transforma el consecutivo salvo decodificacion normal de ruta.
- No recibe tabla, plantilla, usuario ni alias desde frontend.

### Pruebas que la cubren

- `RotuloRadicacionControllerTests` valida exito por consecutivo.
- `RotuloRadicacionRepositoryTests` valida fallback cuando no existe estado.

## RotuloRadicacionService.GeneraPdf

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Services` |
| Ruta | `Service/Radicacion/Tramite/RotuloRadicacionService.cs` |
| Namespace | `MiApp.Services.Service.Radicacion.Tramite` |
| Clase | `RotuloRadicacionService` |
| Firma | `Task<RotuloRadicacionPdfResultDto> GeneraPdf(long idEstadoRadicado, int idUsuarioGestion, string defaultDbAlias, string? requestId = null)` |
| Responsabilidad | Orquestar generacion de PDF por estado. |

### Parametros

| Nombre | Tipo | Regla |
| --- | --- | --- |
| `idEstadoRadicado` | `long` | Debe ser mayor que cero. |
| `idUsuarioGestion` | `int` | Debe venir del claim `usuarioid`. |
| `defaultDbAlias` | `string` | Debe venir del claim `defaulalias`. |
| `requestId` | `string?` | Se usa para trazabilidad de errores. |

### Retorno

`RotuloRadicacionPdfResultDto` con:

| Campo | Uso |
| --- | --- |
| `Bytes` | Contenido binario del PDF. |
| `ContentType` | `application/pdf`. |
| `FileName` | `rotulo-{consecutivo}.pdf`. |

### Errores

- Error funcional 400 si el identificador no es valido.
- Error funcional 404 si el radicado o plantilla no existe.
- Error funcional 409 si no hay datos suficientes o el PDF no es valido.

### Dependencias

- `IRemitDestInternoR`
- `IRotuloRadicacionRepository`
- `IRotuloRadicacionPdfGenerator`
- `ILogger<RotuloRadicacionService>`

### Pruebas que la cubren

- `RotuloRadicacionServiceTests` valida generacion exitosa.
- `RotuloRadicacionServiceTests` valida error por identificador invalido.
- `RotuloRadicacionServiceTests` valida PDF invalido.

## RotuloRadicacionService.GeneraPdfPorConsecutivo

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Services` |
| Ruta | `Service/Radicacion/Tramite/RotuloRadicacionService.cs` |
| Namespace | `MiApp.Services.Service.Radicacion.Tramite` |
| Clase | `RotuloRadicacionService` |
| Firma | `Task<RotuloRadicacionPdfResultDto> GeneraPdfPorConsecutivo(string consecutivoRadicado, int idUsuarioGestion, string defaultDbAlias, string? requestId = null)` |
| Responsabilidad | Orquestar generacion de PDF cuando no se dispone de `idEstadoRadicado`. |

### Parametros

| Nombre | Tipo | Regla |
| --- | --- | --- |
| `consecutivoRadicado` | `string` | No debe estar vacio; no debe normalizarse perdiendo ceros o formato. |
| `idUsuarioGestion` | `int` | Debe venir del claim autenticado. |
| `defaultDbAlias` | `string` | Alias de base resuelto por claim. |
| `requestId` | `string?` | Trazabilidad de error. |

### Flujo interno

1. Valida consecutivo.
2. Resuelve usuario radicador.
3. Solicita datos al repositorio por consecutivo.
4. Genera PDF.
5. Valida encabezado `%PDF`.
6. Retorna `RotuloRadicacionPdfResultDto`.

### Pruebas que la cubren

- `RotuloRadicacionServiceTests` valida generacion por consecutivo.
- E2E real valida endpoint HTTP con autenticacion y base real.

## RotuloRadicacionRepository.SolicitaDatosRotulo

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Repository` |
| Ruta | `Repositorio/Radicador/Tramite/RotuloRadicacionRepository.cs` |
| Namespace | `MiApp.Repository.Repositorio.Radicador.Tramite` |
| Clase | `RotuloRadicacionRepository` |
| Firma | `Task<RotuloRadicacionData?> SolicitaDatosRotulo(long idEstadoRadicado, int idUsuarioRadicador, string defaultDbAlias)` |
| Responsabilidad | Leer datos reales del rotulo desde el estado de radicacion. |

### Consultas principales

| Tabla | Uso |
| --- | --- |
| `ra_rad_estados_modulo_radicacion` | Consecutivo, codigo de barras, id plantilla y asociacion al usuario. |
| `system_plantilla_radicado` | Nombre de tabla dinamica. |
| `plantilla_impresion_radicacion` | Campos configurados para impresion. |
| Tabla dinamica | Valores guardados del radicado. |
| `Empresa_Radicacion_correspondencia` | Campo legacy `NOMBRE_EMPRESA`. |

### Validaciones

- Usa `QueryOptions` y filtros parametrizados.
- No recibe nombres de tabla desde frontend.
- Valida identificadores dinamicos antes de usarlos en lectura.

### Pruebas que la cubren

- `RotuloRadicacionRepositoryTests` valida consulta por estado.
- `RotuloRadicacionRepositoryTests` valida que se use tabla dinamica resuelta desde metadata.

## RotuloRadicacionRepository.SolicitaDatosRotuloPorConsecutivo

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Repository` |
| Ruta | `Repositorio/Radicador/Tramite/RotuloRadicacionRepository.cs` |
| Namespace | `MiApp.Repository.Repositorio.Radicador.Tramite` |
| Clase | `RotuloRadicacionRepository` |
| Firma | `Task<RotuloRadicacionData?> SolicitaDatosRotuloPorConsecutivo(string consecutivoRadicado, int idUsuarioRadicador, string defaultDbAlias)` |
| Responsabilidad | Resolver datos del rotulo usando solo el numero de radicado. |

### Orden de resolucion

1. Buscar estado en `ra_rad_estados_modulo_radicacion`.
2. Si existe, reutilizar el flujo por estado.
3. Si no existe, buscar en `ra_registro_general_radicacion`.
4. Resolver `id_Plantilla` por `system_plantilla_radicado.Nombre_Plantilla_Radicado`.
5. Consultar `plantilla_impresion_radicacion`.
6. Consultar tabla dinamica por `Consecutivo_Rad`.

### Pruebas que la cubren

- `RotuloRadicacionRepositoryTests` valida fallback confirmado por arquitectura: radicado sin fila en `ra_rad_estados_modulo_radicacion`.

## RotuloRadicacionPdfGenerator.Generar

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Services` |
| Ruta | `Service/Radicacion/Tramite/RotuloRadicacionPdfGenerator.cs` |
| Namespace | `MiApp.Services.Service.Radicacion.Tramite` |
| Clase | `RotuloRadicacionPdfGenerator` |
| Firma | `byte[] Generar(RotuloRadicacionData data)` |
| Responsabilidad | Crear el PDF del rotulo en memoria. |

### Entrada

`RotuloRadicacionData` con consecutivo, codigo de barras, plantilla y campos ordenados.

### Salida

Arreglo de bytes con documento PDF valido.

### Reglas

- Pagina cuadrada aproximada de 283 x 283 puntos.
- Fuente legible.
- Impresion secuencial de pares `Campo_Plantilla: Valor`.
- Incluye consecutivo y codigo de barras como texto cuando exista.
- No escribe archivos temporales.

### Pruebas que la cubren

- `RotuloRadicacionPdfGeneratorTests` valida que el resultado inicie con `%PDF`.
- `RotuloRadicacionPdfGeneratorTests` valida generacion con campos vacios.

## RadicacionDynamicIdentifierValidator.Resolve

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Repository` |
| Ruta | `Repositorio/Radicador/Tramite/RadicacionDynamicIdentifierValidator.cs` |
| Namespace | `MiApp.Repository.Repositorio.Radicador.Tramite` |
| Clase | `RadicacionDynamicIdentifierValidator` |
| Firma | `string Resolve(string identifier, string fieldName)` |
| Responsabilidad | Validar nombres dinamicos de tabla o campo antes de usarlos como identificadores SQL. |

### Regla

Solo acepta identificadores con letras, numeros y `_`:

```txt
^[A-Za-z0-9_]+$
```

### Bloquea

- Espacios.
- Puntos.
- Punto y coma.
- Guiones.
- Comentarios SQL.
- Identificadores vacios.

### Pruebas que la cubren

- `RotuloRadicacionRepositoryTests` valida rechazo de tabla dinamica no segura.

## GruposWorkflowR.SolicitaIdActividadRelacionadaGrupo

| Campo | Detalle |
| --- | --- |
| Repo | `MiApp.Repository` |
| Ruta | `Repositorio/Workflow/Grupo/GruposWorkflowR.cs` |
| Namespace | `MiApp.Repository.Repositorio.Workflow.Grupo` |
| Clase | `GruposWorkflowR` |
| Cambio | Corrige columna `Id_Actvidad` a `id_Actividad`. |
| Responsabilidad | Consultar la actividad relacionada al grupo workflow usando la columna real de BD. |

### Regla

No se crea columna nueva en base de datos. La correccion ajusta el contrato de consulta a la columna existente.

### Pruebas que la cubren

- `GruposWorkflowRTests` valida que `QueryOptions.Columns` use `id_Actividad`.

