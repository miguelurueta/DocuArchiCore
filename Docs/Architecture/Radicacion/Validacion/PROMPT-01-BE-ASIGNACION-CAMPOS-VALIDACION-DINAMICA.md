# PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA

Ruta absoluta de este prompt:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\Validacion\PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md
```

## Objetivo

Implementar en backend el equivalente moderno de la asignacion legacy de campos de validacion dinamica para radicacion.

Cuando un campo de la plantilla tenga validacion activa (`ID_SCRIPT > 0`) y el usuario seleccione un registro, el backend debe resolver la relacion fuente/destino, consultar los valores fuente y retornar los campos destino de radicacion con sus valores.

## Rol Esperado

Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en:

- ASP.NET Core Web API.
- Arquitectura por capas `Controller -> Service -> Repository -> DTO`.
- DapperCrudEngine, QueryOptions y repositorios existentes del proyecto.
- Migracion quirurgica de reglas legacy VB.NET.
- Contratos compatibles con frontend React.
- Pruebas unitarias, focales, contrato y E2E reales.

## Contexto Tecnico Actual

Archivos existentes a revisar antes de implementar:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/PlantillaValidacionL.cs
MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaScriptActividadesR.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/IPlantillaValidacionR.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/RelacionScriptPlantillaR.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
MiApp.Models/Models/Radicacion/PlantillaRadicado/RaScriptActividades.cs
```

Piezas existentes confirmadas:

- `RaScriptActividadesR.ListaCamposValidacionPlantilla` consulta `ra_script_actividades`.
- `validacion_plantilla` contiene `ID_SCRIPT`, `TIPO_SCRIPT`, `ESTADO_ESCRIPT`.
- `asignacion_plantilla_validacion` ya modela fuente/destino.
- `CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr` consulta `relacion_script_plantilla` y `campos_plantilla_validacion`.
- `IPlantillaValidacionR.SolictaDatosFuenteDestinoPlantillaValidacionRemitennte` ya es candidato para consultar valores fuente.

## Decisiones Obligatorias De Implementacion

Para evitar ambiguedad en el ticket, este prompt fija las siguientes decisiones:

1. Crear o exponer el endpoint:

```http
POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos
```

2. Extender la metadata de estructura de plantilla para marcar campos destino de validacion dinamica. No crear endpoint de metadata separado salvo bloqueo tecnico demostrado.

3. Reutilizar repositorios/metodos existentes antes de crear repositorio nuevo:

```text
RaScriptActividadesR.ListaCamposValidacionPlantilla
RaScriptActividadesR.SolicitaEstructuraScripValidacion
CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr
IPlantillaValidacionR.AsignaTipoValidacionCampos
IPlantillaValidacionR.SolictaDatosFuenteDestinoPlantillaValidacionRemitennte
RelacionScriptPlantillaR
```

4. Crear repositorio nuevo solo si se demuestra que los existentes no permiten consultar una de estas piezas:

```text
relacion fuente/destino;
datos fuente por registro seleccionado;
tipo y longitud del campo destino en detalle_plantilla_radicado.
```

5. Resolver tipo y longitud de cada campo destino desde `detalle_plantilla_radicado`, no desde constantes ni configuracion hardcodeada.

6. Todo campo destino retornado debe salir con:

```json
{
  "soloLectura": true,
  "origen": "VALIDACION_DINAMICA"
}
```

7. La metadata aditiva de plantilla debe permitir que React inactive los campos destino desde el montaje del formulario.

8. La API de asignacion no debe modificar el endpoint de autocomplete ni depender de textos visibles.

## Evidencia Legacy A Preservar

Ruta raiz obligatoria del repo legacy viejo a migrar:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Referencias legacy de lectura obligatoria antes de implementar:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_script_actividades.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_detalle_plantilla_radicado.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
```

Funciones legacy:

```text
Class_ra_script_actividades.lista_campos_Validacion_plantilla
Class_ra_detalle_plantilla_radicado.Retorna_Tipo_Campo_Plantilla_Radicacion
Class_plantilla_validacion.Asigna_datos_validacion_campos_radicacion
Class_plantilla_validacion.Lista_Campos_fuente_destino_validacion_dinamica_externa
Class_plantilla_validacion.Asigna_Datos_Fuente_Destino_Plantilla_Validacion
ClassRadicador.Asigna_datos_validacion_interface_radicacion
```

Puntos quirurgicos del legacy a comparar:

```text
Class_ra_script_actividades.vb
- consulta tabla ra_script_actividades con Estado_Script = 1.
- retorna NOMBRE_CAMPO, TIPO_SCRIPT, COMBINACION_TECLA, Valor_Script, Estado_Script, PLATAFORMA_SCRIPT, Id_Script.

