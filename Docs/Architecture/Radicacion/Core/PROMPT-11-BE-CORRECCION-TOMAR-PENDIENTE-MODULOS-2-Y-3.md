# PROMPT 11 — Corrección de TomarRadicadoPendiente para módulos 2 y 3

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en Radicación, Workflow, Dapper, contratos HTTP compatibles y pruebas de regresión.

Implementa una corrección focal sobre el caso de uso existente:

```http
POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
```

Primero inspecciona el código y las pruebas reales. No reimplementes el endpoint, no crees una API paralela y no traslades la decisión al frontend.

## CONTEXTO

`TomarRadicadoPendiente` cambia un registro de Radicación de pendiente a activo:

```text
estado = 1 -> estado = 0
```

La implementación actual aplica una única política para todos los registros:

1. Obtiene o crea una tarea Workflow.
2. Exige un `idTareaWorkflow > 0`.
3. Actualiza conjuntamente `estado = 0` e `id_tarea_workflow`.

Esta regla es correcta para `util_tipo_modulo_envio = 2`, pero no para `util_tipo_modulo_envio = 3`.

La política funcional confirmada es:

| `util_tipo_modulo_envio` | Dominio | Regla al tomar pendiente |
|---:|---|---|
| 2 | Workflow | Debe quedar relacionado con una tarea Workflow positiva. Normalmente reutiliza la tarea creada durante el registro inicial. |
| 3 | Radicación | Debe activarse sin crear ni exigir una tarea Workflow. `id_tarea_workflow` puede permanecer nulo o en cero según el esquema persistido. |
| Otro valor | Configuración no soportada | Fallar cerrado y no modificar el estado. |

El flujo moderno de registro de módulo 2 ya intenta crear y relacionar la tarea Workflow. Por tanto, crear una tarea dentro de `TomarRadicadoPendiente` no es el recorrido normal moderno; es únicamente una recuperación compatible para registros antiguos o inconsistentes del módulo 2.

## OBJETIVO

Separar explícitamente el comportamiento de `TomarRadicadoPendiente` según la fuente canónica:

```text
tipo_doc_entrante.util_tipo_modulo_envio
```

Resultado requerido:

```text
Registro pendiente
   |
   +-- módulo 2
   |     +-- tarea persistida > 0 -> reutilizar
   |     +-- tarea ausente -> recuperación backend existente
   |     +-- si no se obtiene tarea -> conservar estado = 1
   |
   +-- módulo 3
   |     +-- no invocar Workflow
   |     +-- actualizar únicamente estado 1 -> 0
   |     +-- responder IdTareaWorkflow = null
   |
   +-- otro valor
         +-- error de configuración
         +-- conservar estado = 1
```

## DECISIONES CERRADAS

1. El backend determina el tipo de módulo; React no interpreta `util_tipo_modulo_envio`.
2. Módulo 2 conserva el comportamiento Workflow existente.
3. Módulo 3 nunca crea una tarea Workflow al tomar el radicado.
4. `IdTareaWorkflow` es nullable en la respuesta porque módulo 3 no lo requiere.
5. El request actual puede conservar `IdTareaWorkflow?` por compatibilidad, pero no es fuente autoritativa.
6. La tarea persistida del registro prevalece sobre cualquier valor del cliente.
7. Si el request contradice una tarea persistida positiva, rechazar la inconsistencia de forma controlada o ignorar el hint según la convención segura existente; nunca reemplazar la relación persistida con el valor recibido.
8. Cuando módulo 2 no tenga tarea persistida, la recuperación debe resolverse completamente en backend mediante el provisionador existente. No confiar ciegamente en una tarea enviada por el frontend.
9. La verificación de pertenencia, plantilla, estado, activo existente y concurrencia se conserva para ambos módulos.
10. Esta corrección no modifica el flujo de registro inicial de radicación.

## EVIDENCIA LEGACY OBLIGATORIA

Consultar en modo de sólo lectura:

```text
D:/imagenesda/DocuachiNet/DocuArchiNet/
  radicador/Class_ra_rad_estados_modulo_radicacion.vb
```

Validar y documentar:

- La creación de tarea ocurre únicamente cuando el tipo de módulo es 2 y no existe tarea.
- La condición se encuentra alrededor de `Asignar_radicado`, donde se comprueba `id_tarea_workflow = 0` y `RA_TIPO_MODULO_GESTION_ENVIO_RADICADO = 2`.
- Módulo 3 activa el contexto de Radicación sin exigir tarea Workflow.
- Enviar a pendiente cambia el estado del registro y no crea ni elimina la tarea.

La evidencia legacy define paridad funcional; no autoriza copiar SQL concatenado, WebForms, `Session` ni clases VB.

