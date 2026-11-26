# P-FE — Integrar listado documental, tipología y opciones

Este es el único prompt frontend de la entrega. Ejecutarlo en el repositorio React; backend se trabaja por separado con [P-BE](PROMPT-BE-ACTUALIZAR-LISTADO-DOCUMENTAL-PERMISOS-Y-ACCIONES.md). Sus apartados son tareas internas, no prompts adicionales.

## ROL ESPERADO

Actúa como arquitecto e implementador senior React/TypeScript del workbench documental. Inspecciona componentes, contratos y pruebas existentes antes de editar. Implementa los flujos completos y valida sus resultados. No inventes rutas, permisos, campos del backend, datos de firma ni respuestas de historial. Pregunta las diferencias no resueltas y continúa con el trabajo independiente.

## OBJETIVO

Consumir la API de listado actualizada y mostrar la estructura completa de las opciones autorizadas por backend. Integrar cambio de tipología con GET/PATCH reales y preservar la integridad de tarea/documento/contexto. Completar firma, historial, reemplazo y operaciones de versiones hasta sus puertos/adaptadores para que la integración posterior se limite al transporte y sus pruebas reales.

No modificar backend desde esta ejecución ni reconstruir sus reglas de autorización. No entregar botones vacíos o éxitos simulados como funcionalidades terminadas.

## CONTEXTO Y ENTRADAS OBLIGATORIAS

Raíz React observada: `D:/imagenesda/React/DocuArchiCore.react`. Confirmar raíz, rama/worktree, instrucciones locales, HEAD y cambios existentes. La copia bajo `GestorDocumental` es un antecedente distinto; no basarse en ella para crear otra implementación operacional. No resetear cambios ajenos ni cambiar ramas a ciegas.

Recibir el paquete final de P-BE: contrato/versiones/commits, ejemplos JSON, ActionIds, capacidades, puertos internos, requests/responses, errores, refresco, dependencias de integración y evidencia backend. Si las sesiones no comparten archivos, adjuntar/copiar ese paquete; no depender de memoria de la conversación backend. No incluir credenciales, tokens ni claves. Si falta, solicitarlo y avanzar únicamente en inspección y trabajo que no requiera adivinarlo.

Fuentes del coordinador, accesibles aquí o aportadas como paquete:

- [Exploración completa](../Exploracion/2026-11-24-exploracion-listado-documentos-permisos-por-modulo.md) y [catálogo consolidado](../Exploracion/2026-11-24-candidatos-prompts-backend-frontend-listado-documental.md).
- [Contrato HTTP de tipología](../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md), [integración](../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/13-Integracion-HTTP-Y-E2E.md) y [límite de Gestión de Respuesta](../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md).
- Antecedente frontend del listado operacional: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/06-Documento-Tecnico-Frontend.md`, relativo al coordinador.

No atribuir despliegue a un commit ni a las pruebas históricas. Fijar entorno/versiones reales para comprobar tipología. Identificar SCRUM y carpeta documental propios desde el contexto; si faltan, solicitarlos sin crear tickets ficticios. Las preguntas funcionales pendientes de módulos, eliminación RA y firma RA/COR/MIG se resuelven con el responsable backend/solicitante; no elegir una política desde React.

## ALCANCE Y PUNTOS DE EXTENSIÓN

Inspeccionar y ampliar las fuentes vigentes bajo `src/modules/documentalWorkbench/`:

- `services/listaDocumentosRadicados.service.ts` y cliente DELETE existente.
- `adapters/listaDocumentosQueryPlan.mapper.ts`, `listaDocumentosTable.mapper.ts` y `documentosAction.mapper.ts`.
- `dataSources/listaDocumentosRadicados.dataSource.ts`, `ports/documentalDataSource.port.ts` y tipos documentales existentes.
- `hooks/useDocumentalTableController.ts`, workbench, visor y mecanismo vigente de protección de cambios pendientes.
- Clientes de tipologías existentes en `src/modules/almacenamientoDocumental/services/` y consumidores del catálogo que corresponda.

Confirmar nombres y contratos reales antes de editar. Conservar la organización y componentes de UI del proyecto; no introducir otro workbench, cliente HTTP o sistema de permisos paralelo. No migrar todos los módulos ni construir APIs ejecutoras desde frontend.

## RESTRICCIONES CRÍTICAS

- Backend es autoridad de permisos, propietario real, contexto y restricciones. No comparar usuario/propietario en React ni enviar `EsPropietario`, maestro, claims o capacidades como prueba de autorización.
- Abrir documento no exige permiso funcional, propiedad, firma o estado. Conservar autenticación/resolución técnica y tratamiento de token inválido/caducado.
- `CanDelete=false` no elimina origen ni opciones de tipología, firma, historial o reemplazo autorizadas. DocuArchi conserva sus políticas propias de consulta/eliminación documental.
- Maestro general puede autorizar reemplazo sin permiso normal del módulo. El frontend no aplica otra condición de propiedad ni extiende ese maestro a otras acciones.
- Permiso, elegibilidad y conexión son estados diferentes. Mantener la estructura autorizada con bloqueo o integración pendiente según contrato. No confundir pendientes con denegación o éxito.
- Consulta conserva solo lectura. No habilitar mutaciones por un claim global ni por editar el menú.
- No inventar rutas HTTP para firma/historial/versiones, formatos de certificados ni datos de historial. No usar la consulta de firma o anotaciones como firma con certificado.
- No transformar Gestion de Respuesta en RA para superar un rechazo ni ampliar el PATCH vigente por inferencia.

## TRABAJO INTERNO DEL ÚNICO PROMPT FRONTEND

### 1. Verificar contrato e integrar acciones Dynamic UI

Contrastar el paquete P-BE con los tipos, mappers, datasource y respuesta HTTP real cuando esté disponible. Reportar al backend las diferencias concretas de campos/semántica; no resolverlas inventando un menú o regla local.

Reutilizar el recorrido Dynamic UI → eventos → datasource → adaptador. Consumir grupos/hijos autorizados, iconos, etiquetas, ubicación, confirmación, datos canónicos, capacidades y disponibilidad. Usar un registro explícito de handlers/adaptadores por acción; no reenviar indiscriminadamente toda opción al `/action` existente. Conservar DELETE y visualización ya integrados cuando sus contratos estén verificados.

Preservar ID canónico de almacenamiento, gabinete, radicado, tarea, ruta y origen. No usar RowId `doc-...`, ID del inventario, respuesta de correspondencia o documento del editor en lugar del documento almacenado. Respetar tipos/rangos e integridad de IDs; evitar conversiones que pierdan precisión y no modificar el JSON requerido por el servidor para sortearlo.

Conservar selección, filtros, orden, página y navegación mientras sean válidos. Mantener capacidades por fila con `IncludeConfig=false`; invalidar/reobtener configuración al cambiar contexto o permisos según contrato. Los claims de presentación y `RequiredClaimsAny/All` no sustituyen las decisiones backend ni autorizan una ejecución.

### 2. Cambio de tipología con integración real

Reutilizar la variante GET que consume el módulo y sus parámetros; agregar el cliente/adaptador PATCH faltante. Identificar selección inicial, ID canónico del catálogo, nueva selección, omisión UI y retirada explícita como estados distintos.

Operación vigente: `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`. Verificar contra la versión real de SCRUM-500:

| Dato | Adaptación obligatoria |
|---|---|
| Documento de la fila | ID canónico positivo en ruta; no usar ID de presentación/inventario |
| Gabinete | `NombreGabinete` canónico |
| Contexto | `WORKFLOW` o `RADICACION` acreditados según contrato; no derivar permisos del texto del módulo |
| `IdTareaWorkflow` | `IdTareaWf` positivo de 64 bits en WF; omitir en RA |
| `IdRutaWorkflow` | `IdRutaWf` opcional positivo de 32 bits en WF; omitir en RA |
| Radicado | Obligatorio RA; si se envía en WF debe corresponder a la tarea |
| Dirección RA | `Tipo` opcional `entrante|saliente`; omitir en WF |
| Catálogo | `IdTipologiaDocumental` siempre presente: ID positivo canónico o null explícito de retirada; no usar ID de regla, cero, -1, string numérico u omisión |

No enviar `WorkflowAccessMode`, `VersionContrato`, `SourceModule`, `ResolutionSource`, claims, propietarios o campos de la fila adicionales al PATCH. El convertidor rechaza propiedades ajenas. El GET tiene campos y estados propios (`requiereTipologia`, `unico`, `obligatorio` según variante); ayudan a presentar el selector, no autorizan la escritura. En GET V2, adaptar `tipologias[].id` al ID del catálogo, no al de regla histórica.

Usar la respuesta persistida PascalCase: `IdDocumento`, `NombreGabinete`, `Contexto`, `IdRegistroProduccionDocumental`, `CambioAplicado` y `Clasificacion`. `CambioAplicado=false` con HTTP 200 es válido. En retirada, conservar null explícito de ID/descripción. No componer clasificación solo desde la selección enviada ni confundir ID de Producción con almacenamiento.

Tras resultado confirmado, reconciliar fila/capacidades en el mismo contexto preservando tarea y selección. Si el documento deja de cumplir un filtro, actualizar el listado con el servidor. Cambiar tipología no selecciona/reasigna tarea ni cambia propietario. Evitar que una respuesta tardía de otra tarea altere la actual; cancelar lecturas cuando corresponda y mantener el contexto de la mutación. No reintentar automáticamente un PATCH de resultado incierto: informar y reconciliar mediante lectura compatible.

GR no tiene soporte general de escritura en el PATCH vigente. Aplicar únicamente la elegibilidad y los contextos acreditados por backend; la propuesta del documento 26 no es un contrato implementado. PR/DA/MIG tampoco entran en este PATCH por tener permisos.

### 3. Firma digital preparada

Construir el flujo y confirmación definidos por el contrato P-BE. Los datos requeridos deben provenir de esa definición o de una API verificada; el video antiguo muestra una confirmación cancelada y no permite deducir parámetros de certificado. Mantener separados firma con certificado, anotación de firma y consulta de estado.

Invocar el puerto tipado de firma con identidad canónica. Implementar confirmación/cancelación, preparación, integración pendiente, envío cuando esté conectado, error y resultado/refresco. Con conexión pendiente no llamar un destino inventado, cerrar como éxito o alterar la fila. No presentar una confirmación vacía como flujo completo.

### 4. Historial, restauración y eliminación de versiones

Implementar vista y selección de versiones desde el contrato de historial: carga, vacío, error, selección y capacidad por versión. El historial documental no se sustituye por backups ni versiones del editor. No fabricar filas cuando no hay API conectada; usar dobles exclusivamente en pruebas.

Restaurar/eliminar tienen permisos independientes de lectura y entre sí. Una operación no concede acceso al historial por arrastre. Si el usuario tiene una mutación sin lectura, seguir el mecanismo de selección/preparación expresamente definido por backend; no otorgar lectura localmente. Si falta ese contrato, reportarlo como pendiente real.

La versión elegida se identifica con su ID canónico y capacidades backend; no deducir propiedad de versión desde propietario documental ni decidir restricciones por comparar campos locales. Implementar confirmaciones, puertos independientes y reconciliación después de resultado confirmado. Mantener separadas eliminación de versión y eliminación documental.

### 5. Reemplazo normal y maestro

Implementar un mismo flujo de selección de archivo, validaciones de entrada acordadas, confirmación y adaptador para la capacidad de reemplazo. No suponer formatos admitidos por todos los módulos desde la existencia de una API PDF. Conservar la separación entre reemplazo completo y persistencia de páginas anotadas.

Aceptar la autorización backend por maestro general aunque falte permiso normal del módulo. No enviar propietario ni uso maestro como autoridad; auditoría y atribución corresponden al ejecutor. Conservar protección de cambios pendientes del visor y las interacciones vigentes de guardado.

Implementar archivo inválido, cancelación, integración ausente, ejecución, error y reconciliación sin cambios optimistas falsos. Antes de conectar el ejecutor existente, exigir evidencia backend de H03: autorización de destino y separación de actor, propietario original y uso maestro en los recorridos PDF. Una prueba con doble del adaptador no acredita esa corrección.

### 6. Adaptadores y manejo de concurrencia comunes

Centralizar contratos/adaptadores de las operaciones, reutilizando el puerto/datasource existente. Tipar entrada, resultado, cancelación, error y refresco. Cuando esté pendiente una API, dejar el flujo desarrollado hasta ese puerto y su disponibilidad explícita. No usar implementaciones de prueba que respondan éxito en producción ni handlers vacíos como entrega.

Conservar los guards de cambios pendientes y evitar envíos duplicados desde UI. No prometer idempotencia de APIs que no la acrediten. Manejar respuestas tardías, cambio de tarea/contexto, error de red y resultado de escritura incierto sin inventar persistencia ni reintentar automáticamente.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumo y presentación de respuestas existentes y del contrato aditivo entregado por P-BE. Este prompt no modifica controllers, persistencia, middleware ni contratos de error backend.

Aplicar al consumo la [norma ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): preservar `Code`, `UserMessage` y `RequestId` en mapeos y presentación compatible; no reemplazarlos por un error genérico que borre su causa pública disponible. Respetar `message`, casing y estados HTTP de cada contrato, incluido el no-op 200. Mostrar mensaje funcional y referencia de correlación según componentes vigentes. El diagnóstico seguro debe permanecer observable en Network; si se incorpora Console, definir su tratamiento seguro explícitamente.

No mostrar `ex.Message` crudo, SQL, rutas, stack traces, datos personales/documentales o secretos. No registrar tokens, passwords, connection strings ni contenido documental. No asumir que un fallo técnico es permiso denegado. Comprobar 401/403, conflicto funcional, validación, fallo de red, cancelación y escritura incierta sin exponer información sensible.

Las garantías de propagación entre capas, sanitización antes de truncar, correlación backend y Production corresponden a P-BE y su evidencia `architecture-review.json.apiErrorReview`. Frontend verifica el contrato observado; no declara cumplimiento backend por renderizar campos. Cualquier diferencia se devuelve al responsable backend con evidencia sanitizada y versión del contrato. No ampliar este prompt a una migración de APIs existentes.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Identificar scripts y herramientas reales del repositorio; ejecutar build, verificación de tipos y pruebas unit/focales pertinentes, pruebas de componentes/adaptadores y E2E de integración real de tipología. Hacer inventario local E2E y reutilizar el arnés existente; si se utiliza el coordinador, revisar `Tools/e2e-agent/`, o registrar justificación de la alternativa. No inventar comandos/resultados ni agregar una nueva tarea CI por este prompt.

| Caso | Evidencia exigida |
|---|---|
| Todas las autorizaciones aplicables | Menú/grupos completos desde Dynamic UI; adaptación real de la respuesta backend |
| Sin borrar pero con tipología/firma/historial/reemplazo | Contexto y opciones correspondientes se conservan |
| Abrir propio/ajeno/firmado o estado restrictivo para mutación | Apertura sin permiso funcional ni comparación de propietario |
| Solo maestro general | Reemplazo disponible según decisión backend sin exigir normal ni conceder otras acciones |
| Integración ausente | Flujo y contrato desarrollados, pendiente visible, ninguna llamada inventada o éxito falso |
| Historial y permisos parciales | Carga/vacío/error, selección canónica, confirmaciones y operaciones independientes |
| Archivo de reemplazo inválido/cancelado | Validación y cancelación sin cambios falsos |
| Contexto/tarea cambia durante respuesta | No altera otra tarea ni reutiliza un menú obsoleto; conserva guards y navegación |
| `IncludeConfig=false`, filtros, orden, página y refresco | Conserva coherencia de filas/configuración y capacidades |
| Tipología GET/PATCH reales | ID/JSON exactos, asignación, retirada permitida/prohibida, no-op y clasificación persistida |
| Backend rechaza por permiso/firma/expediente/unicidad o estado | Error compatible sin forzar contexto ni indicar cambio aplicado |
| PATCH con resultado incierto | Sin reintento automático ni éxito optimista; tratamiento y reconciliación compatibles |
| Demás acciones hasta adaptador | Recorrido componente → datasource → adaptador con cancelación, denegación, fallo, éxito del doble y respuesta tardía |

Los dobles deben corresponder al contrato P-BE y permanecer en pruebas. Identificar por acción pruebas reales frente a simuladas y conexiones aún pendientes. Tipología no se cierra únicamente con mocks ni con pruebas históricas del backend. Si no existe acceso al entorno, informar el bloqueo de integración real; no declararla completada.

## DOCUMENTACIÓN TÉCNICA Y EVIDENCIA

Ubicar documentación existente y actualizar documentación existente afectada conservando antecedentes y enlaces. Usar la estructura documental vigente del repositorio frontend y una carpeta propia identificada por el SCRUM real. La referencia del coordinador es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; esos segmentos son plantilla y no autorizan crear SCRUM-000 ni forzar una reorganización documental React. Coordinar el enlace al contrato backend en lugar de copiar documentación histórica sin control de versión.

Documentar resumen, cambios, componentes/funciones y parámetros/retorno/errores, pruebas, contrato consumido y guías de integración. Para el paquete del coordinador relacionar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` o sus equivalentes locales existentes. Incluir flujos/diagramas que ayuden a describir acciones, cambios de contexto y adaptadores, contrastados con código real.