Class_ra_detalle_plantilla_radicado.vb
- inyecta ID_SCRIPT, TIPO_SCRIPT, ESTADO_ESCRIPT y demas metadata en Campos_Plantilla.
- resuelve tipo de campo destino en detalle_plantilla_radicado.

Class_plantilla_validacion.vb
- resuelve plantilla de validacion.
- lista relacion fuente/destino.
- consulta valores fuente por registro seleccionado.
- asigna valores destino respetando tipo/longitud.

ClassRadicador.vb
- aplica valores directamente sobre controles UI legacy.
- contiene regla especial de mapeo DESTINATARIO_COR hacia REMITENTE_COR que debe revisarse contra metadata moderna.
```

Regla legacy:

1. El campo de radicacion llega marcado con `ID_SCRIPT`, `TIPO_SCRIPT`, `ESTADO_ESCRIPT`.
2. Con `idScript` se identifica la plantilla de validacion.
3. Con el registro seleccionado se consultan datos fuente.
4. Se resuelve la matriz fuente/destino.
5. Se asignan valores a campos destino de la plantilla de radicacion.
6. Se debe respetar longitud/tipo del campo destino.

## Endpoint Propuesto

Crear endpoint REST bajo controller existente o controller de componente PlantillaValidacion, sin crear arquitectura paralela.

Ruta recomendada:

```http
POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos
```

Wrapper obligatorio:

```text
AppResponses<AsignacionCamposValidacionDinamicaResponseDto>
```

## Request

```json
{
  "idScript": 12,
  "campoRadicacion": "Destinatario_Cor",
  "idPlantillaRadicacion": 5,
  "idRegistroValidacion": "12345"
}
```

DTO sugerido:

```csharp
public sealed class AsignacionCamposValidacionDinamicaRequestDto
{
    public int IdScript { get; set; }
    public string CampoRadicacion { get; set; } = string.Empty;
    public int IdPlantillaRadicacion { get; set; }
    public string IdRegistroValidacion { get; set; } = string.Empty;
}
```

## Response

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 12,
    "campoRadicacion": "Destinatario_Cor",
    "campos": [
      {
        "nombreCampo": "IDENTIFICACION_REMITENTE",
        "tipoCampo": "VARCHAR",
        "valor": "40445487",
        "soloLectura": true,
        "origen": "VALIDACION_DINAMICA"
      }
    ]
  },
  "errors": []
}
```

DTOs sugeridos:

```csharp
public sealed class AsignacionCamposValidacionDinamicaResponseDto
{
    public int IdScript { get; set; }
    public string CampoRadicacion { get; set; } = string.Empty;
    public List<CampoAsignadoValidacionDinamicaDto> Campos { get; set; } = new();
}

public sealed class CampoAsignadoValidacionDinamicaDto
{
    public string NombreCampo { get; set; } = string.Empty;
    public string TipoCampo { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
    public bool SoloLectura { get; set; } = true;
    public string Origen { get; set; } = "VALIDACION_DINAMICA";
}
```

## Metadata Para Frontend

Agregar metadata aditiva en la respuesta de estructura de plantilla para que React pueda inactivar los campos destino al montar el formulario.

Contrato obligatorio recomendado:

```json
{
  "name_campo": "IDENTIFICACION_REMITENTE",
  "disable_campo": 1,
  "validacionDinamicaDestino": true,
  "validacionDinamicaOrigen": "Destinatario_Cor",
  "idScriptOrigen": 12
}
```

Esta metadata debe derivarse de la relacion fuente/destino configurada para el `idScript`, no de listas hardcodeadas.

Solo si extender la estructura de plantilla genera una regresion demostrada, crear endpoint de metadata alterno:

```http
GET /api/PlantillaRadicado/validacion-dinamica/{idPlantillaRadicacion}/campos-destino
```

Response:

```json
{
  "success": true,
  "data": {
    "camposDestino": [
      {
        "nombreCampo": "IDENTIFICACION_REMITENTE",
        "campoOrigen": "Destinatario_Cor",
        "idScript": 12,
        "soloLectura": true
      }
    ]
  }
}
```

## Reglas Funcionales

- Validar `IdScript > 0`.
- Validar `CampoRadicacion` no vacio.
- Validar `IdPlantillaRadicacion > 0`.
- Validar `IdRegistroValidacion` no vacio.
- Validar claim `defaulalias`.
- Validar que `IdScript` exista y este activo en `ra_script_actividades`.
- Validar que `CampoRadicacion` corresponda al script activo.
- Validar que los campos destino pertenezcan a la plantilla de radicacion.
- Retornar lista vacia si la validacion no tiene campos destino configurados.
- Truncar o normalizar valores segun longitud/tipo del campo destino.
- No exponer stack traces ni SQL sensible.

## Regla Especial Legacy

Revisar quirurgicamente si la regla legacy sigue aplicando:

```text
RE_DESTINATARIO_COR-DESTINATARIO_COR-VARCHAR
=> RE_REMITENTE_COR-REMITENTE_COR-VARCHAR
```

No implementarla de forma hardcodeada sin confirmar contra metadata moderna.

Si la metadata actual representa esa relacion, usar la metadata.

Si no existe metadata y el negocio exige paridad exacta, implementar la excepcion en service con prueba dedicada y documentacion explicita.

## Ubicacion Esperada

## Rutas Canonicas Esperadas

Este prompt debe usar arquitectura existente. No crear arquitectura paralela.

Rutas canonicas por proyecto:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Nombre>Controller.cs
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
DocuArchi.Api/Infrastructure/DependencyInjection/
DocuArchiCore/tests/
Tools/e2e-agent/
```

Rutas fisicas canonicas esperadas:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaDtos.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/
DocuArchi.Api/Infrastructure/DependencyInjection/
```

No crear carpetas paralelas fuera del dominio `Radicacion/PlantillaValidacion`.

## Contrato Del Controller

El endpoint debe quedar en controller canonico existente o en controller del mismo componente, con ruta fisica canonica:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
```

Si se demuestra que el controller existente queda sobrecargado, crear controller bajo:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaValidacionController.cs
```

Contrato obligatorio:

- usar `[ApiController]`;
- usar `[Authorize]`;
- retornar `ActionResult<AppResponses<AsignacionCamposValidacionDinamicaResponseDto>>`;
- validar claim `defaulalias`;
- resolver `requestId` desde `HttpContext.TraceIdentifier` o mecanismo estandar del proyecto;
- no contener SQL;
- no acceder directamente a repositories;
- delegar a service/use case;
- documentar request, response y codigos HTTP en Swagger/OpenAPI;
- no cambiar rutas existentes de autocomplete.

Codigos HTTP esperados:

- `200 OK` para asignacion exitosa o lista vacia funcional;
- `400 BadRequest` para validaciones funcionales;
- `401/403` segun politica de autenticacion/autorizacion existente;
- `500 InternalServerError` solo para errores inesperados sanitizados.

## Repository

Usar repositorios existentes cuando sea posible:

```text
RaScriptActividadesR
CamposPlantillaValidacionR
IPlantillaValidacionR
RelacionScriptPlantillaR
```

Crear repositorio nuevo solo si no existe manera limpia de consultar, con evidencia en pruebas o en notas tecnicas:

- relacion fuente/destino;
- datos fuente por registro seleccionado;
- tipo/longitud del campo destino en `detalle_plantilla_radicado`.

### Fuente De Tipo Y Longitud

Para cada campo destino se debe resolver:

```text
detalle_plantilla_radicado.Campo_Plantilla
detalle_plantilla_radicado.Tipo_Campo
detalle_plantilla_radicado.tam_campo
```

Filtro esperado:

```text
System_Plantilla_Radicado_id_Plantilla = IdPlantillaRadicacion
Campo_Plantilla = NombreCampoDestino
```

Uso obligatorio:

- `VARCHAR` o texto: truncar a `tam_campo` si `tam_campo > 0`.
- `INT`: validar entero y truncar/controlar segun regla existente del proyecto.
- `DATE`/`DATETIME`: normalizar fecha sin romper formato esperado por frontend.
- Tipo desconocido: retornar error funcional o aplicar regla legacy documentada, no fallar con excepcion no controlada.

Esta regla debe cubrir el mismo problema de consistencia entre formulario y validacion ya observado en campos fijos como `Solicitante`, `Anexo` y `Asunto`.

Todo acceso a datos debe usar:

- `DapperCrudEngine`;
- `QueryOptions`;
- parametros;
- whitelist de campos si se construyen columnas dinamicas.

Prohibiciones:

- SQL concatenado: prohibido;
- SQL interpolado con nombres de campo sin whitelist: prohibido;
- repository llamado directo desde controller;
- consumir ASMX legacy;
- usar Session legacy.

## Pruebas Obligatorias

Agregar pruebas focales en el proyecto de tests existente o crear proyecto focal si no existe cobertura para PlantillaValidacion.

Casos minimos:

1. `IdScript <= 0` retorna validacion funcional.
2. `CampoRadicacion` vacio retorna validacion funcional.
3. `IdPlantillaRadicacion <= 0` retorna validacion funcional.
4. `IdRegistroValidacion` vacio retorna validacion funcional.
5. Falta claim `defaulalias` retorna error controlado.
6. Script inexistente o inactivo retorna error funcional.
7. Campo no pertenece al script retorna error funcional.
8. Campos destino configurados retornan `SoloLectura = true`.
9. Valores se asignan por nombre de campo destino.
10. Valores respetan tipo y longitud del campo destino.
11. Sin campos destino retorna `success = true` con lista vacia.
12. Error repository no expone SQL ni stack trace.
13. Controller retorna `AppResponses<AsignacionCamposValidacionDinamicaResponseDto>`.

Build minimo:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

E2E obligatorio si se implementa API nueva o se modifica flujo completo:

```text
Tools/e2e-agent/
```

Debe ejecutarse prueba E2E real para:

- llamada directa a `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`;
- carga de plantilla con campos destino marcados como solo lectura;
- seleccion desde frontend React cuando el flujo FE este disponible;
- registro de radicacion con valores asignados.

Si no se puede ejecutar E2E por falta de datos, ambiente o frontend no disponible, dejar justificacion formal en `05-Pruebas.md` con:

- bloqueo exacto;
- dato faltante;
- comando intentado;
- evidencia del fallo;
- plan de desbloqueo.

## Documentacion Tecnica

Crear documentacion tecnica en:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Validacion/Core/Asignacion-Campos-Validacion-Dinamica/
```

Archivos obligatorios:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Paridad-Legacy.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Validacion/Core/Asignacion-Campos-Validacion-Dinamica/
```

Documentar funciones, parametros, retorno y errores para:

- endpoint/controller de asignacion dinamica;
- interfaz de service;
- implementacion de service;
- metodos de repository reutilizados;
- repository nuevo si se crea por brecha demostrada;
- DTOs request/response;
- mapper o normalizador de valores si se crea;
- extension de metadata de plantilla.

Cada funcion documentada debe incluir:

```text
nombre;
responsabilidad;
parametros;
retorno;
errores funcionales;
errores tecnicos sanitizados;
dependencias;
observabilidad.
```

## Patron De Errores

Como es una API critica para radicacion, debe usar el patron de errores enterprise del proyecto cuando exista:

- `ErrorCatalog`;
- `ErrorDescriptor`;
- `ErrorResponseFactory`;
- sanitizacion de mensajes tecnicos;
- `requestId` en errores o metadata;
- `UserMessage` en errores o metadata;
- `Code` o `errorCode` en errores o metadata;
- `metaStatus` consistente con el resultado.

Codigos funcionales minimos sugeridos:

```text
VALIDACION_DINAMICA_REQUEST_INVALID
VALIDACION_DINAMICA_CLAIM_REQUIRED
VALIDACION_DINAMICA_SCRIPT_NOT_FOUND
VALIDACION_DINAMICA_SCRIPT_INACTIVE
VALIDACION_DINAMICA_FIELD_NOT_ALLOWED
VALIDACION_DINAMICA_DESTINATION_NOT_FOUND
VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND
VALIDACION_DINAMICA_REPOSITORY_ERROR
VALIDACION_DINAMICA_UNEXPECTED
```

