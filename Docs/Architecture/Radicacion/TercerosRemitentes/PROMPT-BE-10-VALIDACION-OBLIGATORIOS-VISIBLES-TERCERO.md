# PROMPT ARQUITECTONICO - Backend Terceros/Remitentes
# BE-10 - Validacion de obligatorios solo para campos visibles

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Corrige quirurgicamente la validacion de campos obligatorios en operaciones de registro y actualizacion de terceros/remitentes, respetando Controller -> Service -> Repository, `AppResponses<T>`, seguridad por claims/permisos, `DapperCrudEngine`, `QueryOptions`, ErrorCatalog, Swagger/OpenAPI, extension method modular de DI y documentacion enterprise.

## CONTEXTO ARQUITECTONICO

En el flujo moderno de terceros/remitentes ya existen operaciones CRUD y validaciones de metadata para crear y actualizar terceros. La exploracion detecto una brecha funcional: los campos marcados como obligatorios se validan aunque no sean visibles para la plantilla/formulario.

Regla correcta:

```text
Un campo dinamico solo es obligatorio efectivo si:
Visible_Campo == 1
Obligatorio_Campo == 1
no es primary key
```

Rutas productivas actuales a revisar:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\PlantillaValidacion\TercerosPlantillaValidacionService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaValidacion\CamposPlantillaValidacionR.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\Radicacion\PlantillaValidacion\PlantillaValidacionDtos.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\PlantillaRadicado\TercerosPlantillaValidacionController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TercerosPlantillaValidacionServiceTests.cs
```

Evidencia actual:

- `TercerosPlantillaValidacionService.cs`: `CrearAsync` invoca `ValidateCamposGuardar`.
- `TercerosPlantillaValidacionService.cs`: `ActualizarAsync` invoca `ValidateCamposGuardar`.
- `TercerosPlantillaValidacionService.cs`: el DTO de formulario expone `Visible = campo.Visible_Campo == 1` y `Obligatorio = campo.Obligatorio_Campo == 1`.
- `TercerosPlantillaValidacionService.cs`: `ValidateCamposGuardar` calcula obligatorios faltantes con `Obligatorio_Campo == 1`, pero no filtra `Visible_Campo == 1`.
- `CamposPlantillaValidacionR.cs`: la metadata usa `cpv.Visible_Campo AS Visible_Campo` y mantiene `cpv.Obligatorio_Campo AS Obligatorio_Campo`; no debe filtrar visibilidad porque tambien alimenta autocomplete de plantilla de radicacion.

Rutas legacy que sustentan la regla:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Publico\ClassPqrs.vb
```

En legacy aparecen validaciones con la forma:

```text
Visible_Campo = 1
IDENTI_CAMPO <> 1
Obligatorio_Campo = 1
```

No migrar deuda tecnica legacy; solo conservar la regla funcional.

## OBJETIVO

Corregir la validacion backend compartida de crear y actualizar terceros para que los campos no visibles no bloqueen registro ni actualizacion aunque esten marcados como obligatorios en metadata.

Endpoints impactados:

```text
POST /api/PlantillaRadicado/terceros
PUT /api/PlantillaRadicado/terceros/{idRegistro}
```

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
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-validacion-obligatorios-visibles-tercero/
```

No crear un nuevo service si el cambio se resuelve correctamente en el pipeline compartido `ValidateCamposGuardar`.

## CONTRATO DEL CONTROLLER

El controller debe mantenerse sin cambios de contrato publico salvo que una prueba detecte una inconsistencia real.

Debe conservar:

- `[ApiController]`;
- `[Authorize]`;
- `ActionResult<AppResponses<TerceroOperacionResponseDto>>`;
- claim `defaulalias`;
- permisos `DocuArchiRAClaims.TerceroAdicionar` y `DocuArchiRAClaims.TerceroEditar`;
- `requestId` desde `HttpContext.TraceIdentifier`;
- No SQL, no acceso directo a repositories, delegar a service/use case;
- Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.

Codigos HTTP esperados:

- `200 OK` cuando el tercero se crea o actualiza correctamente.
- `400 BadRequest` para validaciones funcionales reales.
- `500 InternalServerError` solo para errores inesperados controlados y sanitizados.

## CONTRATO

No cambiar DTOs publicos:

```ts
type TerceroGuardarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
};

type TerceroActualizarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
};

type TerceroOperacionResponseDto = {
  idScript: number;
  idRegistro: number;
  rowTom: {
    idValue: number | string;
    texValue: string;
  };
};
```

La respuesta debe seguir envuelta en:

```text
AppResponses<TerceroOperacionResponseDto>
```

Los errores deben incluir `requestId`, `Code`, `UserMessage` y metadata con `metaStatus`.

## REGLAS FUNCIONALES

- Crear y actualizar deben reutilizar la misma regla de obligatorios efectivos.
- Un campo no visible (`Visible_Campo != 1`) no debe ser exigido aunque `Obligatorio_Campo == 1`.
- Un campo visible (`Visible_Campo == 1`) y obligatorio (`Obligatorio_Campo == 1`) debe seguir siendo exigido.
- La primary key no debe exigirse ni aceptarse como campo modificable.
- Campos no enviados y no visibles no deben agregarse artificialmente al payload persistido.
- Campos no visibles enviados por el frontend deben seguir pasando por whitelist de metadata y validacion de tipo si se aceptan por compatibilidad; no relajar la whitelist.
- No cambiar la semantica de `Visible` y `Obligatorio` que se expone al formulario.
- No cambiar `CamposPlantillaValidacionR` salvo que se demuestre que esta trayendo una columna incorrecta. Para el formulario de tercero ya se demostro con E2E real que la columna correcta de visibilidad es `Visible_Campo`, no `Visible_Campo_pqr`; el filtrado de visibles debe quedarse en el service del endpoint, no en el repository compartido.

Pseudoregla esperada:

```csharp
var obligatorioFaltante = metadata
    .Where(x => x.Visible_Campo == 1 &&
        x.Obligatorio_Campo == 1 &&
        !string.Equals(x.Nombre_Campo, campoPrimaryKey, StringComparison.OrdinalIgnoreCase))
    ...
