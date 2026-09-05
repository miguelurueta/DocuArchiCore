# Prompt 02 — Resolución de conectores y reglas configurables

## CONTEXTO

El motor legado resuelve transiciones desde configuración dinámica de ruta y flujo, mezclando reglas de negocio, WebForms, SQL heredado y scripts en tiempo de ejecución. El nuevo módulo .NET 10 debe conservar la capacidad de configurar conectores sin recompilar, pero expresarla mediante contratos tipados, consultas parametrizadas y validaciones deterministas.

Este corte amplía el preview del Prompt 01 y prepara el comando de terminación posterior. No termina tareas, no cambia estados y no invoca eventos ni integraciones.

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET 10. Implementa el subsistema de resolución de conectores y reglas que será consumido por `ConsultarTransicionesDisponibles` y por el futuro caso de uso de terminación. Primero inspecciona las convenciones reales de la solución; no copies clases legacy ni crees proyectos, capas o dependencias paralelas.

## OBJETIVO

Convertir la configuración dinámica de Ruta y Flujo en un único contrato backend, auditable y tipado. Resolver los conectores válidos para la tarea y usuario actuales, obtener sus requisitos declarativos y devolver violaciones estructuradas sin efectos secundarios.

El resultado debe permitir que el front presente requisitos y que el comando posterior los vuelva a validar de manera autoritativa. El `idConector` nunca es una autorización: se contrasta contra la resolución recién obtenida desde la tarea activa y el contexto autenticado.

## ALCANCE FUNCIONAL

Implementar estos componentes internos:

1. `ITransitionConnectorRepository` y sus consultas para conectores por Ruta y por Flujo.
2. `ITransitionConnectorResolver`, que unifica y elimina duplicados de manera determinista, identifica `ConnectorSource` (`Ruta`/`Flujo`) y valida la operación explícita mediante el resolver especializado; no clasifica automáticamente el conector por sus flags técnicos.
3. `ITransitionRuleValidator`, que evalúa reglas declarativas y devuelve un `ConnectorRuleValidationResult` con violaciones estructuradas.
4. `ConnectorRuleSet` tipado, trazable y extensible para autorización, respuesta, firma/autorización digital, expediente, copias, balance y reglas específicas de Radicación. Anexos o documentos relacionados sólo se incorporan cuando exista una fuente funcional aprobada; de lo contrario quedan indeterminados.
5. Mapeos entre columnas/configuración heredada y el modelo nuevo, con valor explícito, origen y versión de configuración cuando exista.

El resolver debe leer, como mínimo, la configuración equivalente a:

- Ruta: `actividades_disponibles_envio`, usando actividad origen, grupo y ruta efectivos.
- Flujo: `wf_registro_conectores_actividades_envio_flujo_trabajo`, usando actividad de flujo origen y usuario fuente permitido.

El usuario destino, actividad destino, grupo, ruta y alias efectivos se derivan de datos de servidor confiables. Cualquier valor equivalente que llegue del cliente se considera propuesta no confiable y no puede alterar la resolución.

Fuera de alcance: crear o terminar tareas, actualizar estados Workflow o Radicación, ejecutar `PRETERMINARACTIVIDAD`, `TERMINARACTIVIDAD` o `FINALIZAR`, publicar eventos, insertar outbox, enviar correo, compilar scripts, abrir transacciones de escritura o reutilizar SQL/clases del legado.

## RUTAS CANONICAS DEL MULTI-REPO

Usar las rutas físicas siguientes, ajustando sólo los nombres de clase al estándar existente:

- DTOs de lectura/validación: `MiApp.DTOs/DTOs/Workflow/Terminar/`.
- Modelos: `MiApp.Models/Models/Workflow/Terminar/`.
- Servicios: `MiApp.Services/Service/Workflow/Terminar/`.
- Repositorios: `MiApp.Repository/Repositorio/Workflow/Terminar/`.
- Extensión DI: `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`.
- Pruebas focales: dentro del proyecto de pruebas ya existente, por ejemplo `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`.

Como regla transversal, la forma canónica para artefactos es `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/`, `MiApp.Repository/Repositorio/<Dominio>/<Componente>/` y `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`. Si una modificación del endpoint existente es necesaria, materializar la última ruta como `DocuArchi.Api/Controllers/Workflow/Terminar/` y conservar el controller del Prompt 01; este prompt no crea un controller alterno.

## RESTRICCIONES CRITICAS