No exponer:

- `ex.Message` tecnico al usuario final;
- stack trace;
- SQL;
- parametros sensibles;
- connection strings.

## Observabilidad Y Logs

Agregar observabilidad controlada con:

- `requestId`;
- `usuarioId` si esta disponible por claims;
- `durationMs`;
- `errorCode`;
- `metaStatus`;
- fase o `stage` del flujo: validacion request, consulta script, resolucion relacion, consulta valores, normalizacion destino.

Logs permitidos:

- inicio/fin de operacion;
- identificadores tecnicos no sensibles;
- conteo de campos destino;
- codigos de error funcionales.

Prohibido registrar:

- tokens;
- passwords;
- connection strings;
- contenido documental;
- valores completos de campos con datos personales;
- SQL sensible;
- stack traces completos en respuesta.

## Criterios De Aceptacion

- Existe API REST para asignar campos de validacion dinamica.
- La API usa claims para `defaulalias`.
- La API retorna `AppResponses<T>`.
- Controller no contiene SQL ni acceso directo a repositorios.
- Service concentra la regla legacy migrada.
- Repository usa `DapperCrudEngine`/`QueryOptions` o repositorios existentes.
- Se retorna `SoloLectura = true` para campos destino.
- Se documenta como React debe inactivar campos destino.
- No se rompe `autoCompleteTercero`.
- No se rompe `solicitaAutoCompleteDestinatarioRestriccion`.
- Pruebas focales pasan.

## RESTRICCIONES CRITICAS

- No crear controller fuera de rutas canonicas.
- No crear service/repository paralelo si existe componente reutilizable.
- No acceder a repositories desde controller.
- No poner SQL en controller.
- SQL concatenado: prohibido.
- SQL interpolado con datos del usuario: prohibido.
- No usar nombres de columnas dinamicas sin whitelist.
- No consumir ASMX legacy.
- No usar Session legacy.
- No aceptar `defaultDbAlias` desde frontend.
- No mezclar esta API con endpoints de autocomplete.
- No romper `autoCompleteTercero`.
- No romper `solicitaAutoCompleteDestinatarioRestriccion`.
- No cambiar contrato existente de estructura de plantilla salvo metadata aditiva compatible.
- No hardcodear campos destino salvo excepcion legacy documentada, probada y aprobada.
- No resolver tipo/longitud desde constantes; usar `detalle_plantilla_radicado`.
- No permitir que campos destino queden editables si son resultado de validacion dinamica.
- No exponer stack traces, SQL, tokens, passwords, connection strings ni contenido documental.
- No omitir Swagger/OpenAPI si se crea endpoint nuevo.
- No omitir `AppResponses<T>`.
- No omitir pruebas E2E reales o justificacion formal.

## No Hacer

- No mezclar la asignacion dentro del endpoint de autocomplete.
- No parsear textos visibles como `"NOMBRE ((CARGO))"` para obtener datos.
- No hardcodear campos destino salvo excepcion legacy documentada y probada.
- No crear arquitectura paralela.
- No consumir ASMX.
- No usar Session.
- No aceptar `defaultDbAlias` desde frontend.
- No exponer stack traces ni SQL sensible.

## ENTREGABLE FINAL

El cierre debe incluir:

- archivos modificados por proyecto;
- endpoint implementado y ruta final;
- confirmacion de `[ApiController]`, `[Authorize]` y `AppResponses<T>`;
- confirmacion de Swagger/OpenAPI actualizado;
- descripcion de repositories reutilizados;
- justificacion si se crea repository nuevo;
- confirmacion de metadata aditiva para campos destino;
- evidencia de resolucion de tipo/longitud desde `detalle_plantilla_radicado`;
- pruebas unitarias/focales/contrato ejecutadas y resultado;
- build ejecutado y resultado;
- E2E en `Tools/e2e-agent` ejecutado o justificacion formal;
- documentacion tecnica creada en `Docs/Radicacion/Validacion/Core/Asignacion-Campos-Validacion-Dinamica/`;
- riesgos residuales.