```

## REPOSITORY Y DATOS

Para el formulario de tercero, la plantilla se resuelve por `IdScript`; no se debe hardcodear `plantilla_validacion_id_plantilla_validacion`.

Verificar que se mantenga:

- `cpv.Visible_Campo AS Visible_Campo`;
- sin filtro `cpv.Visible_Campo = 1` en `CamposPlantillaValidacionR`;
- filtro `Visible_Campo = 1` solo al construir `TerceroFormularioResponseDto.Campos`;
- `cpv.Obligatorio_Campo AS Obligatorio_Campo`;
- `DapperCrudEngine`;
- `QueryOptions`;
- consultas parametrizadas;
- sin SQL en service ni controller.

Si se decide cambiar el origen de visibilidad, documentar evidencia funcional y query legacy exacta. No inventar columnas.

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

No se espera modificar DI. Si se toca, justificarlo y cubrirlo con prueba focal.

## PATRON DE ERRORES

La API critica debe conservar y probar:

- `ErrorCatalog`;
- `ErrorDescriptor`;
- `ErrorResponseFactory`;
- Sanitizacion de errores tecnicos;
- `requestId` en errores y `meta`;
- `Code` funcional en errores y metadata;
- `UserMessage` apto para frontend;
- `meta.Status` o `metaStatus`;
- respuesta sin trazas, SQL sensible, tokens ni connection strings.

Codigos funcionales existentes a preservar:

```text
TERCEROS_CREAR_REQUIRED_FIELD
TERCEROS_EDITAR_REQUIRED_FIELD
TERCEROS_CREAR_FIELD_NOT_ALLOWED
TERCEROS_EDITAR_FIELD_NOT_ALLOWED
TERCEROS_CREAR_FIELD_TYPE_INVALID
TERCEROS_EDITAR_FIELD_TYPE_INVALID
```

No agregar codigos nuevos si los existentes cubren el caso.

## OBSERVABILIDAD

Mantener logs y metadata controlada con:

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
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-validacion-obligatorios-visibles-tercero/
```

Si es una actualizacion o FIX, ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra.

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

- `ValidateCamposGuardar`;
- `CrearAsync`;
- `ActualizarAsync`;
- pruebas agregadas;
- evidencia legacy;
- decision sobre visibilidad efectiva.

## PRUEBAS OBLIGATORIAS

Cubrir:

- build segun impacto;
- pruebas unitarias del service;
- pruebas focales de crear;
- pruebas focales de actualizar;
- pruebas de contrato `AppResponses<TerceroOperacionResponseDto>`;
- Swagger/OpenAPI no cambia contrato publico;
- sanitizacion de errores;
- `requestId`, `Code`, `UserMessage` y `metaStatus` presentes en errores.

Casos minimos nuevos:

```text
CrearAsync_CuandoCampoNoVisibleEsObligatorioYNoViene_NoRetornaRequiredField
ActualizarAsync_CuandoCampoNoVisibleEsObligatorioYNoViene_NoRetornaRequiredField
CrearAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField
ActualizarAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField
```

Los tests deben construir metadata con:

```text
Visible_Campo = 0
Obligatorio_Campo = 1
IDENTI_CAMPO != 1
```

y demostrar que ese campo no bloquea.

## CRITERIOS DE ACEPTACION

- Crear tercero no falla cuando falta un campo con `Visible_Campo = 0` y `Obligatorio_Campo = 1`.
- Actualizar tercero no falla cuando falta un campo con `Visible_Campo = 0` y `Obligatorio_Campo = 1`.
- Crear tercero sigue fallando cuando falta un campo con `Visible_Campo = 1` y `Obligatorio_Campo = 1`.
- Actualizar tercero sigue fallando cuando falta un campo con `Visible_Campo = 1` y `Obligatorio_Campo = 1`.
- No se modifica el contrato publico de crear/actualizar.
- No se relaja whitelist de campos permitidos.
- No se permite modificar primary key.
- Controller ubicado en ruta fisica canonica.
- Controller usa `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Controller no contiene SQL ni repositories directos.
- Swagger/OpenAPI documenta request, response y codigos HTTP.
- Repository mantiene `DapperCrudEngine` y `QueryOptions`.
- Errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y Sanitizacion.
- Documentacion tecnica y diagramas quedan completos.
- Pruebas obligatorias pasan o quedan justificadas si alguna no aplica.

## RESTRICCIONES CRITICAS

- No migrar jQuery, TomSelect, `data.d`, WebForms, ASMX, ids HTML ni estados globales.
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
- No exigir campos no visibles como obligatorios efectivos.

## ENTREGABLE FINAL

Entregar:

- cambio quirurgico en `ValidateCamposGuardar` o helper equivalente;
- pruebas unitarias/focales nuevas para crear y actualizar;
- evidencia de build/test ejecutado;
- documentacion tecnica en la ruta obligatoria;
- diagramas renderizables;
- resumen de compatibilidad con legacy;
- confirmacion de que no cambio el contrato publico ni la DI salvo justificacion formal.
