# PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND

Ruta absoluta de este prompt:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND.md
```

## Objetivo

Cerrar las brechas backend que impiden o vuelven ambiguo el consumo del formulario frontend de creación y edición de expedientes.

El alcance principal es implementar el listado público y autorizado de subseries dependientes de una serie. También debe corregir la precarga de responsable en `edit-model`, revisar la consistencia de alcance de las operaciones dependientes del instrumento y dejar contratos, errores, observabilidad, documentación y pruebas alineados con el comportamiento realmente implementado.

Endpoint canónico obligatorio:

```http
GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries
```

Wrapper obligatorio:

```text
AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>
```

El contrato debe conservar el patrón genérico institucional `AppResponses<T>`.

## Rol Esperado

Actúa como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en gestión documental, TRD/TVD, seguridad por alcance, contratos REST, Dapper, migración controlada de legacy, observabilidad y pruebas enterprise.

## Evidencia AS-BUILT Confirmada

Antes de modificar código, verificar nuevamente estas rutas y símbolos reales:

```text
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
MiApp.DTOs/DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieDtos.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoQueryService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRepository.cs
MiApp.Services/Service/GestorDocumental/Expedientes/EditarExpedienteUseCase.cs
MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs
MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs
MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs
```

Estado actual que motiva el cambio:

- Existe `GET /api/instrumentos-archivisticos/{idInstrumento}/series`.
- No existe controller, minimal API, servicio público, repositorio de listado ni DTO público para subseries.
- La tabla `subseries_documentales` ya se consulta internamente para validación y retención.
- `POST` y `PUT` de expedientes ya aceptan `idSubSerie:int?` y validan su relación con la serie cuando se informa.
- `create-model` y `edit-model` deliberadamente no cargan series ni subseries masivas.
- La documentación de creación indica cargar series/subseries mediante endpoints dependientes, pero solo está implementado el endpoint de series.
- `edit-model` declara `idResponsable`, pero el flujo actual no garantiza que el ID quede poblado aunque exista información descriptiva del responsable.

## Referencia Legacy Obligatoria

Raíz del sistema legacy:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Revisar y documentar como mínimo:

```text
Gestion\Class_series_documentales.vb
Gestion\ClassGaGestionInstrumento.vb
Gestion\ClassGaExpediente.vb
Gestion\FormGaAgregarExpediente.aspx.vb
Gestion\WebFormGaEditarExpediente.aspx.vb
```

Identificar la regla legacy real para estado, visibilidad, orden y código de subserie. No asumir que `Estado_SubSerie` y `Estado_Publico_Sub_Serie` tienen la misma semántica.

## Alcance Funcional Obligatorio

### 1. Listado De Subseries

Implementar:

```http
GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries
Authorization: Bearer <token>
```

No aceptar:

```text
areaId
instrumentoId por query
alias/defaultAlias
usuarioId
scope global
nombre de tabla o columna
```

Reglas:

1. Validar `idInstrumento > 0`.
2. Validar `idSerie > 0`.
3. Resolver alias, usuario y alcance exclusivamente desde el contexto autenticado.
4. Aplicar `IInstrumentoArchivisticoScopePolicy` o la política equivalente ya utilizada por series.
5. Validar que el instrumento exista y sea visible para el usuario.
6. Validar que la serie pertenezca al instrumento.
7. Para usuario restringido, validar que el área de la serie pertenezca a `AuthorizedAreaIds`.
8. Consultar subseries por `idSerie` y `idInstrumento`; no confiar solo en `idSerie` si el esquema permite validar ambos.
9. Retornar `200` con `data: []` cuando la serie válida no tenga subseries.
10. No devolver tiempos de retención, disposiciones finales, observaciones internas ni tipologías en este catálogo.
11. No confundir esta operación con el contexto `TRD_SUBSERIE` de tipologías documentales; ese flujo recibe una subserie conocida y devuelve tipologías, no lista subseries.

### 2. Contrato DTO

Crear o extender el archivo canónico de DTOs de instrumentos archivísticos con:

```csharp
public sealed class InstrumentoArchivisticoSubSerieDto
{
    [JsonPropertyName("idSubSerie")]
    public int IdSubSerie { get; init; }

    [JsonPropertyName("codigoSubSerie")]
    public string CodigoSubSerie { get; init; } = string.Empty;

    [JsonPropertyName("nombreSubSerie")]
    public string NombreSubSerie { get; init; } = string.Empty;