- Usar .NET 10, C#, `async/await` y `CancellationToken` desde el punto de entrada hasta cada lectura de datos.
- No usar WebForms, `Session`, `HttpContext.Current`, `ConfigurationManager`, `DataTable`, `dynamic`, `VBCodeProvider`, código compilado en ejecución, reflection para reglas, `if` por ruta ni clases SQL del legado.
- Todas las lecturas son parametrizadas. Está prohibido componer sentencias con valores externos, identificadores de cliente o nombres de tabla; los pocos identificadores dinámicos admisibles deben provenir de metadatos confiables y una allowlist cerrada.
- El resolver y el validador son de solo lectura. No actualizan Workflow, Radicación, auditoría, outbox, notificaciones, estado de tarea ni realizan llamadas a servicios externos.
- No codificar conectores, rutas, actividades, grupos o reglas en C#. La configuración se obtiene de las fuentes dinámicas y se normaliza en un modelo estable.
- La operación `Final` queda fuera de SCRUM-375; no se infiere ni se ejecuta por ausencia de destino o por `actividad_final`.
- Las reglas de Radicación son una política adicional de la misma transición, no un segundo motor; su activación depende estrictamente de configuración.
- Una regla necesaria sin fuente aprobada, incluidos anexos obligatorios y clasificación funcional, produce `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` (409); nunca se transforma silenciosamente en `false`.
- La validación de permisos se basa en el contexto autenticado, claims normalizados y asignaciones vigentes. No exponer conectores ni detalles internos al usuario no autorizado.
- Si se modifica el límite HTTP existente, el controller debe usar `[ApiController]`, `[Authorize]` y `AppResponses<T>`. **No SQL, no acceso directo a repositorios; delegar a service/use case.**

## CONTRATOS DE DOMINIO Y RESPUESTA

Definir contratos inmutables o de mutación controlada, con nullability explícita:

- `ResolvedTransitionConnector`: id, origen/destino, nombre, tipo, prioridad, fuente (`Ruta` o `Flujo`), permiso efectivo y `ConnectorRuleSet`.
- `ConnectorRuleSet`: banderas configuradas, parámetros permitidos, configuración ausente/indeterminada y trazabilidad de origen, sin serializar secretos ni SQL.
- `ConnectorRuleViolation`: `Code`, `UserMessage`, regla, severidad y metadatos seguros para presentar al consumidor.
- `ConnectorRuleValidationResult`: conector, permitido, violaciones y resumen de requisitos satisfechos/pendientes.

La salida integrada al endpoint de preview conserva `AppResponses<T>` y su contrato OpenAPI/Swagger. Documentar en Swagger/OpenAPI los campos nuevos, casos de datos ausentes y códigos `200`, `400`, `401`, `403`, `404`, `409` cuando corresponda y `500`. No crear un segundo formato de respuesta competidor.

## MANEJO DE ERRORES, AUTORIZACION Y OBSERVABILIDAD

Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`. Todo fallo esperado debe tener `Code` estable, `UserMessage` apto para consumidor y `requestId` en la respuesta o meta. **No ex.Message crudo hacia frontend**: no publicar excepciones, stack traces, rutas, SQL ni detalles de infraestructura; usar mensaje sanitizado y `UserMessage`.

Registrar errores funcionales equivalentes a:

- `WORKFLOW_CONNECTOR_NOT_AVAILABLE`.
- `WORKFLOW_CONNECTOR_CONFIGURATION_INVALID`.
- `WORKFLOW_CONNECTOR_ACCESS_DENIED`.
- `WORKFLOW_RULE_CONFIGURATION_MISSING`.
- `WORKFLOW_RULE_VALIDATION_FAILED`.
- `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`.
- `WORKFLOW_CONNECTOR_RESOLUTION_UNEXPECTED_ERROR`.

Emitir logs estructurados por fase/stage (`ResolveRoute`, `ResolveFlow`, `Merge`, `ValidateRules`) con `requestId`, `usuarioId`, id de tarea/conector únicamente cuando no sea sensible, alias lógico permitido, `durationMs`, `errorCode` y `metaStatus`. Aplicar `Sanitizacion`: no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. No registrar cuerpos completos, datos de documentos, secretos o datos personales innecesarios.

## PERSISTENCIA Y DISEÑO INTERNO

El repositorio encapsula las consultas MySQL y el servicio orquesta autorización, datos confiables, resolución, normalización y validación. No permitir que DTOs HTTP o el controller conozcan tablas, SQL o reglas de precedencia.

Usar `DapperCrudEngine` y `QueryOptions` para operaciones CRUD convencionales conforme al patrón del repositorio. Las lecturas compuestas de conectores pueden usar Dapper parametrizado en un repositorio especializado, documentando por qué no son CRUD genérico y conservando filtros por alias/ruta/actividad/usuario en parámetros.

Definir una regla de combinación explícita y testeable:

1. Leer fuentes Ruta y Flujo aplicables a la tarea activa.
2. Validar origen, configuración y autorización antes de publicar un conector.
3. Resolver duplicados por identificador estable y precedencia documentada; nunca por orden incidental de base de datos.
4. Marcar conflictos de configuración como error controlado y auditable, no seleccionar un destino arbitrario.
5. Aplicar los requisitos configurados; una regla no configurada no se asume satisfecha cuando la política exige obligatoriedad.

Registrar dependencias en la extensión modular `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; la materialización de este cambio es `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`, con `AddWorkflowTerminar(IServiceCollection services, IConfiguration configuration)`.