Aplicar [DOC-01 a DOC-08](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) donde se adopte la política local; distinguir su cobertura C#/Roslyn de la evidencia React, que requiere símbolos y verificaciones propios. No afirmar validación Roslyn de TypeScript ni añadir contratos que el validador no soporte. [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md) es norma C# para el backend: este prompt no modifica métodos C# ni ordena traducir identificadores públicos React. En traspasos backend enlazar ERR/LEG/DOC y exigir evidencia por su alcance real.

Registrar archivos/commits frontend y backend utilizados, contrato/versiones, comandos reales y resultados, capturas o trazas sanitizadas cuando aporten evidencia y limitaciones. La revisión textual de este prompt, build o capturas no sustituyen pruebas funcionales ni evidencia backend. Conservar evidencia local sin tokens o contenido documental sensible.

## ENTREGABLE FINAL

Workbench integrado con el catálogo backend; cambio de tipología real y probado manteniendo tarea/contexto; firma, historial, versiones y reemplazo completos hasta sus adaptadores. Informar contrato recibido, archivos/commits, comandos/resultados, diferencias devueltas a backend y conexiones pendientes concretas. Para una acción declarada preparada, lo restante debe ser conectar/mapear el transporte de su API y ejecutar pruebas reales, sin diseñar después permiso, formulario o selección que se omitieron aquí.