    [JsonPropertyName("idSerie")]
    public int IdSerie { get; init; }

    [JsonPropertyName("idInstrumento")]
    public int IdInstrumento { get; init; }

    [JsonPropertyName("seleccionable")]
    public bool Seleccionable { get; init; }
}
```

Mapeo esperado, sujeto a verificación contra el esquema real:

```text
Id_SubSeries                                      -> IdSubSerie
Consecutivo_Subserie o Codigo_Arbitrario verificado -> CodigoSubSerie
Nombre_Subserie                                   -> NombreSubSerie
Series_Documentales_Id_Series                     -> IdSerie
Ra_registro_instrumento_archivistico_id_instrumento -> IdInstrumento
Estado_SubSerie / Estado_Publico_Sub_Serie        -> Seleccionable según regla legacy verificada
```

No inventar un código compuesto si el legacy distingue consecutivo y código arbitrario. Documentar la decisión de mapeo.

### 3. Corrección De `idResponsable` En Edit Model

El `GET /api/gestion-expedientes/{idExpediente}/edit-model` debe devolver un `expediente.idResponsable` utilizable por el frontend cuando el responsable persistido pueda resolverse de forma inequívoca.

Reglas:

- Verificar primero si `expediente_archivo` o una relación existente conserva el ID canónico del responsable.
- Si existe ID persistido, mapearlo directamente.
- Si solo existe identificación, permitir resolución contra `remit_dest_interno` únicamente cuando la coincidencia sea única, activa y del tenant actual.
- No resolver por nombre libre si puede producir ambigüedad.
- No inventar `0` ni usar el usuario autenticado como sustituto silencioso.
- Si no existe resolución inequívoca, conservar `idResponsable:null`, mantener el nombre descriptivo y documentar la limitación o warning contractual según el patrón vigente.
- No agregar una migración o columna nueva sin evidencia de que sea necesaria y sin documentarla explícitamente.

### 4. Consistencia De Alcance

Revisar las siguientes operaciones existentes:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos
GET /api/instrumentos-archivisticos/{idInstrumento}/retencion
GET /api/usuarios/responsables/search
```

Para ciclos y retención:

- Aplicar la misma visibilidad de instrumento que usa el listado de series.
- Un instrumento fuera del alcance debe responder `404` para evitar enumeración.
- La entrada del frontend no puede ampliar el alcance.

Para responsables:

- Verificar en legacy y requerimientos si la búsqueda es por tenant completo o por áreas autorizadas.
- No cambiar silenciosamente el alcance existente sin evidencia funcional.
- Documentar de manera explícita la regla final y cubrirla con pruebas.
- Mantener búsqueda por demanda; no agregar responsables masivos a `create-model` ni `edit-model`.

## Contrato Del Controller

Extender el controller existente:

```text
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
```

La ruta física sigue la plantilla canónica `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`; para este módulo se materializa en `GestionDocumental/InstrumentosArchivisticos`.

Requisitos:

- `[ApiController]` y `[Authorize]` existentes.
- `ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>>`.
- Swagger/OpenAPI con respuestas `200`, `400`, `401`, `403`, `404` y `500`.
- Resolver `requestId` mediante el mecanismo estándar.
- No SQL, no acceso directo a repositories desde controller; delegar validación, alcance y consulta a service/use case.

Ejemplo de éxito:

```json
{
  "success": true,
  "message": "OK",
  "data": [
    {
      "idSubSerie": 25,
      "codigoSubSerie": "12.1",
      "nombreSubSerie": "Contratos laborales",
      "idSerie": 45,
      "idInstrumento": 3,
      "seleccionable": true
    }
  ],
  "errors": [],
  "meta": {
    "Status": "success",
    "RequestId": "...",
    "Total": 1
  }
}
```

## Contrato De Errores

Reutilizar `InstrumentoArchivisticoErrorCatalog`, `InstrumentoArchivisticoErrorDescriptor` e `InstrumentoArchivisticoErrorResponseFactory`.

Códigos mínimos:

| HTTP | Código | Condición |
|---:|---|---|
| 400 | `INSTRUMENTO_ID_INVALID` | `idInstrumento <= 0` |
| 400 | `INSTRUMENTO_SERIE_ID_INVALID` | `idSerie <= 0` |
| 401 | middleware JWT | token ausente o inválido |
| 403 | `INSTRUMENTO_SCOPE_UNRESOLVED` | no se puede resolver alcance autorizado |
| 404 | `INSTRUMENTO_NOT_FOUND` | instrumento inexistente o invisible |
| 404 | `INSTRUMENTO_SERIE_NOT_FOUND` | serie inexistente, ajena al instrumento o fuera del alcance |
| 500 | `INSTRUMENTO_SUBSERIES_LIST_FAILED` | error técnico sanitizado |