En `Program.cs` sólo se permite la llamada de alto nivel `builder.Services.Add<Modulo>(builder.Configuration)`; para este módulo, `builder.Services.AddWorkflowTerminar(builder.Configuration)`. Las dependencias concretas permanecen encapsuladas en la extensión; no usar `BuildServiceProvider`, service locator ni un registro monolítico.

## DOCUMENTACION TECNICA

Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente que describa preview, conectores o reglas; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Crear o actualizar la documentación formal en la ruta canónica `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; para este cambio, `Docs/Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/`.

Debe incluir `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `03-Funciones.md`, `04-Contratos.md`, `05-Pruebas.md`, `06-Observabilidad.md` y `09-Riesgos-Y-Compatibilidad.md`. Para el estándar end-to-end complementar con `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.

`03-Funciones.md` debe describir cada función pública con parámetros, retorno, errores, reglas de autorización, fuentes de lectura y la garantía de no escritura. Incluir la tabla de correspondencia entre configuración legacy y propiedades de `ConnectorRuleSet`, además de la precedencia Ruta/Flujo y los casos de conflicto.

## PRUEBAS OBLIGATORIAS

Agregar pruebas unitarias del resolver y validador, y pruebas focales de repositorio/servicio según las convenciones existentes. Cubrir como mínimo:

1. Conectores de Ruta por actividad origen, grupo y ruta efectivos.
2. Conectores de Flujo por actividad origen y usuario fuente permitido.
3. Mezcla Ruta/Flujo, duplicados y precedencia estable documentada.
4. Operación explícita y resolvers Ruta/Flujo sin efectos de terminación en el preview.
5. Usuario autorizado, grupo inválido, usuario fuente restringido y conector alterado desde cliente.
6. Reglas de respuesta, firma, autorización, expediente, copias, balance y Radicación conforme a configuración; anexo sólo con fuente aprobada y, de faltar ésta, bloqueo controlado.
7. Configuración ausente, contradictoria o incompleta como error funcional, sin seleccionar valores por defecto inseguros.
8. Consultas parametrizadas ante valores maliciosos y allowlist para cualquier metadato dinámico.
9. Garantía de lectura: no hay escrituras, eventos, correos, outbox ni actualizaciones de Radicación.
10. `CancellationToken`, mapeo de errores sanitizados y telemetría mínima.

Ejecutar `dotnet build` en la solución o proyectos impactados y `dotnet test` sobre pruebas unit y focales/afectadas. Informar comandos realmente ejecutados, número de pruebas, resultado y limitaciones reproducibles.

## CRITERIOS DE ACEPTACION

- Ruta y Flujo se resuelven desde la tarea activa y el contexto confiable, no desde valores remitidos por el cliente.
- El resultado usa contratos tipados, resuelve origen técnico Ruta/Flujo y expresa reglas de manera declarativa y trazable; no clasifica automáticamente el conector en `Normal`, `Final`, `Automatico` o `Reasignacion`.
- La combinación de fuentes, duplicados, precedencia y conflictos está especificada y cubierta por pruebas.
- El acceso se autoriza en backend y no filtra conectores o detalles a usuarios no permitidos.
- No hay SQL con valores interpolados, código dinámico, dependencias legacy ni efectos de escritura o integración.
- Repositorios aplican `DapperCrudEngine` y `QueryOptions` donde corresponda, y Dapper parametrizado documentado para lecturas compuestas.
- Errores, `AppResponses<T>`, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, OpenAPI/Swagger y observabilidad siguen los estándares indicados.
- La DI es modular y `Program.cs` conserva una única llamada de alto nivel.
- Build, pruebas unit/focales y documentación técnica quedan actualizados.

## ENTREGABLE FINAL

Entregar:

1. Lista de archivos creados o modificados con ruta física y responsabilidad.
2. Contratos `ResolvedTransitionConnector`, `ConnectorRuleSet`, violaciones y resultados de validación.
3. Tabla de correspondencia legacy → propiedad nueva y decisión de precedencia Ruta/Flujo.
4. Catálogo de errores, autorización, sanitización y campos de observabilidad aplicados.
codex5. Resultado de `dotnet build` y `dotnet test`, con pruebas ejecutadas y limitaciones.
6. Enlaces a documentación y diagramas actualizados, riesgos y decisiones pendientes para el Prompt 03.