## RUTAS CANÓNICAS A REVISAR

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/
  DTOs/Radicacion/Tramite/TomarRadicadoPendienteDtos.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/
  Controllers/Radicacion/Tramite/RadicacionPendientesController.cs
  Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/
  tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteServiceTests.cs
  tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteRepositoryTests.cs
  tests/TramiteDiasVencimiento.Tests/RadicacionPendientesControllerTests.cs
```

Revisar además, sin modificar salvo necesidad demostrada:

```text
MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RegistroEstadoIniciallBuilder.cs
MiApp.Services/Service/Radicacion/Tramite/EnviarRadicadoPendienteService.cs
MiApp.Repository/Repositorio/Radicador/Tramite/EnviarRadicadoPendienteRepository.cs
```

## CAMBIOS REQUERIDOS

### 1. Recuperar el tipo de módulo desde backend

Ampliar la lectura de `TomarRadicadoPendienteRepository.SolicitaRegistro` para obtener:

```sql
COALESCE(tde.util_tipo_modulo_envio, 0) AS UtilTipoModuloEnvio
```

La consulta ya relaciona `tipo_doc_entrante AS tde`; reutilizar ese join. No agregar una segunda consulta si el dato puede obtenerse en la lectura existente.

Agregar `UtilTipoModuloEnvio` al modelo interno `TomarRadicadoPendienteRegistroRow`. No aceptar este valor desde body, query, headers funcionales ni frontend.

### 2. Política de módulo 2

Cuando `UtilTipoModuloEnvio == 2`:

1. Si `registro.IdTareaWorkflow > 0`, reutilizar esa tarea.
2. No crear una tarea nueva cuando ya existe una persistida.
3. No permitir que `request.IdTareaWorkflow` reemplace silenciosamente la tarea persistida.
4. Si no existe tarea persistida, conservar la recuperación backend actualmente implementada mediante `ITomarRadicadoPendienteWorkflowProvisioner`.
5. La recuperación debe resolver usuario, grupo, ruta, flujo, actividad y gabinete desde fuentes confiables del servidor.
6. Si no puede obtener o crear una tarea positiva, retornar error y conservar `estado = 1`.
7. Sólo después de obtener la tarea final, ejecutar el update condicional `estado = 1 -> 0` y persistir `id_tarea_workflow`.

La metadata debe indicar correctamente:

```text
WorkflowFueCreado = false  cuando se reutiliza la tarea persistida
WorkflowFueCreado = true   cuando la recuperación backend crea una tarea
```

### 3. Política de módulo 3

Cuando `UtilTipoModuloEnvio == 3`:

1. No invocar `ITomarRadicadoPendienteWorkflowProvisioner`.
2. No exigir el claim `defaulaliaswf`.
3. No consultar usuario, grupo, ruta, flujo, actividad ni gabinete Workflow.
4. No crear una tarea Workflow.
5. No exigir `IdTareaWorkflow` en request, registro ni respuesta.
6. Ejecutar el update condicional `estado = 1 -> 0` preservando el valor actual de `id_tarea_workflow`.
7. No escribir cero o null sobre una relación existente incidental; simplemente no actualizar esa columna.
8. Retornar `IdTareaWorkflow = null` en el contrato público de este modo.
9. Retornar `WorkflowFueCreado = false`.
10. Conservar `DestinoPostRegistro = "documentos"` y el contexto documental requerido por el frontend.

### 4. Tipo desconocido o inconsistente

Cuando `UtilTipoModuloEnvio` no sea 2 ni 3:

- No ejecutar el provisionador Workflow.
- No cambiar `estado`.
- Retornar un error funcional estable, por ejemplo:

```text
RADICACION_TOMAR_PENDIENTE_MODULE_TYPE_UNSUPPORTED
```

- Incluir `Code`, `UserMessage`, `requestId` y metadata sanitizada.
- No degradar automáticamente a módulo 2 o módulo 3.

### 5. Contrato DTO

Actualizar:

```csharp
public long IdTareaWorkflow { get; set; }
```

a:

```csharp
public long? IdTareaWorkflow { get; set; }
```

Mantener el request compatible:

```csharp
public long? IdTareaWorkflow { get; set; }
```

Actualizar Swagger/OpenAPI y documentación para expresar:

| Modo | `IdTareaWorkflow` de respuesta |
|---|---|
| Módulo 2 | Entero positivo. |
| Módulo 3 | `null`. |

No introducir un segundo endpoint ni una respuesta discriminada incompatible para esta corrección.

### 6. Persistencia condicional

La política pertenece al servicio; el repositorio sólo materializa el update autorizado.

Implementar de forma clara una de estas variantes, escogiendo la que mejor preserve el patrón actual:

- Un método de actualización que reciba `long? idTareaWorkflow` y sólo incluya `id_tarea_workflow` en `UpdateValues` cuando sea positivo.
- Dos métodos explícitos: uno para activar con tarea y otro para activar sin modificar la tarea.

En ambos casos:

- Filtro obligatorio por `id_estado_radicado`.
- Filtro obligatorio `estado = 1`.
- Filtro obligatorio de usuario radicador y plantilla.
- Update esperado exactamente de una fila.
- Módulo 2 actualiza `estado = 0` e `id_tarea_workflow = tareaFinal`.
- Módulo 3 actualiza únicamente `estado = 0`.
- Cero filas implica conflicto de concurrencia.
- Más de una fila es error de integridad.

## FLUJO FUNCIONAL RESULTANTE

```text
validar id, claims DA, usuario radicador y plantilla
  -> consultar registro + util_tipo_modulo_envio
  -> validar pertenencia y estado = 1
  -> comprobar que no existe otro activo estado = 0
  -> decidir por módulo

     módulo 2
       -> reutilizar tarea persistida
       -> o ejecutar recuperación backend si falta
       -> exigir tarea final positiva
       -> update estado + tarea

     módulo 3
       -> omitir completamente Workflow
       -> update exclusivo de estado

     otro
       -> error sin escritura

  -> validar rowsAffected = 1
  -> devolver contexto documental activo