El error no debe revelar si una serie o instrumento fuera del alcance existe. Incluir `requestId`, `Code`, `Field`, `UserMessage` y `meta.Status`. Aplicar `Sanitizacion` según el patrón institucional. No exponer SQL, rutas, stack traces, tokens, credenciales ni connection strings. No ex.Message crudo hacia frontend; usar exclusivamente `UserMessage` sanitizado.

## Repository Y Acceso A Datos

Extender el repositorio existente de instrumentos archivísticos salvo que la arquitectura real justifique una separación ya usada por el módulo.

Requisitos:

- `DapperCrudEngine`.
- `QueryOptions`.
- `DefaultAlias` obtenido del backend.
- Filtros parametrizados por instrumento y serie.
- Restricción por áreas autorizadas cuando aplique.
- Orden estable por consecutivo/código y luego ID.
- Sin Entity Framework.
- Sin SQL concatenado.
- Sin acceso directo desde controller.

Verificar las columnas contra el proveedor y esquema reales. Existe evidencia documental de:

```text
subseries_documentales.Id_SubSeries
subseries_documentales.Series_Documentales_Id_Series
subseries_documentales.Nombre_Subserie
subseries_documentales.Consecutivo_Subserie
subseries_documentales.Estado_SubSerie
subseries_documentales.Estado_Publico_Sub_Serie
subseries_documentales.Codigo_Arbitrario
subseries_documentales.Ra_registro_instrumento_archivistico_id_instrumento
```

No copiar nombres alternativos observados en código sin verificar si son alias compatibles o deuda existente.

## Inyección De Dependencias

Reutilizar y extender:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs
```

La ubicación corresponde a la plantilla canónica `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`. En `Program.cs` sólo se permite la llamada modular de alto nivel `builder.Services.Add<Modulo>(builder.Configuration)` materializada con el nombre real del módulo.

Si se extienden interfaces y clases ya registradas, no crear registros ni servicios paralelos innecesarios. `Program.cs` debe conservar únicamente la llamada modular de alto nivel.

## Compatibilidad Con Creación Y Edición

No cambiar estas reglas vigentes:

| Campo | Contrato |
|---|---|
| `idSerie` | obligatorio, entero positivo |
| `idSubSerie` | opcional/anulable; si se informa debe ser positivo y pertenecer a la serie |
| `idFondo` | opcional/anulable |
| `idResponsable` | opcional/anulable |
| `idUnidadConservacion` | anulable, pero requerida cuando el tipo de expediente así lo configure |

El frontend debe poder realizar:

```text
seleccionar instrumento
  -> cargar series
     -> seleccionar serie
        -> cargar subseries
           -> seleccionar subserie opcional
              -> previsualizar retención
                 -> POST/PUT recalcula retención de forma autoritativa
```

No agregar fechas de retención al request de creación o edición. No confiar en cálculos hechos por el frontend.

## Pruebas Obligatorias

### Unitarias Y Focales

1. `idInstrumento <= 0` produce `400` y código estable.
2. `idSerie <= 0` produce `400` y código estable.
3. Sin JWT produce `401`.
4. Manager consulta subseries de una serie válida.
5. Usuario restringido consulta únicamente una serie dentro de sus áreas autorizadas.
6. Usuario restringido no puede enumerar instrumento o serie externos; recibe `404`.
7. Serie que no pertenece al instrumento produce `404`.
8. Serie válida sin subseries produce `200` con `data: []`.
9. Estados público/activo se mapean según la regla legacy verificada.
10. Fallo de repository produce `500 INSTRUMENTO_SUBSERIES_LIST_FAILED` sanitizado.
11. El contrato serializado contiene únicamente los campos públicos aprobados.
12. `edit-model` devuelve `idResponsable` cuando puede resolverse inequívocamente.
13. Responsable ambiguo o no resoluble no genera un ID inventado.
14. Ciclos y retención rechazan instrumentos fuera del alcance según la política acordada.
15. La búsqueda de responsables cumple exactamente el alcance documentado.
16. DI resuelve controller, service, policy y repository.
17. Swagger/OpenAPI contiene la nueva ruta y esquemas.

### Contrato Y E2E Real

Antes de crear o modificar el escenario, ejecutar `Tools/e2e-agent` con `e2e:inventory` y registrar la evidencia de exploración E2E y la decisión adoptada.

Crear prueba E2E real que:

- autentique manager y usuario restringido;
- descubra IDs reales, sin hardcodear datos del ambiente;
- consulte instrumento, serie y subseries;
- compare respuesta con la base real;
- pruebe serie sin resultados cuando exista un caso válido;
- pruebe relaciones inválidas y fuera de alcance;
- no persista credenciales ni datos personales;
- deje evidencia sanitizada.

Comandos mínimos:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoSubSerie|ExpedienteEditModel"
```

