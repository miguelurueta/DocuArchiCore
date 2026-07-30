# PROMPT ARQUITECTONICO - Backend Terceros/Remitentes
# BE-13 - Bloquear eliminacion de tercero usado como remitente en radicacion

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa una actualizacion critica sobre la API de eliminacion de terceros/remitentes respetando Controller -> Service -> Repository, `AppResponses<T>`, seguridad por claims/permisos, `DapperCrudEngine`, `QueryOptions`, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion de errores, Swagger/OpenAPI, pruebas y documentacion enterprise.

## RESTRICCIONES CRITICAS

- No SQL en controller.
- No acceso directo a repositories desde controller.
- No usar `DapperCrudEngine` desde controller.
- El controller debe delegar exclusivamente al service/use case.
- No copiar ciegamente la condicion legacy `remit_dest_interno_id_remit_dest_int = idTercero` como unica restriccion para remitente externo.
- No permitir eliminar un tercero/remitente externo que exista en una tabla dinamica de radicacion por `Destinatario_Externo_id_Dest_Ext`.
- No eliminar por texto visible, nombre, correo, identificacion, valor de display ni valor del TomSelect.
- No consumir ASMX.
- No mover reglas de relacion/radicacion al frontend.
- No hardcodear nombres productivos de plantillas dinamicas.
- No exponer SQL, connection strings, rutas fisicas, tokens, claims completos, stack traces ni excepciones crudas en `message`, `errors`, `meta` o logs.
- Prohibido retornar `ex.Message` crudo hacia frontend.
- Prohibido registrar passwords, tokens, contenido documental, SQL sensible, parametros sensibles o documentos adjuntos en logs.
- Todo error funcional o tecnico debe pasar por ErrorCatalog, ErrorDescriptor y ErrorResponseFactory.
- Todo error debe incluir `Code`, `UserMessage`, `requestId` y metadata con `metaStatus` cuando aplique.
- Cualquier cambio de DI debe mantenerse en extension methods modulares; no agregar registros directos en `Program.cs`.

## PROBLEMA FUNCIONAL

Se detecto que el sistema permite eliminar un tercero/remitente despues de haber radicado un tramite seleccionando ese remitente.

Regla de negocio esperada:

```text
Una vez un tercero/remitente externo queda usado en una radicacion, no se puede eliminar.
```

El bug ocurre porque el API moderno valida referencias en las plantillas de radicacion usando una columna de destinatario interno:

```text
remit_dest_interno_id_remit_dest_int
```

Pero el flujo de radicacion entrante guarda el tercero/remitente externo en:

```text
Destinatario_Externo_id_Dest_Ext
```

Por tanto, la validacion actual no encuentra la radicacion y permite eliminar el registro de la plantilla de validacion.

## CONTEXTO DE EXPLORACION LEGACY

Repo legacy revisado:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net
```

Servicio legacy de eliminacion:

```text
webservice\WebService_plantilla_validacion.asmx.vb
Service_delete_tercero_plantilla_validacion_simplificada
```

Implementacion legacy principal:

```text
radicador\Class_plantilla_validacion.vb
Function Delete_tercero_pantilla_validacion
```

Restricciones legacy observadas antes de eliminar:

- Verifica guias de envio mediante `ClassRaEnvioCorrespondencia.Verifica_existencia_destina_ext_guia`.
- Obtiene plantillas de radicacion relacionadas desde `ra_script_actividades`.
- Consulta registros relacionados en plantillas dinamicas de radicacion.
- Consulta `ra_relacion_pla_validacion_pla_radicacion`.
- Solo al final ejecuta `delete from {plantilla_validacion} where {primaryKey}=id`.

Evidencia legacy relevante:

```text
radicador\Class_plantilla_validacion.vb:875
radicador\Class_plantilla_validacion.vb:903
radicador\Class_plantilla_validacion.vb:918
radicador\Class_plantilla_validacion.vb:925
radicador\Class_plantilla_validacion.vb:974
radicador\Class_plantilla_validacion.vb:983
```

El legacy tambien tiene una validacion sospechosa en:

```text
radicador\ClassRadicador.vb:3500
radicador\ClassRadicador.vb:3515
radicador\ClassRadicador.vb:3517
```

Alli consulta:

```text
{plantilla}.remit_dest_interno_id_remit_dest_int = idTercero
```

No copiar esta condicion como unica fuente de verdad para remitente externo. La exploracion confirma que el radicado guarda el tercero externo en:

```text
radicador\ClassRadicador.vb:1423
Destinatario_Externo_id_Dest_Ext
```

Tambien se guarda `codigo_dest_externo` en `ra_respuesta_radicado` cuando aplica tramite con respuesta.

## CONTEXTO API MODERNO

Endpoint actual:

```text
DELETE /api/PlantillaRadicado/terceros/{idRegistro}
```

Archivos actuales impactados:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs
MiApp.Services/Service/Radicacion/Tramite/CamposRadicacionRequestMap.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs
```