```

## COMPATIBILIDAD CON FRONTEND

No rediseñar React dentro de este cambio.

El contrato debe permitir que el flujo actual continúe:

- Frontend invoca el mismo endpoint con `idEstadoRadicado`.
- `IdTareaWorkflow` del request continúa siendo opcional por compatibilidad.
- Módulo 2 devuelve una tarea positiva.
- Módulo 3 devuelve `IdTareaWorkflow = null`.
- El frontend puede abrir Documentos en ambos casos.
- La ausencia de tarea sólo deshabilita capacidades Workflow posteriores; no bloquea la activación documental del módulo 3.

No devolver `util_tipo_modulo_envio` al frontend salvo que exista una necesidad contractual aprobada. El frontend no debe construir la política de negocio a partir de ese campo.

## RESTRICCIONES CRÍTICAS

- No modificar `RegistrarRadicacionEntrante` dentro de este ticket.
- No modificar `EnviarRadicadoPendiente` salvo documentación o una prueba estrictamente necesaria.
- No crear Workflow para módulo 3.
- No exigir `defaulaliaswf` para módulo 3.
- No confiar en `request.IdTareaWorkflow` como autoridad.
- No permitir que frontend elija el tipo de módulo.
- No activar el radicado si ya existe otro activo para el usuario y plantilla.
- No actualizar sin filtro `estado = 1`.
- No introducir SQL concatenado.
- Usar `QueryOptions`, filtros parametrizados o el patrón Dapper seguro existente.
- No consumir `.asmx`, WebForms, `Session` ni código legacy.
- No cambiar documentos, gabinete, radicado, plantilla ni relaciones distintas de las autorizadas.
- No implementar terminación Workflow, política de terminación ni `CloseRadication` en este ticket.
- No prometer atomicidad distribuida entre alias DA y Workflow.
- No exponer excepciones, SQL, aliases físicos, tokens o conexiones en errores/logs.

## ERRORES Y OBSERVABILIDAD

Conservar el catálogo existente y agregar únicamente el código requerido para tipo no soportado o inconsistencia de módulo.

Registrar de forma estructurada:

- `requestId`.
- `durationMs`.
- `idEstadoRadicado`.
- `tipoModuloEnvio`, sólo como valor técnico no sensible.
- `workflowFueCreado`.
- Presencia de tarea final, sin registrar datos innecesarios.
- `errorCode`.
- `metaStatus`.

No registrar:

- JWT o `Authorization`.
- Contraseñas o connection strings.
- Contenido documental.
- SQL completo.
- Datos personales innecesarios.

Los errores públicos deben incluir `Code`, `UserMessage` y `requestId` con mensajes sanitizados.

## PRUEBAS OBLIGATORIAS

### Service

Cubrir como mínimo:

1. Módulo 2 con tarea persistida: reutiliza la tarea, no crea otra y activa `1 -> 0`.
2. Módulo 2 con tarea ausente: usa la recuperación backend existente y guarda la nueva tarea.
3. Módulo 2 con recuperación fallida: no actualiza el estado.
4. Módulo 2 con tarea persistida y request diferente: no reemplaza la relación persistida; aplica la política segura documentada.
5. Módulo 3 sin tarea: no invoca Workflow y activa `1 -> 0`.
6. Módulo 3 con request de tarea: ignora el hint para efectos Workflow y no actualiza `id_tarea_workflow`.
7. Módulo 3 sin `defaulaliaswf`: operación exitosa si las demás validaciones cumplen.
8. Tipo 0, 1 o desconocido: error funcional sin workflow ni update.
9. Registro ya activo: conserva el rechazo actual.
10. Registro en estado distinto de 1: conserva el rechazo actual.
11. Otro activo existente: bloquea antes de invocar Workflow o actualizar.
12. Pertenencia inválida: `403` funcional y sin efectos.
13. Update de cero filas: conflicto de concurrencia.

### Repository

Cubrir:

1. `SolicitaRegistro` selecciona `tde.util_tipo_modulo_envio` con alias `UtilTipoModuloEnvio`.
2. La consulta conserva el join parametrizado y no agrega SQL con valores externos.
3. Módulo 2 actualiza `estado` e `id_tarea_workflow` con filtros estrictos.
4. Módulo 3 actualiza sólo `estado` y no incluye `id_tarea_workflow` en `UpdateValues`.
5. La mutación conserva filtro `estado = 1`, usuario y plantilla.
6. `rowsAffected != 1` se trata conforme a la política de concurrencia/integridad.

### Controller y contrato

Cubrir:

1. Ruta HTTP y autorización permanecen iguales.
2. Request continúa aceptando ausencia de `IdTareaWorkflow`.
3. Respuesta de módulo 2 serializa un identificador positivo.
4. Respuesta de módulo 3 serializa `idTareaWorkflow: null`.
5. Swagger/OpenAPI refleja nullability.
6. Errores preservan `AppResponses<T>`, `Code`, `UserMessage` y `requestId`.

### Regresión frontend contractual

Confirmar mediante prueba o evidencia estática que el consumidor actual:

- No exige una tarea positiva para activar el contexto documental.
- Puede almacenar `IdTareaWorkflow` nullable.
- No intenta cargar una tarea Workflow cuando el valor es null.

No modificar React dentro de este prompt.

## VERIFICACIÓN TÉCNICA

Ejecutar al menos:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TomarRadicadoPendiente"
```