Si el nombre o ubicación real de las pruebas difiere, usar el proyecto existente correcto y documentar el comando exacto ejecutado. No simular E2E con mocks.

## Observabilidad

Registrar de forma estructurada:

```text
requestId
usuarioId
idInstrumento
idSerie
operation
stage
durationMs
resultCount
errorCode
metaStatus
httpStatus
```

No registrar nombres de responsables, identificaciones, tokens, passwords, connection strings, SQL sensible ni contenido documental.

## Documentación Técnica Obligatoria

Ubicar documentación existente y actualizarla; si no se encuentra la ruta canónica aplicable, solicitarla al usuario antes de crear documentación paralela.

La plantilla institucional es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/` (o su variante con subcomponente); para este cambio se materializa como:

Crear o actualizar:

```text
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-subseries/
```

Contenido mínimo:

```text
01-Resumen.md
02-Modelo-De-Requerimientos.md
02-Cambios-Tecnicos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

`04-Funciones.md` debe documentar cada función con sus parámetros, retorno y errores posibles.

Actualizar también la documentación existente de:

```text
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/
Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/
Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/
```

Eliminar la ambigüedad documental que afirma que existen endpoints de series y subseries cuando solo estaba implementado el primero. Documentar método, ruta, parámetros, esquema, errores, autorización, alcance y ejemplos reales sanitizados.

## Restricciones Críticas

- No crear `/api/trd/*` como API paralela.
- No aceptar `areaId` como autoridad del frontend.
- No confiar únicamente en `idSerie` sin validar instrumento y alcance.
- No incluir subseries masivas en `create-model` ni `edit-model`.
- No mezclar listado de subseries con tipologías documentales.
- No exponer tiempos de retención en el DTO de catálogo.
- No cambiar `idSubSerie` de anulable a obligatorio.
- No fabricar `idResponsable` mediante coincidencia insegura por nombre.
- No consumir ASMX legacy ni usar Session legacy.
- No acceder a repositories desde controller.
- No concatenar SQL.
- No crear arquitectura paralela si las interfaces existentes pueden extenderse limpiamente.
- No cerrar el cambio sin pruebas de alcance y evidencia de contrato.

## Criterios De Aceptación

- Existe y aparece en Swagger `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries`.
- El frontend puede cargar subseries después de seleccionar una serie sin enviar `areaId`, alias ni scope.
- La respuesta usa `AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>`.
- La relación instrumento-serie-subserie y el alcance se validan en backend.
- Serie válida sin subseries devuelve `200` con arreglo vacío.
- Un recurso invisible no puede enumerarse.
- `edit-model` entrega `idResponsable` cuando existe una resolución segura y documenta el caso no resoluble.
- Ciclos, retención y responsables tienen reglas de alcance explícitas, verificadas y probadas.
- Se preserva la nulabilidad vigente de creación y edición.
- Controller, service y repository respetan la arquitectura existente.
- Errores y logs están sanitizados y contienen `requestId`.
- Build, pruebas focales, pruebas de contrato, DI y E2E real pasan o dejan un bloqueo formal verificable.
- La documentación frontend coincide con el código final.

## Entregable Final

El cierre debe reportar:

1. Archivos modificados por repositorio/proyecto.
2. Ruta y contrato final del endpoint.
3. DTO, service, repository y policy reutilizados o creados.
4. Decisión verificada sobre estados y código de subserie.
5. Resultado de la corrección de `idResponsable`.
6. Reglas finales de alcance para ciclos, retención y responsables.
7. Códigos HTTP y funcionales implementados.
8. Comandos exactos de build y pruebas con resultados.
9. Evidencia E2E real o justificación formal del bloqueo.
10. Documentación creada y actualizada.
11. Riesgos residuales.