Ruta fisica canonica del controller:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\PlantillaRadicado\TercerosPlantillaValidacionController.cs
```

Rutas fisicas canonicas de service/repository:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\PlantillaValidacion\TercerosPlantillaValidacionService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaValidacion\TercerosPlantillaValidacionRepository.cs
```

## RUTAS OBLIGATORIAS CANONICAS

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/BE-13-bloqueo-eliminar-tercero-radicado/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-000-bloqueo-eliminar-tercero-radicado/
```

Como este cambio es un FIX/actualizacion, antes de crear documentacion nueva se debe ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra.

Ruta fisica canonica del controller:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/
```

Archivo controller esperado:

```text
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
```

Ruta canonica de DI modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Para este modulo debe usarse o mantenerse:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration);
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration);
```

No agregar `AddScoped`, `AddTransient`, `AddSingleton` ni `AddHostedService` directos en `Program.cs`.

Flujo moderno de registro confirmado:

```text
MiApp.Services/Service/Radicacion/Tramite/CamposRadicacionRequestMap.cs
Destinatario_Externo_id_Dest_Ext <- request.Remitente.id_Dest_Ext
Remit_Dest_Interno_id_Remit_Dest_Int <- request.Destinatario.id_Remit_Dest_Int
```

```text
MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs
AddColumn("Destinatario_Externo_id_Dest_Ext", values.DestinatarioExternoId)
AddColumn("Remit_Dest_Interno_id_Remit_Dest_Int", values.RemitDestInternoId)
```

Validacion moderna actual que debe corregirse:

```text
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
SolicitaPlantillasRadicacionConReferenciaAsync
```

Actualmente revisa:

```text
remit_dest_interno_id_remit_dest_int = idRegistro
```

Esa condicion es insuficiente para este caso y no debe considerarse la validacion principal de tercero/remitente externo.

Para tercero/remitente externo, la validacion obligatoria y bloqueante debe ser:

```text
Destinatario_Externo_id_Dest_Ext = idRegistro
```

La columna `remit_dest_interno_id_remit_dest_int` solo puede mantenerse como validacion adicional de compatibilidad para flujos historicos o casos internos, pero nunca debe reemplazar ni condicionar la busqueda obligatoria por `Destinatario_Externo_id_Dest_Ext`.

## OBJETIVO

Actualizar la API de eliminacion de tercero/remitente para bloquear la eliminacion cuando el tercero externo este registrado o relacionado en una radicacion ya creada.

Endpoint impactado:

```text
DELETE /api/PlantillaRadicado/terceros/{idRegistro}
```

La correccion debe mantener el contrato existente y agregar una restriccion efectiva sobre las tablas dinamicas de radicacion asociadas al `idScript`.

## CONTRATO CONTROLLER OBLIGATORIO

El controller impactado debe conservar obligatoriamente:

- `[ApiController]`.
- `[Authorize]`.
- Ruta fisica canonica `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`.
- `ActionResult<AppResponses<TerceroOperacionResponseDto>>`.
- claim `defaulalias`.
- permiso `DocuArchiRAClaims.TerceroEliminar`.
- `requestId` desde `HttpContext.TraceIdentifier`.
- Delegacion exclusiva a `ITercerosPlantillaValidacionService`.
- Swagger/OpenAPI con request, response, codigos HTTP y wrapper `AppResponses<T>`.

El controller debe prohibir SQL, acceso directo a repositories, uso directo de `DapperCrudEngine`, normalizacion, lectura de tablas dinamicas y cualquier logica de negocio. La unica frontera valida es:

```text
Controller -> Service/use case -> Repository
```

## CONTRATO DE ERRORES API

Todo error devuelto por la API debe estar envuelto en `AppResponses<T>` y debe incluir:

- `Code`.
- `UserMessage`.
- `requestId`.
- `metaStatus` o `meta.Status`.
- `errors` sanitizados cuando aplique.

Reglas obligatorias:

- `Code` debe existir en errores funcionales y tecnicos controlados.
- `UserMessage` debe existir y ser apto para frontend.
- No retornar `ex.Message` crudo hacia frontend.
- No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
- No retornar SQL, rutas fisicas internas, connection strings, tokens, claims completos, stack traces ni parametros sensibles.
- Los logs tecnicos pueden conservar detalle controlado, pero deben omitir passwords, tokens, contenido documental y SQL sensible.
- El contrato debe mantenerse en `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`.

## REGLAS FUNCIONALES OBLIGATORIAS

- No permitir eliminar si `idRegistro` aparece en cualquier plantilla de radicacion relacionada al `idScript`.
- Para tercero/remitente externo, buscar por `Destinatario_Externo_id_Dest_Ext`.
- Mantener la validacion existente de `ra_guia_interna.Destinatario_Ext`.
- Mantener la validacion existente de `ra_relacion_pla_validacion_pla_radicacion`.
- La busqueda por `remit_dest_interno_id_remit_dest_int` queda fuera del criterio principal de tercero externo; si se conserva, debe documentarse como compatibilidad defensiva para flujos historicos o internos.
- No eliminar por texto visible, nombre, correo, identificacion ni valor del TomSelect.
- No depender de nombres productivos de plantillas dinamicas.
- Resolver plantillas de radicacion desde `ra_script_actividades` por `Id_Script`.
- Validar existencia de columnas antes de consultar una tabla dinamica, si el helper/repositorio actual lo requiere para evitar error por columna inexistente.
- Usar consultas parametrizadas.
- No poner SQL en el controller.
- No acceder a repositories desde el controller.
- Mantener Controller -> Service -> Repository.
- Mantener `AppResponses<TerceroOperacionResponseDto>`.
- Mantener `rowTom` para que el frontend limpie el selector solo cuando la eliminacion realmente ocurra.

## TABLAS Y COLUMNAS QUE IMPIDEN ELIMINAR

La eliminacion debe bloquearse si existe referencia en:

```text
ra_guia_interna.Destinatario_Ext = idRegistro
```

```text
{plantilla_radicacion}.Destinatario_Externo_id_Dest_Ext = idRegistro
```

Mantener compatibilidad defensiva si aplica:

```text
{plantilla_radicacion}.remit_dest_interno_id_remit_dest_int = idRegistro
```

Esta compatibilidad no debe afectar el criterio principal: si existe `{plantilla_radicacion}.Destinatario_Externo_id_Dest_Ext = idRegistro`, la eliminacion debe bloquearse aunque `remit_dest_interno_id_remit_dest_int` este nulo, vacio o tenga otro valor.

Tabla puente existente:

```text
ra_relacion_pla_validacion_pla_radicacion.id_plantilla_validacion = idPlantillaValidacion
ra_relacion_pla_validacion_pla_radicacion.id_registro_plantilla_validacion = idRegistro
```

Tabla opcional de respuesta, si el flujo de eliminacion decide cubrir radicados con respuesta aunque no exista la tabla puente:

```text
ra_respuesta_radicado.codigo_dest_externo = idRegistro
```

Nota: `ra_respuesta_radicado.codigo_dest_externo` no reemplaza la validacion de la plantilla dinamica de radicacion. Es un respaldo adicional para tramites que generan respuesta.

## DISENO TECNICO ESPERADO

### Repository

Actualizar:

```text
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
```

Metodo principal a intervenir:

```csharp
SolicitaPlantillasRadicacionConReferenciaAsync(...)
```

Comportamiento esperado:

1. Obtener plantillas relacionadas desde `ra_script_actividades` usando `idScript`.
2. Para cada `NOMBRE_PLANTILLA`, consultar si existe al menos un registro con:

```text
Destinatario_Externo_id_Dest_Ext = idRegistro
```

3. Mantener, si se considera necesario por compatibilidad, una segunda consulta con:

```text
remit_dest_interno_id_remit_dest_int = idRegistro
```

4. La consulta de compatibilidad no puede ser requisito para bloquear por remitente externo. El bloqueo de remitente externo depende de `Destinatario_Externo_id_Dest_Ext`.
5. Retornar la lista de plantillas donde se encontro referencia.
6. No fallar toda la eliminacion por columnas ausentes si una plantilla no tiene una columna historica, siempre que el patron del repositorio permita distinguir columna inexistente de error tecnico real.

### Service

Mantener la secuencia:

```text
validar request
resolver script/formulario
resolver metadata y primary key
cargar registro actual
validar guias de envio
validar referencias en plantillas de radicacion
validar relacion validacion-radicacion
eliminar solo si no hay referencias
```

Si se encuentra referencia en plantillas de radicacion, retornar error funcional controlado con mensaje claro para frontend:

```text
No se puede eliminar el tercero/remitente porque ya esta relacionado con radicados.
```

El error debe incluir metadata con las plantillas relacionadas cuando sea seguro exponerlas.

### Controller

No cambiar la responsabilidad del controller. Debe conservar:

- `[ApiController]`.
- `[Authorize]`.
- validacion de claim `defaulalias`.
- validacion de permiso `DocuArchiRAClaims.TerceroEliminar`.
- `requestId` desde `HttpContext.TraceIdentifier`.
- delegacion al service.
- respuesta `ActionResult<AppResponses<TerceroOperacionResponseDto>>`.

## ERRORES FUNCIONALES

Agregar o reutilizar codigos existentes segun el catalogo actual.

Codigos esperados minimos:

```text
TERCEROS_ELIMINAR_VALIDATION
TERCEROS_ELIMINAR_FORBIDDEN
TERCEROS_ELIMINAR_NOT_FOUND
TERCEROS_ELIMINAR_DUPLICATED_PK
TERCEROS_ELIMINAR_RELATED_GUIDES
TERCEROS_ELIMINAR_RELATED_RADICACION
TERCEROS_ELIMINAR_RELATED_VALIDACION_RADICACION
TERCEROS_ELIMINAR_REPOSITORY_ERROR
TERCEROS_ELIMINAR_UNEXPECTED
```

El mensaje para `TERCEROS_ELIMINAR_RELATED_RADICACION` debe ser apto para usuario:

```text
No se puede eliminar el tercero/remitente porque ya esta relacionado con radicados.
```

No exponer SQL, rutas fisicas, connection strings, tokens ni excepciones crudas.

## OBSERVABILIDAD

Agregar o mantener logs y metadata controlada con:

- `requestId`.
- `usuarioId` si esta disponible.
- `durationMs`.
- `errorCode`.
- `metaStatus`.
- `stage` o fase funcional.
- `idScript`.
- `idRegistro`.

Prohibido registrar:

- passwords.
- tokens.
- connection strings.
- SQL sensible.
- contenido documental.
- archivos adjuntos.
- claims completos.
- datos personales no necesarios para diagnostico.

## PRUEBAS OBLIGATORIAS

Agregar o actualizar pruebas en el nivel que exista actualmente para terceros/remitentes.

Casos minimos:

1. Elimina tercero sin referencias:
   - no hay guias;
   - no hay radicados;
   - no hay relacion en `ra_relacion_pla_validacion_pla_radicacion`;
   - elimina correctamente y retorna `rowTom`.

2. Bloquea por guia:
   - existe `ra_guia_interna.Destinatario_Ext = idRegistro`;
   - no elimina.

3. Bloquea por plantilla dinamica de radicacion:
   - existe `{plantilla}.Destinatario_Externo_id_Dest_Ext = idRegistro`;
   - no elimina;
   - retorna `TERCEROS_ELIMINAR_RELATED_RADICACION`.

4. No depender solo de columna interna:
   - existe radicado con `Destinatario_Externo_id_Dest_Ext = idRegistro`;
   - `remit_dest_interno_id_remit_dest_int` esta vacio o con otro valor;
   - debe bloquear.

5. Compatibilidad interna si se mantiene:
   - existe `{plantilla}.remit_dest_interno_id_remit_dest_int = idRegistro`;
   - debe bloquear solo si esa validacion queda declarada como compatibilidad.

6. Bloquea por tabla puente:
   - existe `ra_relacion_pla_validacion_pla_radicacion` para `idPlantillaValidacion` e `idRegistro`;
   - no elimina.

7. Sanitizacion:
   - error tecnico del repository no expone SQL ni excepciones crudas.

8. Controller:
   - sin claim `defaulalias` retorna error controlado;
   - sin permiso `DocuArchiRAClaims.TerceroEliminar` retorna forbidden funcional;
   - no invoca repository directamente.

9. Prueba focal del bug reportado:
   - crear o simular radicacion seleccionando `request.Remitente.id_Dest_Ext = idRegistro`;
   - confirmar que la tabla dinamica queda con `Destinatario_Externo_id_Dest_Ext = idRegistro`;
   - intentar `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`;
   - debe bloquear con `TERCEROS_ELIMINAR_RELATED_RADICACION`.

## DOCUMENTACION TECNICA

Actualizar o crear documentacion tecnica bajo la ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\TercerosRemitentes\
```