Ejecutar también las pruebas focales del controller y el build de los proyectos afectados. En multi-repo, compilar en el orden requerido por las referencias reales.

Reportar comandos exactos, número de pruebas aprobadas/fallidas/omitidas y cualquier bloqueo reproducible.

## DOCUMENTACIÓN OBLIGATORIA

Actualizar la documentación existente de `TomarRadicadoPendiente`, especialmente la premisa del prompt anterior:

```text
“Si id_tarea_workflow = 0, backend debe crear/relacionar workflow”
```

Debe quedar reemplazada conceptualmente por:

```text
Módulo 2: obtener o recuperar Workflow antes de activar.
Módulo 3: activar sin crear ni exigir Workflow.
```

Actualizar contratos, diagramas, pruebas y documento técnico frontend existentes. No crear documentación paralela si ya existe una carpeta canónica para SCRUM-322/Tomar pendiente.

## CRITERIOS DE ACEPTACIÓN

- El tipo de módulo se obtiene desde `tipo_doc_entrante.util_tipo_modulo_envio` en backend.
- Módulo 2 conserva su tarea persistida y no crea duplicados.
- La recuperación de tarea queda limitada a módulo 2 cuando no exista relación persistida.
- Módulo 2 nunca se activa sin una tarea final positiva.
- Módulo 3 no invoca servicios ni repositorios Workflow.
- Módulo 3 puede pasar de `estado = 1` a `estado = 0` con tarea nula.
- Módulo 3 no exige `defaulaliaswf`.
- El update de módulo 3 no modifica `id_tarea_workflow`.
- Tipos diferentes de 2 y 3 fallan cerrados.
- El request no controla tipo, usuario, alias ni tarea autoritativa.
- La respuesta declara `IdTareaWorkflow` nullable.
- El frontend existente no requiere rediseño.
- Se conservan autorización, pertenencia, activo único y concurrencia.
- Pruebas focales y build finalizan correctamente.

## FUERA DE ALCANCE

- Cambiar el registro inicial de Radicación.
- Rediseñar la atomicidad entre Radicación y Workflow.
- Eliminar la recuperación compatible de módulo 2 sin evidencia y aprobación.
- Cambiar Enviar a pendiente.
- Implementar botones frontend de terminación.
- Implementar Enviar a gestión, Ruta o Flujo.
- Implementar `CloseRadication`.
- Cambiar esquemas de base de datos.
- Crear endpoints nuevos.
- Ejecutar pruebas contra producción.

## ENTREGABLE FINAL

Entregar:

1. Lista de archivos modificados por repositorio.
2. Matriz final módulo 2/módulo 3 implementada.
3. Contrato HTTP actualizado con nullability.
4. Evidencia de que módulo 2 reutiliza o recupera su tarea sin duplicarla.
5. Evidencia de que módulo 3 no invoca Workflow.
6. Evidencia de updates condicionales y concurrencia.
7. Resultados de build y pruebas focales.
8. Documentación técnica actualizada.
9. Riesgos residuales y compatibilidad con datos legacy.
