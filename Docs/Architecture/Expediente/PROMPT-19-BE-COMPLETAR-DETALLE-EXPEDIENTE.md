# Prompt 19 — Completar lectura y mapeo del detalle de expediente

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior ASP.NET Core/C#, Dapper y contratos compatibles con React. Corrige `GET /api/gestion-expedientes/{idExpediente}` para devolver los valores persistidos omitidos al construir `ExpedienteDetalleDto`. Actualiza la documentación técnica existente de esta API dentro de la misma entrega.

No crear otro endpoint, no rellenar valores desde React y no cambiar la base para compensar una proyección incompleta. Leer AGENTS.md de cada repo, registrar commits y preservar cambios concurrentes. El coordinador contiene documentación; implementar código en los repos hermanos correspondientes.

## OBJETIVO

Completar el contrato de lectura del GET de detalle con valores persistidos y relaciones verificadas, preservando consumidores y actualizando la documentación técnica SCRUM-394. Resolver el defecto de proyección y mapeo sin defaults frontend ni cambios de esquema.

### Evidencia inicial

El usuario aportó una respuesta del expediente 586 con campos null y `estadoPublico: 0` pese a reportar valores en base. La exploración no consultó directamente esa fila; no presentar esa comprobación como realizada. No copiar datos personales del incidente a fixtures ni modificar ese expediente para probar.

El código inspeccionado sigue este recorrido:

`DetalleExpedientesController.Get → ExpedienteService.GetByIdAsync → ExpedienteRepository.GetByIdAsync → ExpedienteDetalleDto`.

`QueryOptions.Columns`, `ExpedienteDetailRow` y el inicializador del DTO sólo cubren parte del contrato. Propiedades nullable sin asignar quedan null y `EstadoPublico` queda cero por defecto. El servicio devuelve ese DTO sin completarlo.

La lectura de edición `ExpedienteWriteRepository.GetForEditAsync` tiene una proyección más completa y resuelve organigrama. El detalle lee `TIPO_EXPEDIENTE AS IdTipoExpediente`, mientras edición lee `RA_TIP_EXPE_ID_TIPO_EXPEDIENTE AS IdTipoExpediente`: verificar semántica y esquema antes de cambiarlo. React tiene consultas distintas de detalle y edit-model; Network ya recibe los nulos antes del adaptador.

## Inspección de código obligatoria

Desde el coordinador:

```text
../DocuArchi.Api/Controllers/GestorDocumental/Expedientes/DetalleExpedientesController.cs
../MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteService.cs
../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs
../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs
../MiApp.Services/Service/GestorDocumental/Expedientes/EditarExpedienteUseCase.cs
../MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs
../MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs
```

Ubicar `ExpedienteRowVersionCodec`, DI, serializadores y pruebas existentes antes de editar. Revisar consumidores internos de GetByIdAsync, incluido ValidarSeleccionAsync.

En `D:/imagenesda/React/DocuArchiCore.react`, inspeccionar servicios/gestionExpedientes.service.ts, adapters/expediente.adapter.ts, hooks/useExpedienteDetalle.ts, hooks/useExpedienteEditModel.ts y components/ExpedienteFormDrawer/ExpedienteFormDrawer.tsx, todos bajo `src/modules/gestionExpedientes/`, además de sus pruebas. No modificar React para ocultar un defecto backend.

## Matriz de fuentes y campos

Fuentes observadas en la lectura de edición, pendientes de contrastar con esquema real autorizado:

| Campo público | Fuente o regla |
|---|---|
| estadoPublico | expediente_archivo.Estado_Publico_Sub_Expediente; no cero por omisión. |
| idTipoUnidadDocumental | ID_TIPO_UNIDAD_DOCUMENTAL. |
| idCiclo | Id_tipos_ciclo_archivo. |
| idFondo | ID_FONDO. |
| fechaExtremaInicial | FECHA_EXTREMA_INICIAL. |
| fechaExtremaFinal | FECHA_EXTREMA_FINAL. |
| numeroFolios | NUMERO_FOLIOS_CONTENIDOS. |
| idUnidadConservacion | TIPO_UNIDAD_ID_TIPO. |
| fechaRetencionGestion | fecha_ret_gestion. |
| fechaRetencionCentral | fecha_ret_central. |
| idOrganigrama | areas_depart_radicacion, filtro Codigo_Area = IdArea, proyección Registro_Organigrama_Id_Organigrama; resolver relación única. |
| rowVersion | Codec existente basado en fecha_registro, como edit-model; no suponer una columna string ni fabricar versión. |
| idTipoExpediente | Verificar TIPO_EXPEDIENTE frente a RA_TIP_EXPE_ID_TIPO_EXPEDIENTE contrastando catálogo, esquema y escritura. |

Conservar campos ya devueltos: ID, código/nombre, alias, estado, clasificación, solicitante, responsable, tema, asunto, observación y contadores. No redefinir nombreExpediente/codigoUnico en este corte.

## RESTRICCIONES CRITICAS

Conservar el controller en la ruta canónica `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, materializada en `Controllers/GestorDocumental/Expedientes/`. Mantener `[ApiController]`, `[Authorize]` y `ActionResult<AppResponses<T>>`. No SQL ni acceso directo a repositorios en controller: delegar a service/use case. Actualizar Swagger/OpenAPI del GET existente con campos, nulabilidad y códigos HTTP comprobados; no crear una API nueva.

Reutilizar `DapperCrudEngine`, `QueryOptions` y parámetros para lectura; no SQL concatenado. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes para la frontera afectada, sin duplicar catálogos ni migrar otras APIs.

Conservar DI mediante extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`, ubicando la extensión real de Expedientes antes de editar. `Program.cs` debe limitarse a la llamada de alto nivel equivalente a `builder.Services.Add<Modulo>(builder.Configuration)`; no trasladar allí registros individuales. Si no cambia ninguna dependencia, verificar DI sin modificarla.

## Implementación requerida

1. Completar conjuntamente proyección SQL parametrizada, modelo de lectura y mapeo al DTO. Los campos señalados ya existen en el DTO inspeccionado; no crear un contrato paralelo.
2. Mantener filtro por ID y alias desde contexto autenticado, autorización existente, sólo lectura, casing y sobre AppResponses. No aceptar alias/scope desde frontend ni ampliar permisos al devolver datos adicionales.
3. Conservar null cuando la fuente realmente no tenga valor. No sustituirlo por cero, fecha actual o primera opción de catálogo. Si estadoPublico admite null en base, documentar la semántica compatible con el entero público antes de resolverlo; no coalescer silenciosamente.
4. Reutilizar la regla de organigrama de edición, con consultas acotadas y sin escoger arbitrariamente la primera coincidencia. Documentar ausencia/ambigüedad y contrastar su tratamiento con detalle y selección; no introducir un rechazo nuevo accidental.
5. Reutilizar codec de rowVersion y precisión temporal del mecanismo vigente. No inventar ticks ni cambiar zona horaria. Si fecha_registro falta, definir el comportamiento compatible y conservar la protección de edición; no fabricar versión válida.
6. No introducir dependencia Repository → Services para compartir lógica. Si hace falta extracción, usar una capa permitida por dependencias existentes y probar ambas lecturas. No llamar edit-model por HTTP ni un caso de uso de escritura desde el GET.
7. Mantener rutas, firmas, códigos y estados salvo cambio explícitamente justificado por evidencia y probado con consumidores. Registrar cualquier brecha de seguridad encontrada sin ocultarla ni ampliar el alcance silenciosamente.
8. No modificar POST/PUT, XML, almacenamiento físico, retención calculada, esquema o datos para arreglar el detalle. No agregar dependencias de catálogos de creación al GET sin necesidad comprobada.

## Documentación técnica existente a actualizar

### Patrón obligatorio de documentación de la implementación