Si existe una carpeta especifica para este BE-13, usarla. Si no existe, crear una estructura documentada para el cambio:

```text
Docs/Radicacion/TercerosRemitentes/Core/BE-13-bloqueo-eliminar-tercero-radicado/
```

Documentos esperados:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
```

Diagramas esperados:

```text
Diagramas/01-Casos-De-Uso.md con Mermaid o representacion renderizable.
Diagramas/02-Secuencia.md con Mermaid o representacion renderizable.
Diagramas/03-Estados.md con Mermaid o representacion renderizable.
Diagramas/04-Clases.md con Mermaid o representacion renderizable.
```

La documentacion debe incluir:

- problema funcional;
- causa raiz;
- tablas y columnas que bloquean eliminacion;
- endpoints impactados;
- contrato de request/response;
- contrato de errores con `Code`, `UserMessage`, `requestId` y `metaStatus`;
- funciones modificadas, parametros, retorno y errores;
- decisiones sobre compatibilidad con `remit_dest_interno_id_remit_dest_int`;
- pruebas ejecutadas y resultado;
- impacto esperado para frontend.

Para frontend, `06-Documento-Tecnico-Frontend.md` debe explicar que el selector solo debe retirar el tercero del TomSelect cuando la API retorne eliminacion exitosa. Si la API retorna `TERCEROS_ELIMINAR_RELATED_RADICACION`, el frontend debe mostrar `UserMessage` y conservar la opcion.

## CRITERIOS DE ACEPTACION

- Despues de radicar seleccionando un remitente externo, el endpoint `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` debe bloquear la eliminacion.
- El bloqueo debe ocurrir aunque `remit_dest_interno_id_remit_dest_int` no tenga el id del tercero.
- La validacion debe encontrar el tercero en `Destinatario_Externo_id_Dest_Ext`.
- No se debe romper la eliminacion de terceros realmente no usados.
- No se debe romper el contrato del frontend ni el uso de `rowTom`.
- El controller permanece delgado y sin SQL.
- Los errores son sanitizados y catalogados.
- Las pruebas cubren explicitamente el bug reportado.
- La documentacion tecnica queda actualizada en la ruta indicada.
- `05-Contratos-Api.md` describe el contrato de errores con `Code` y `UserMessage`.
- `06-Documento-Tecnico-Frontend.md` describe el comportamiento esperado del selector ante bloqueo.

## CHECKLIST DE IMPLEMENTACION

- [ ] Revisar contrato actual de `TercerosPlantillaValidacionRepository`.
- [ ] Actualizar `SolicitaPlantillasRadicacionConReferenciaAsync` para consultar `Destinatario_Externo_id_Dest_Ext`.
- [ ] Mantener o documentar compatibilidad con `remit_dest_interno_id_remit_dest_int`.
- [ ] Revisar si conviene agregar validacion adicional sobre `ra_respuesta_radicado.codigo_dest_externo`.
- [ ] Ajustar mensajes/codigos de error para referencias de radicacion.
- [ ] Agregar pruebas unitarias del service.
- [ ] Agregar pruebas del repository o integracion si el proyecto ya las tiene para queries dinamicas.
- [ ] Agregar prueba del caso exacto: radicar con remitente y luego intentar eliminarlo.
- [ ] Ejecutar pruebas relevantes.
- [ ] Documentar cualquier decision de compatibilidad con columnas historicas.
- [ ] Actualizar `01-Resumen.md`.
- [ ] Actualizar `02-Cambios-Tecnicos.md`.
- [ ] Actualizar `05-Contratos-Api.md`.
- [ ] Actualizar `05-Pruebas.md`.
- [ ] Actualizar `06-Documento-Tecnico-Frontend.md`.
- [ ] Crear o actualizar diagramas en `Diagramas`.
- [ ] Documentar funciones, parametros, retorno y errores.

## NOTAS IMPORTANTES

La exploracion legacy no debe interpretarse como autorizacion para copiar literalmente la condicion historica:

```text
remit_dest_interno_id_remit_dest_int = idTercero
```

Esa condicion es insuficiente para remitentes externos. El dato real del tercero/remitente externo radicado vive en:

```text
Destinatario_Externo_id_Dest_Ext
```

La actualizacion debe corregir esa brecha y preservar las restricciones existentes.

## ENTREGABLE FINAL

Al finalizar la implementacion, entregar:

- resumen de cambios backend;
- archivos modificados;
- restricciones de eliminacion implementadas;
- contrato de error usado para tercero relacionado con radicados;
- pruebas ejecutadas con resultado;
- documentacion tecnica creada o actualizada;
- riesgos residuales, especialmente si `ra_relacion_pla_validacion_pla_radicacion` depende de triggers o procesos externos no visibles en fuente.