Patrón general: `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`.
Para esta corrección se actualiza la implementación existente en la siguiente ruta
absoluta del repositorio coordinador, conservando su numeración:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/
  Docs/GestorDocumental/Expedientes/Core/
    SCRUM-394-seleccion-consulta-expediente/
      01-Resumen.md
      02-Modelo-De-Requerimientos.md
      03-Cambios-Tecnicos.md
      04-Funciones.md
      05-Contratos-Api.md
      06-Documento-Tecnico-Frontend.md
      07-Pruebas.md
      08-Observabilidad.md
      09-Riesgos-Y-Compatibilidad.md
      Diagramas/
        01-Casos-De-Uso.md
        02-Secuencia.md
        03-Estados.md
        04-Clases.md
```

Documentar la implementación efectivamente realizada, no copiar este prompt como
resultado. El cierre debe permitir que otro desarrollador reconstruya el recorrido
controller → service → repository → modelo de lectura → DTO → JSON → consumidor.

Contenido mínimo verificable por documento:

- **Resumen y cambios:** problema concreto, antes/después, alcance, archivos y
  responsabilidades por repo, decisiones tomadas y commits revisados. Diferenciar
  código local, compilado y versión desplegada; no afirmar despliegue no realizado.
- **Requerimientos:** asignar identificadores estables a los requisitos de campos,
  nulabilidad, relaciones, concurrencia y compatibilidad; enlazarlos con código y
  pruebas que los verifican.
- **Funciones:** por cada función nueva/modificada, registrar nombre y firma,
  archivo, responsabilidad, parámetros (tipo/origen/validación), retorno y
  nulabilidad, dependencias, reglas, errores, autorización y efectos secundarios.
  Explicar expresamente que la consulta no escribe ni genera XML.
- **Contratos:** método/ruta, autorización, entrada, response HTTP real sanitizado,
  tipos/casing/nulabilidad, códigos HTTP/funcionales, correlación y una matriz
  `columna o relación → modelo de lectura → propiedad DTO → propiedad JSON`.
  Documentar resolución de organigrama y generación de rowVersion, no sólo nombres.
- **Frontend:** describir consumidor real, adaptación, null legítimos, diferencias
  detalle/edit-model y acciones que dependen de valores corregidos; no exigir que
  React reconstruya datos omitidos ni fabrique versiones.
- **Pruebas:** incluir por caso requisito, precondición, datos sanitizados, comando
  exacto, resultado esperado/obtenido, fecha, entorno, commits y enlace a evidencia.
  Separar PASS, FAIL, no ejecutado y bloqueado. Conservar resultados históricos e
  identificar la nueva ejecución sin sobrescribirlos como si fueran actuales.
- **Observabilidad:** etapas de lectura/mapeo/relación, campos seguros, RequestId,
  diagnóstico disponible y ejemplo sanitizado de correlación HTTP/logs. Enlazar la
  evidencia ERR-01..ERR-08 del archivo architecture-review.json del cambio.
- **Riesgos:** compatibilidad, ambigüedad de relaciones, precisión temporal, datos
  históricos, limitaciones del ambiente y pasos de verificación tras publicación.
- **Diagramas:** mantener Mermaid o el formato ya utilizado; actualizar secuencia
  y clases según código final. Revisar casos de uso y estados, dejando constancia
  cuando siguen vigentes sin modificación.

Registrar en `07-Pruebas.md` las rutas exactas de evidencia y del
`architecture-review.json` real del cambio. No crear un archivo ficticio de revisión
ni inventar ticket/commit. Si el nuevo ticket exige carpeta de evidencia propia,
utilizar el mismo patrón con su identificador real y enlazarla desde SCRUM-394;
no duplicar allí el manual del endpoint. La documentación canónica anterior debe
quedar actualizada aunque exista una carpeta adicional de evidencia.

### Archivos existentes y actualización focal

La documentación principal localizada está en **`Docs/GestorDocumental/Expedientes/Core/SCRUM-394-seleccion-consulta-expediente/`**. No crear otra descripción paralela de la API bajo GestionDocumental ni otra carpeta por conveniencia.

Ubicar documentacion existente y actualizar documentacion existente en esa ruta. Si dejó de estar disponible, buscar su nueva ubicación y solicitar ruta al usuario sólo si no puede resolverse. La convención general `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/` se materializa aquí en la carpeta SCRUM-394 ya existente; no crear literalmente una carpeta placeholder.

La plantilla genérica llama `02-Cambios-Tecnicos.md` y `05-Pruebas.md` a dos documentos. En esta API sus equivalentes existentes son `03-Cambios-Tecnicos.md` y `07-Pruebas.md`: actualizar estos últimos, sin renombrarlos ni duplicarlos para satisfacer la numeración genérica. Revisar también `Diagramas/01-Casos-De-Uso.md` y `Diagramas/03-Estados.md`; actualizar sólo si cambia su contenido y registrar cuando permanecen válidos.

| Archivo existente | Actualización obligatoria |
|---|---|
| 01-Resumen.md | Defecto, alcance y comportamiento corregido del GET. |
| 02-Modelo-De-Requerimientos.md | Completitud, nulabilidad y trazabilidad de compatibilidad. |
| 03-Cambios-Tecnicos.md | Proyección, modelo de lectura, mapper y resoluciones compartidas. |
| 04-Funciones.md | Parámetros, retorno, dependencias, errores y efectos de funciones modificadas. |
| 05-Contratos-Api.md | Sección Detalle: matriz completa campo/tipo/nulabilidad/fuente y ejemplo serializado sanitizado. Diferenciar contrato actual de ejemplos históricos y de edit-model. |
| 06-Documento-Tecnico-Frontend.md | Consumo de datos completos, null reales, estado público, clasificación y versión; sin defaults React. |
| 07-Pruebas.md | Comandos, entorno, commits, resultados y bloqueos; distinguir fixtures de base/HTTP real. |
| 08-Observabilidad.md | Correlación y diagnóstico verificados de las lecturas afectadas. |
| 09-Riesgos-Y-Compatibilidad.md | Tipo de expediente, datos históricos, organigrama ambiguo, precisión temporal y consumidores internos. |
| Diagramas/02-Secuencia.md y Diagramas/04-Clases.md | Flujo y campos/resoluciones modificados. Revisar demás diagramas y actualizar sólo si cambian. |

Referencia cruzada de edición, también localizada: `Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/05-Contratos-Api.md` y `10-Flujo-Tecnico-Operacion.md`. Si se modifica lógica compartida de organigrama/versión, actualizar allí referencias y flujo afectado, con regresión. No reescribir evidencia histórica ni afirmar pruebas no ejecutadas.

Si el proceso exige evidencia propia del nuevo ticket, enlazarla desde SCRUM-394 y mantener en SCRUM-394 la descripción canónica del endpoint.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Se corrige explícitamente la completitud del response y se verifican los fallos de las lecturas afectadas. Aplicar [ERR-01 a ERR-08](../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), acotado a este endpoint, sin migración general:

- ERR-01: separar errors[].Code, errors[].UserMessage y meta.RequestId; preservar el significado de message y los estados/códigos existentes.
- ERR-02: publicar diagnóstico técnico seguro disponible mediante meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail o mecanismo equivalente demostrado. No inventar causa ni reemplazar message por detalles técnicos.
- ERR-03: preservar causa desde repositorio a servicio y HTTP, incluidos resultados fallidos sin excepción. Distinguir fallos secundarios; no crear escrituras/compensaciones en este GET para probarlos.
- ERR-04: sanitizar antes de truncar respuestas y logs. Prohibir ex.Message crudo, ex.ToString, SQL, rutas, stacks, secretos y datos personales/documentales.
- ERR-05: correlacionar respuesta/logs por requestId con stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando corresponda, sin volcar filas o payloads.
- ERR-06: diagnóstico seguro observable en HTTP/Network con Production, sin depender de Development/stdout ni prometer consola React automática.
- ERR-07: inspeccionar consumidores, serializadores y resolución de HTTP status. Verificar compatibilidad; documentar valores corregidos que cambian decisiones, especialmente estadoPublico e idTipoExpediente.
- ERR-08: ejecutar pruebas de HTTP serializado, causas conocidas/desconocidas, propagación, sanitización, correlación y Production. Compilar o superar prompt-review no acredita cumplimiento runtime.

Precisiones obligatorias de implementación y evidencia:

- Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback si el mecanismo reutilizado los incorpora; este GET no debe añadir escrituras ni compensaciones.
- Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.
- Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente.
- Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable, incluyendo respuesta HTTP serializada. La aprobación textual no demuestra cumplimiento runtime ni resuelve el incidente original.

Registrar `architecture-review.json.apiErrorReview` según la norma, con scope `existing_api_errors`, razón, ocho entradas ERR-01..ERR-08, explicación y evidencia de código/pruebas/resultados con hashes, comandos ejecutados y commits. No marcar pendientes como passed. En traspasos a repos hermanos incluir enlace resuelto a la norma del coordinador, obligaciones y rutas de evidencia; AGENTS del coordinador no se hereda allí.

## Pruebas obligatorias

| Caso | Aserciones |
|---|---|
| Todos los campos poblados | Valores exactos desde persistencia hasta JSON; usar valores distintos que detecten cruces de IDs. |
| Null reales | Conservar ausencia sin defaults ni errores del adaptador React. |
| Estado público | Valor 0 y otro valor permitido provienen de persistencia, no del default C#. |
| Tipo de expediente | Valores distinguibles en columnas candidatas; fuente justificada por catálogo/escritura/esquema. |
| Organigrama | Relación única, ausente y ambigua; comportamiento documentado sin elegir el primero. |
| Versión | Mismo registro sin cambios produce versión compatible con edit-model; fecha ausente y precisión verificadas. |
| Contrato HTTP | Casing, tipos, fechas, envelope y nulabilidad preservados; no basta DTO en memoria. |
| Seguridad y fallos | ID inválido, inexistente, autenticación/autorización aplicables, fallo de consulta/relación; diagnóstico seguro correlacionado. |
| Consumidores | Adaptador React acepta valores y null; detalle no se transforma en edit-model; validar-seleccion y búsqueda no cambian de semántica. |
| Sólo lectura | Sin cambios de expediente, fecha/versión, XML ni auditoría de escritura por ejecutar el GET. |

Ubicar y reutilizar suites existentes. Ejecutar build/tests afectados. Exigir una prueba real de consulta/mapeo en esquema representativo y una prueba de respuesta HTTP serializada; mocks de DTO completo no demuestran corrección SQL. Utilizar entorno/datos autorizados, sin escrituras sobre la fila del incidente. Si falta infraestructura, registrar bloqueo reproducible y no declarar verificación integral aprobada.

## CRITERIOS DE ACEPTACION

- Los valores poblados llegan completos de persistencia al JSON; los null reales se conservan y no hay defaults fabricados.
- Estado público, tipo de expediente, organigrama y rowVersion tienen fuente y semántica verificadas con consumidores.
- Pasan prueba unit del mapeo/reglas y prueba focal de integración de consulta y HTTP, además del build y regresiones afectadas. Las pruebas con mocks se distinguen de persistencia real.
- El GET no escribe ni cambia permisos, validación de selección, búsqueda o edición accidentalmente.
- La documentación SCRUM-394 está actualizada y sus referencias de edición son consistentes. Los bloqueos de ambiente y evidencia pendiente impiden declarar aceptación integral.

## ENTREGABLE FINAL

Entregar diff por repositorio, matriz columna/relación → modelo → DTO → JSON → consumidor, documentación existente actualizada, comandos/resultados, commits y limitaciones. Distinguir código corregido de versión desplegada. No crear Jira ni desplegar como efecto automático de este prompt.
