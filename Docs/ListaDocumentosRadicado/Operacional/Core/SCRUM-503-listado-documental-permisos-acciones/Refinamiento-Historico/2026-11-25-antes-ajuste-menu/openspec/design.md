## Context

- Jira issue key: SCRUM-503
- Jira summary: P-BE — Actualizar listado documental, permisos y acciones
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-503

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-34dbe999904e04f88a30104f3ed1daaa Fuente: Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-ACTUALIZAR-LISTADO-DOCUMENTAL-PERMISOS-Y-ACCIONES.md # P-BE — Actualizar listado documental, permisos y acciones

Este es el único prompt de implementación backend de esta entrega. Sus apartados son tareas internas; no requieren ejecutar otros prompts de arquitectura o backend. Se ejecuta en el coordinador y sus repositorios backend relacionados. El frontend se trabaja por separado con [P-FE](../../../Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FE-INTEGRAR-LISTADO-DOCUMENTAL-TIPOLOGIA-Y-OPCIONES.md), usando el contrato final entregado aquí.

## ROL ESPERADO

Actúa como arquitecto senior e implementador .NET conocedor del dominio documental. Investiga el código y los contratos vigentes antes de editar. Ejecuta el alcance confirmado, sus pruebas y documentación; consulta las decisiones funcionales que sigan pendientes y continúa con el trabajo independiente. No inventes permisos, endpoints, columnas, concesiones, identidades, resultados de pruebas o compatibilidades.

## OBJETIVO

Actualizar integralmente la API existente que lista documentos para que conserve el contexto autorizado, valide capacidades en backend y devuelva la estructura completa de las opciones autorizadas. Garantizar compatibilidad real con cambio de tipología de SCRUM-500 y la integridad del listado de tareas/documentos. Para las demás acciones, implementar permisos, evaluación, preparación, contratos y puntos de integración; su conexión posterior no debe exigir reconstruir menús, decidir propiedad o diseñar permisos omitidos.

No modificar React en esta ejecución. Entregarle una especificación suficiente y contrastada con el JSON realmente servido. No crear una API paralela de listado ni duplicar el escritor de tipología.

## CONTEXTO Y FUENTES OBLIGATORIAS

Coordinador: `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore`. Leer las instrucciones aplicables del checkout de ejecución. Referencias:

- [Exploración completa y sus aclaraciones](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/2026-11-24-exploracion-listado-documentos-permisos-por-modulo.md). Leerla completa, incluidas las decisiones posteriores a las matrices originales, que deben conservarse literalmente.
- [Catálogo consolidado en dos prompts](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/2026-11-24-candidatos-prompts-backend-frontend-listado-documental.md).
- [Esquema real de perfiles](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/Evidencias/2026-11-24-esquema-real-permisos.json), [firma por gabinete](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/Evidencias/2026-11-24-esquema-real-firma-gabinete.json), [grupos](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/Evidencias/2026-11-24-esquema-real-permisos-grupo.json) y [contraste de metadata](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/Evidencias/2026-11-24-contraste-esquema-matriz-permisos.json).
- [Eliminación WF en legado](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/Evidencias/2026-11-24-eliminacion-documental-workflow-legado.json) y [diferencia RA de propiedad](../../../Docs/Architecture/ListaDcoumentosRadicado/Exploracion/Evidencias/2026-11-24-eliminacion-documental-radicacion-propiedad.json).
- [Contrato HTTP SCRUM-500](../../../Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md), [integración HTTP](../../../Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/13-Integracion-HTTP-Y-E2E.md) y [propuesta GR](../../../Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md).
- Antecedentes del listado: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/` y `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-205-Arquitectura.md`, relativos al coordinador.

Las evidencias son antecedentes de una revisión, no certificación del entorno actual. Fijar los HEAD, cambios locales, ramas/worktrees y versiones realmente utilizadas. No resetear cambios ajenos ni cambiar ramas a ciegas. El controller SCRUM-500 se inspeccionó en un worktree; no asumir que existe en la rama principal o que está desplegado. Resolver esta dependencia sin alterar su cierre histórico ni atribuirle esta implementación.

## ALCANCE, REPOSITORIOS Y RUTAS

Inspeccionar antes de extender las siguientes fuentes relativas al directorio padre del coordinador:

| Repositorio | Componentes a revisar y modificar cuando lo exija el alcance |
|---|---|
| `MiApp.Services` | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/`, `Service/GestorDocumental/ContextoDocumental/`, `Service/GestorDocumental/TipologiasDocumentales/Actualizacion/`, políticas de eliminación existentes y `Service/Seguridad/Autorizacion/` |
| `MiApp.Repository` | `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/`, repositorios de contexto/propiedad, perfiles y permisos por gabinete |
| `MiApp.DTOs` | DTOs existentes de listado, `DTOs/UI/MuiTable/DynamicUiTableDtos.cs` y contratos de actualización de tipología |
| `MiApp.Models` | Modelos de perfiles y permisos ya acreditados; agregar únicamente lo necesario y compatible |
| `DocuArchi.Api` | Controllers actuales del listado y sus acciones, DELETE existente, frontera HTTP y composición modular |
| Coordinador | Pruebas de integración, documentación y evidencias propias del nuevo SCRUM |

Resolver los nombres de archivos y firmas desde las fuentes, no desde supuestos. Para componentes nuevos respetar la estructura existente y el patrón `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/` y `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`. Esos segmentos son convenciones, no carpetas literales por crear.

Mantener Controller → Service/caso de uso → Repository. Controllers con `[ApiController]`, `[Authorize]` y contrato `AppResponses<T>` existente: no SQL, no acceso directo a repositorios; delegar a service. No migrar respuestas alternativas existentes solo para imponer un envoltorio. Persistencia parametrizada mediante la infraestructura vigente `DapperCrudEngine` y `QueryOptions`, respetando transacciones existentes; no introducir Entity Framework ni concatenar datos del cliente en SQL.

Reutilizar DI modular. La convención para extensiones nuevas es `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; preferir ampliar la extensión existente. `Program.cs` conserva llamadas de alto nivel como `builder.Services.Add<Modulo>(builder.Configuration)`, con los nombres reales del módulo. No agregar allí registros dispersos. Actualizar Swagger/OpenAPI con request, response, estados HTTP y ejemplos reales de los contratos afectados.

## DECISIONES PENDIENTES: CONSULTAR SIN ADIVINAR

Primero comprobar si estas decisiones ya fueron respondidas en el contexto de ejecución. Si no, plantearlas juntas y no modificar su comportamiento dependiente hasta recibir definición:

1. **Alcance operacional:** ¿incorporar ahora resolvers independientes de Producción, DocuArchi y Migración? El listado inspeccionado resuelve WF/RA; el alias transitorio `PRODUCCION` hacia RA no implementa Producción independiente. Separar emisión JWT por módulo de soporte operacional efectivo.
2. **Eliminar documentos ajenos en RA:** resolver la diferencia entre API actual normalizada a Producción, recorrido legado con propietario/maestro WF o una política RA explícita. Documentar la alternativa confirmada y su compatibilidad.
3. **Firma RA/COR/MIG:** confirmar habilitación y fuente de concesión explícita o su exclusión de esta entrega. No concederla por acceso al contexto ni por resolver mediante Workflow.

Historial de versiones y maestros adicionales requieren caracterizar fuentes, semántica y códigos. Investigar una concesión equivalente; si no existe o la decisión no está aprobada, presentar la propuesta concreta y consultar antes de crear/conceder. No ocultar esta falta como una API pendiente de transporte. No reabrir las decisiones funcionales ya aprobadas abajo.

Identificar el SCRUM real y base de implementación desde el contexto. No fabricar tickets ni adoptar SCRUM-405/500 como dueño de cambios nuevos. Si falta el identificador necesario para formalizar la implementación, solicitarlo; avanzar en investigación y definición que no dependan de él. No publicar, desplegar o aplicar concesiones a usuarios como efecto de este prompt sin el flujo autorizado del cambio.

## RESTRICCIONES CRÍTICAS

- Abrir documento no exige permiso funcional, propiedad, estado ni ausencia de firma. Conservar autenticación, resolución técnica del archivo y vínculo/caducidad del token existentes. No agregar `pdf.view` como barrera.
- Las demás opciones requieren autorización correspondiente en backend, incluido consultar historial. Las políticas propias DocuArchi de consulta/eliminación documental se consumen; no redefinirlas mediante claims nuevos.
- El backend obtiene actor, propietario real y contexto desde fuentes confiables. No confiar en capacidades, propietario, usuario, maestro o módulo enviados por cliente como prueba de autoridad. Un contexto solicitado debe acreditarse en servidor.
- `SOURCE_MODULE` y `Meta.SourceModule` no dependen de `CanDelete`. Ninguna acción restringida concede las otras por arrastre.
- Maestro general de reemplazo aplica a WF/RA/COR/PR/DA/MIG autorizados, permite archivos ajenos y no exige el permiso normal del módulo. Conserva las demás restricciones. Consulta no admite mutaciones ni con maestro.
- No convertir `gd.ver.version.*` agregados en permisos específicos o maestros. Mantener su compatibilidad para consumidores existentes sin ampliar autoridad de los nuevos contextos.
- Una API ejecutora desconectada no oculta la estructura de una opción autorizada. Separar autorización, elegibilidad y disponibilidad; no presentar éxito ni ejecutar un destino inventado.
- Evaluar capacidades es lectura: no invocar PATCH, escritores VB, preparadores SQL/XML, auditorías de mutación o gestión física para pintar el menú.
- No implementar escritores de firma, historial, restauración o versiones dentro del listado. No ampliar por inferencia el PATCH de tipología ni el catálogo de módulos soportados.

## TRABAJO INTERNO DEL ÚNICO PROMPT BACKEND

### 1. Fijar contrato y matriz de fuentes

Definir el contrato aditivo sobre Dynamic UI existente antes de materializarlo. Usar `MenuActions`, `RowActions`, `CellActions`, `Children`, `UiActionDto` y `DynamicUiActionRequestDto`; revisar consumidores y serialización. Fijar ActionIds estables, nombres JSON definitivos, contexto canónico, confirmaciones, parámetros, resultados/errores, comportamiento de refresco y adaptadores lógicos.

Separar permiso, elegibilidad de documento/versión y estado de conexión. `CanReplace` no puede ocultar una opción autorizada por falta de conexión. No aprobar nombres candidatos como `Meta.Capabilities` sin diseñarlos y contrastarlos. Distinguir configuración y solo filas de `IncludeConfig`, incluidos cambios de contexto y permisos. No requerir precargar archivos, certificados o todo el historial al listar.

Para cada acción entregar contrato interno de entrada/salida, cancelación/error, identidad de versión cuando corresponda y punto de integración sustituible. Una ruta HTTP externa solo se publica si está verificada. Los contratos internos pendientes de transporte son especificaciones explícitas, no APIs declaradas existentes. Cerrar los datos e interacción necesarios ahora; no diferirlos a la conexión futura.

### 2. Proteger contexto y relación documental

Corregir H01: el repositorio fija `ENLASE` desde el contexto autorizado y luego `StructuredFilters` puede sobrescribir ese campo. Mantener el predicado de seguridad independiente de filtros de usuario, incluyendo los aliases/casing que realmente admita la implementación. Verificar filas y total de paginación frente al cruce entre radicados del mismo gabinete.

Preservar ID canónico de almacenamiento, gabinete, radicado, tarea, ruta y origen en todas las respuestas aplicables aunque borrar esté denegado. No confundir RowId visual, inventario, registro de Producción o respuesta de correspondencia con el documento almacenado. Conservar consulta/operacional, `documentsOnly`, selección, orden y paginación.

### 3. Permisos, metadata y JWT verificables

Construir una matriz código → flag/concesión → tabla → identidad → lector → builder → inicio de sesión → JWT validado → política consumidora. Reutilizar:

| Tabla | Fuentes acreditadas |
|---|---|
| `permisos_usuario_workflow` | `UTIL_WF_UPDATE_TIPOLOGIA`, `FIRMA_DIGITAL_DOCUMENTO_WF`, versiones `UTIL_VER_WF_*` y maestros WF correspondientes |
| `perfilar_usuario_radicador` | `UTIL_RA_UPDATE_TIPOLOGIA`; versiones RA provienen del perfil GD |
| `remit_dest_interno_perfil_produccion` | Quince flags normales de versiones RA/COR/PR/DA/MIG, maestros generales, firma GD, tipología PR/MIG y eliminación documental existente |
| `permisos_usuarios_gabinetes` | Firma DA `FIRMA_DIGITAL_DOCUMENTO_DA` y políticas por gabinete; no convertir su ámbito en concesión universal |

Conservar códigos existentes de tipología/firma/WF. Materializar los códigos granulares propuestos de la exploración desde el flag exclusivo correspondiente, sin duplicar columnas:

| Ámbito | Prefijo de flags | Familia de códigos normales |
|---|---|---|
| WF | `UTIL_VER_WF_` | `wf.ver.version.reemplazar/restaurar/eliminar`, existentes |
| RA | `UTIL_VER_RA_` | `ra.ver.version.reemplazar/restaurar/eliminar` |
| COR | `UTIL_VER_COR_` | `gcor.ver.version.reemplazar/restaurar/eliminar` |
| PR | `UTIL_VER_PR_` | `gd.produccion.ver.version.reemplazar/restaurar/eliminar` |
| DA | `UTIL_VER_DA_` | `da.ver.version.reemplazar/restaurar/eliminar` |
| MIG | `UTIL_VER_MIG_` | `gd.mig.ver.version.reemplazar/restaurar/eliminar` |

Las barras resumen tres códigos separados, no un claim literal. Sufijos físicos: `REMPLAZA_VERSION_DOCUMENTO`, `RESTAURA_VERSION_DOCUMENTO_GABINETE`, `ELIMINA_VERSION_DOCUMENTO`. Flag normal 1 emite únicamente su código normal. Emitir `gd.ver.master.version.reemplazar` exclusivamente desde `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO` del perfil GD; mantener `wf.ver.master.version.reemplazar` separado. Conservar la distinción entre `UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO` y `UTIL_VER_MIG_REMPLAZA_VERSION_DOCUMENTO`.

Conciliar las ocho divergencias acreditadas de metadata con esquema/modelo/builder, sin extender la afirmación a todo el catálogo histórico. Ejemplo: `gd.doc.eliminar.registro` usa `ELIMINA_DOCUMENTOS`, no crear `GA_ELIMINA_DOCUMENTOS` para satisfacer metadata incorrecta. Verificar selección del perfil GD más reciente y relaciones de identidades reales.

Seguir `InicioModuloGestorL`, `IncioModuloWorkflowL`, `PermissionClaimsOrchestrator` y `TokenService`. Inicio directo WF se inspeccionó sin perfil GD: modificar solo su builder no garantiza el maestro general en ese token. Resolver la concesión por servidor sin importar indiscriminadamente derechos de otros perfiles. El proveedor administrativo filtra `ADM_`; insertar códigos documentales en `adm_permiso` no resuelve la emisión actual.

Verificar un claim `perm` y varios, token firmado/validado, renovación realmente disponible y obtención de token nuevo tras cambios. No asumir actualización de JWT emitidos ni inferir maestro desde un agregado antiguo. Fuentes de historial/firma pendientes no se emiten por defecto y no permiten declarar cobertura completa. Comprobar esquema del entorno antes de cualquier migración propuesta; no repetir los ALTER de tipología SCRUM-500 ni aplicar DDL/concesiones reales como parte de las pruebas.

### 4. Políticas de lectura, propietario y maestros

Implementar evaluación independiente por acción reutilizando políticas existentes. Resolver desde backend actor JWT, propietario del archivo, propietario de versión y propietario efectivo de tarea/radicado como identidades diferentes. Caracterizar las restricciones de cada operación, incluidas firma, expediente, versionamiento, versión activa y relaciones aplicables; no copiar indiscriminadamente la política de reemplazo a restaurar/eliminar.

Reemplazo normal requiere permiso del módulo y propiedad, salvo excepción WF aplicable. Maestro WF de reemplazo solo exceptúa propiedad en WF con permiso normal. Maestro general constituye la vía alternativa sin normal del módulo, con contexto y restricciones vigentes. No concede tipología, firma, restauración o eliminación. Si el legado reutiliza el maestro WF como excepción de propiedad en restauración, caracterizar esa excepción con su permiso de restaurar; no convertirlo en concesión de la acción.

Distinguir autorización del contexto/documento de elegibilidad de una versión aún no cargada o seleccionada. No revelar datos del propietario en motivos. Un fallo técnico de evaluación no equivale a permiso concedido ni a una denegación funcional conocida.

Eliminación WF: caracterizar propiedad o `MASTER_ELIMINA_GABINETE_WORKFLOW` del legado frente al maestro UG y login de la regla moderna. No crear un permiso normal WF por su ausencia. RA: aplicar exclusivamente la decisión confirmada sobre la diferencia descrita. Preservar las políticas propias DocuArchi y el pipeline/DELETE existente; no sustituirlo por `/action`. Mantener restricciones de documento principal, tarea/relaciones, inventario, expediente y firma que realmente correspondan. No copiar guards VB defectuosos ni validadores históricos que escriben.

### 5. Elegibilidad de tipología compatible con SCRUM-500

Reutilizar `wf.documentos.cambiar-tipologia` y `ra.documentos.cambiar-tipologia`. El acceso al listado no acredita la elegibilidad de escritura: extraer/reutilizar el núcleo de política correspondiente como lectura sin ejecutar preparadores transaccionales ni una mutación ficticia. El PATCH mantiene su revalidación transaccional de contexto, propietario efectivo, selección y restricciones. No duplicar el escritor, recuperación o auditoría existentes.

Contrato vigente de integración: `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`. Revalidar controller/DTO/convertidor y contrato en el checkout que vaya a ejecutarse. Solo admite `Contexto=WORKFLOW|RADICACION`; no enviar `WorkflowAccessMode`, `VersionContrato`, `SourceModule`, claims o propietarios. GET y PATCH tienen contratos distintos.

- ID de ruta: almacenamiento canónico positivo. `NombreGabinete`: canónico y obligatorio.
- WF: `IdTareaWf` positivo de 64 bits; `IdRutaWf` opcional positivo de 32 bits. Si se envía `Radicado`, debe coincidir. No enviar `Tipo` de RA.
- RA: `Radicado` obligatorio; `Tipo` opcional `entrante|saliente`; omitir referencias WF.
- `IdTipologiaDocumental` siempre presente: ID positivo del catálogo canónico o null explícito de retirada condicionada. Omitir, cero, -1, strings numéricos o ID de regla histórica no son equivalentes.
- Respetar respuesta persistida PascalCase, `CambioAplicado=false` válido y clasificación null de retirada. No-op no debe producir auditoría funcional de cambio.

GR no está incorporado al contrato de escritura general: el documento 26 es propuesta. No forzar `RADICACION`, ampliar estados WF ni ignorar el convertidor para superar un rechazo. PR/DA/MIG tampoco entran en ese PATCH por disponer de un claim. Conservar tarea activa y sus referencias: cambiar tipología no selecciona/reasigna tarea, cambia propietario o altera otros documentos. Recalcular capacidades sin escrituras de listado.

### 6. Estructura y preparación de todas las acciones

Entregar descriptores completos de abrir, tipología, firma, historial, reemplazo, restaurar/eliminar versión y eliminación documental según autorización/contexto. Firma/historial/reemplazo no dependen de que haya acciones de borrado. El maestro general por sí solo debe producir estructura de reemplazo. Permiso con restricción incumplida conserva la estructura y motivo seguro; conexión ausente conserva la opción con ejecución pendiente.

Preparar y despachar hacia adaptadores con datos canónicos y contratos explícitos. Conservar las integraciones existentes verificadas; no enviar toda acción al `/action` actual, que no ejecuta las nuevas operaciones. Retirar la exposición de Agregar que responde `added` sin persistencia, sin construir una API de carga nueva fuera del alcance. No simular éxitos en producción ni usar dobles fuera de pruebas.

Historial requiere permiso de lectura propio; restaurar/eliminar versiones no conceden lectura ni se conceden entre sí. El backend debe poder evaluar la versión elegida cuando sea necesaria, sin certificar elegibilidad con datos del frontend. Conservar el contrato de solo filas y refrescar configuración cuando cambien contexto o permisos.

H03 es dependencia obligatoria antes de conectar ejecución real del reemplazo: la API debe revalidar destino/propiedad/permisos y auditar por separado actor, propietario original y uso efectivo del maestro, tanto PDF completo como páginas anotadas. No certificar esa corrección desde pruebas del listado. Si se incluye corregir el ejecutor, acordar alcance y evidencia propios; si no se incluye, conservar su conexión pendiente explícita. La misma regla de revalidación se exige a las futuras APIs ejecutoras; no atribuirles cumplimiento por este prompt.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: contrato y preparación de acciones del listado, sus respuestas HTTP y errores afectados. Aplicar [ERR-01 a ERR-08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas. Si se justifica una frontera nueva, identificarla como API nueva con evidencia propia. No ordenar una migración general de APIs existentes.

Antes de editar, inspeccionar consumidores, serializadores, resolución de HTTP status y puntos de pérdida de causa. Reutilizar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` o su equivalente acreditado, sin fabricar infraestructura paralela. En AppResponses conservar `errors[].Code` estable, `errors[].UserMessage` funcional, significado de `message` y `meta.RequestId`. Publicar diagnóstico técnico disponible y sanitizado con etapa `Stage`, operación `Operation`, `TechnicalCode` y `TechnicalDetail` en el mecanismo compatible; no inventar datos desconocidos ni repetir un genérico como causa. Documentar contratos alternativos equivalentes y sus pruebas.

Preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluidos resultados fallidos sin excepción. Separar causa principal de fallos secundarios de compensación/rollback. Exigir sanitización antes de truncar: no exponer `ex.Message` crudo, `ex.ToString()`, SQL, secretos, rutas absolutas, stack traces o datos personales/documentales. Usar descripciones controladas cuando el proveedor no permita limpieza segura.

Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Mantener diagnóstico público seguro disponible en Production y visible en Network sin depender de stdout, Development o páginas de excepción. Console requiere comportamiento frontend explícito y no se promete automáticamente.

Inspeccionar código y ejecutar pruebas de contrato y respuesta HTTP serializada, sanitización antes de truncar, propagación de causa, compatibilidad y correlación observable en Production. Cubrir causas conocidas/desconocidas, resultado fallido sin excepción y compensación cuando exista. Verificar consumidores, `message`, Code y HTTP status existentes. Registrar `architecture-review.json.apiErrorReview` con scope/reason y exactamente ERR-01..08 cuando aplique, explicación observada, código/prueba/resultado con hashes, comando real y outcome conforme a la norma. Pendientes no permiten declarar cumplimiento. Ni build ni PASS de prompt-review sustituyen esta evidencia. Incluir estas obligaciones, rutas y commits revisados en todo traspaso a repos hermanos.

## LEGIBILIDAD DE FUNCIONES C#

LEG-NORMA: Aplicar [LEG-01 a LEG-08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) a funciones C# de producción nuevas y modificadas.

LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.

LEG-ALCANCE: Mantener Async cuando corresponde, sin renombrado general del histórico intacto. Revisar consumidores antes de modificar firmas.

LEG-XML: Documentar con XML útil encima de métodos públicos y privados, firmas de interfaces y constructores explícitos incluidos primarios. Exigir summary del propósito/comportamiento, param reales no vacíos por parámetro y returns significativo cuando aplica. Describir errores y efectos reales; no inventar excepciones ni agregar returns a constructores/void.

LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio.

LEG-EVIDENCIA: Inspeccionar código y registrar revisión semántica por miembro y hash SHA256 vigente en `architecture-review.json.codeReadabilityReview`. Un PASS textual no acredita significado ni comportamiento. Adoptar `code-readability-policy: v1` en los artefactos propios del cambio cuando corresponda al flujo local.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Preparar inventario local E2E: revisar `Tools/e2e-agent/` y los recorridos existentes; registrar reutilización o justificación de la alternativa antes de crear otro arnés. Ejecutar build, unit y pruebas focales/contractuales de las áreas modificadas, además de integración HTTP. Fijar comandos reales según la solución/proyectos inspeccionados; no inventar resultados ni repetir toda la batería sin motivo.

| Caso | Resultado exigido |
|---|---|
| Filtro intenta sustituir ENLASE | No cruza radicados; filas y total permanecen en el contexto autorizado, en ambas fachadas aplicables |
| `CanDelete=false` y tipología permitida | Origen conservado, estructura de tipología presente y elegibilidad correcta |
| Apertura de propio/ajeno, firmado o estado bloqueado para mutación | Conserva apertura sin permiso funcional; fallos técnicos siguen su contrato |
| Todas las autorizaciones aplicables | JSON completo de firma/historial/reemplazo/tipología y operaciones de versión; no solo flags |
| Permiso ausente o exclusivo de otro módulo | No concede esa acción; llamada directa al ejecutor integrado revalida |
| Maestro general sin normal, documento ajeno | Autoriza reemplazo donde exista contexto operacional acreditado; no concede otras acciones |
| Maestro WF sin general | Solo excepción WF con permiso normal correspondiente; no se expande a otros módulos |
| Firma/expediente/estado o contexto inválido | Mantiene las restricciones no exceptuadas y distingue bloqueo de falta de permiso |
| Consulta con maestro | No admite mutaciones |
| Historial solo lectura y permisos parciales de versión | Sin mutaciones por arrastre; se evalúa la versión canónica seleccionada |
| Perfil 0/1/ausente, inicios Gestor/WF, token nuevo/renovación | Matriz JWT verificada hasta token firmado y validado, incluso uno/varios `perm`; sin claves/tokens en evidencia |
| API específica desconectada | Descriptor y preparación presentes; ejecución pendiente y ningún éxito falso |
| Evaluación de capacidades | Ninguna escritura SQL/archivo/auditoría funcional; motivos seguros |
| `IncludeConfig` y cambio de contexto/permisos | Configuración y filas compatibles; ningún menú obsoleto actúa como autoridad |
| Tipología listado/GET/PATCH reales | Asignación, retirada permitida/prohibida, no-op, firma/expediente/unicidad y errores compatibles; identidad/tarea intactas |
| Escritura de tipología denegada o estado cambió | Sin mutaciones ni reasignación; diagnóstico compatible, sin forzar otro contexto |
| JSON PATCH inválido | Omisión/null/positivo, propiedades ajenas, tipos/rangos, contexto y 401/403 según contrato vigente |

Distinguir pruebas con API real, dobles de contrato y casos no ejecutados. Los flags de seis ámbitos no prueban resolvers operacionales inexistentes. Si alguna combinación incluida mantiene una fuente/política pendiente, informar cobertura incompleta; no marcar entrega terminada solo por denegarla.

## DOCUMENTACIÓN TÉCNICA Y TRASPASO AL FRONTEND

Ubicar documentación existente y actualizar documentación existente afectada mediante enlaces y notas de compatibilidad. Conservar implementación nueva, contratos, pruebas y evidencias en carpeta propia del SCRUM confirmado. Convención: `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; reemplazar segmentos y `SCRUM-000` por los reales, nunca crear un ticket ficticio. Mantener antecedentes SCRUM-205/405/500 separados.

Entregar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `02-Modelo-De-Requerimientos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md`, conservando formatos ya adoptados cuando sean equivalentes. Documentar funciones, parámetros, retorno, errores y dependencias reales.

Adoptar `documentation-local-policy: v1` en los artefactos propios aplicables y aplicar [DOC-01 a DOC-08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): delimitar fuentes/contexto/exclusiones; validar inventario y firmas con Roslyn; relacionar endpoints/DTOs, autorización global, validadores y casos reales. Mantener `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md` y diagramas adicionales necesarios con símbolos reales y llamadas de firma exacta. Crear contratos locales de documentación del cambio y ejecutar el validador local; corregir hallazgos y registrar comandos/resultados/sourceDigest. No añadir tareas a CI ni declarar fidelidad funcional completa por consistencia documental. No reutilizar PASS con hashes distintos.

El paquete para frontend debe incluir:

1. Documento de contrato final, JSON serializado representativo y versión/commits de API/listado y SCRUM-500 utilizados.
2. Requests, responses y estados de cada acción: sin permiso, bloqueo, preparación, integración ausente, resultado/error y refresco; tabla de ActionIds y puertos internos.
3. Mapeo listado → catálogo GET → PATCH de tipología: ID canónico, `IdTareaWorkflow` → `IdTareaWf`, `IdRutaWorkflow` → `IdRutaWf`, null/no-op y respuesta persistida.
4. Matriz permisos/fuentes/maestros y campos que frontend solo presenta; declarar expresamente que no acredita propiedad ni autoridad.
5. APIs reales verificadas frente a adaptadores pendientes; precondiciones H03 para conectar reemplazo. Datos y flujos necesarios deben estar cerrados para las combinaciones incluidas.
6. Base URL/configuración no secreta del entorno cuando exista, procedimiento de autenticación mediante mecanismos vigentes sin adjuntar credenciales, limitaciones y evidencia.

En cada traspaso a repos hermanos incluir explícitamente las rutas de [ERR](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [OPSXJ_BACKEND_RULES](../../context/OPSXJ_BACKEND_RULES.md), las obligaciones aplicables, commits revisados y rutas de evidencia. No asumir herencia de AGENTS del coordinador.

## ENTREGABLE FINAL

API implementada y probada con contrato aditivo, permisos/capacidades verificables, tipología compatible con SCRUM-500 y demás acciones preparadas. Informar archivos/repos/commits, decisiones confirmadas, comandos y resultados reales, diferencias de compatibilidad, conexiones pendientes y paquete exacto que debe recibir P-FE. No declarar completa una combinación sin fuente/política/contrato ni certificar una API ejecutora no revisada. La validación textual de este prompt no certifica la implementación. OPSXJ-MANAGED-END:opsxj-prompt-34dbe999904e04f88a30104f3ed1daaa

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-503-p-be-actualizar-listado-documental-permi.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |

## Refinamiento estático de SCRUM-503

La sección anterior conserva el estado de composición pendiente: el estado inicial de hermanos es traceability_only y no equivale a un plan funcional ejecutado. Q-01 incluye Producción, DocuArchi y Migración; Q-02 conserva la regla actual de eliminación RA; Q-03 aprueba firma propia RA/MIG/COR. Q-05 y la evidencia 015 acreditan el esquema de firma/historial aplicado por el usuario. La instrucción posterior de adelantar el refinamiento permite incorporar la propuesta 12 como base técnica de planificación y desglosar tareas; no certifica implementación, aceptación HTTP o aprobación arquitectónica.

Fuentes actuales, decisiones y límites: [refinement.md](refinement.md). Documentación propia: [resumen](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/01-Resumen.md), [contrato candidato](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/05-Contratos-Api.md), [inventario/pruebas](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/07-Pruebas.md). Referencia explícita de composición: `openspec/context/multi-repo-context.md`.

### Diseño base acreditado y propuesta técnica

1. Mantener Controller → Service/caso de uso → Repository y los endpoints actuales. Usar la composición modular; el prompt específico prevalece sobre los ejemplos históricos de registros dispersos en Program.cs.
2. En Repository, el predicado canónico ENLASE debe componerse fuera del recorrido de StructuredFilters y no poder sobrescribirse. Reutilizar QueryOptions/parametrización, la misma relación en filas/conteo y documentsOnly. Caracterizar variantes de casing que hoy pueden fallar al convertir el diccionario a OrdinalIgnoreCase.
3. Mapear el contexto acreditado a Values/Meta sin depender de CanDelete. Conservar ID/IdAlmacen y distinguirlo de RowId, inventario y versión.
4. Componer evaluaciones de lectura por acción. Reutilizar reglas sin invocar los preparadores transaccionales de tipología ni escritores/recuperación. La lectura no sustituye la revalidación al ejecutar.
5. Reutilizar MenuActions/RowActions/CellActions/Children y Request de Dynamic UI. El contrato candidato define estados separados y flujos client_event; las URLs de ejecutores pendientes no se inventan. Los campos nuevos se verificarán con JSON serializado y el consumidor antes de aceptar el contrato.
6. Conservar agregados JWT históricos y añadir solo los códigos específicos derivados de flags acreditados. Resolver la vía del maestro general en el inicio directo WF por relación confiable de servidor, sin importar todo el perfil GD por defecto. La concesión DA por gabinete no se transforma en autorización global.
7. Reutilizar catálogo/factory operacional y mecanismos existentes para causa, sanitización y correlación; preservar diferencias HTTP compatibles entre Consulta/operacional. Un error de evaluación no es una denegación funcional ni una concesión.
8. Preparar puertos de firma/historial/versiones/reemplazo con contratos reales de entrada/resultado/error. La revisión `09-Historial-Versiones-Permisos.md` caracteriza fuentes existentes, identidad unsigned, pertenencia gabinete/documento, propietarios y maestros por operación. Los seis permisos de historial están aprobados por Q-05 y sus columnas verificadas en 015; quedan pendientes lectura/emisión, disponibilidad de versionamiento, proveedor/contrato serializado y pruebas. H03 del ejecutor PDF se conserva como dependencia separada; no modificar almacenamiento para resolver este listado.

### Impacto previsto para cerrar el PR Plan

| Repo | Impacto técnico previsto | Dependencia del diseño |
|---|---|---|
| MiApp.DTOs | Contrato aditivo localizado del listado/estados; evaluar cambios opcionales en DTO compartido antes de afectar otros consumidores | Base compatible; publicar antes de sus consumidores. |
| MiApp.Repository | Filtro protegido, lecturas de permisos/propiedad/contexto cuando sean necesarias | DTOs/modelos aplicables; no reglas de negocio ni escritor nuevo. |
| MiApp.Services | Claims, metadata, evaluación/contratos y composición de acciones, elegibilidad compartida de tipología | DTOs, Repository y modelos aplicables. |
| DocuArchi.Api | Fronteras existentes, composición modular y Swagger | Services/DTOs y validación de contratos/errores. |
| MiApp.Models | Ampliar catálogo/modelo existente de contexto para los tres resolutores aprobados | No crear modelo de tabla ni columnas sin estructura y decisión propias. |
| DocuArchiCore | Pruebas, documentación y OpenSpec propios de SCRUM-503 | Integración final después de dependencias, con full_reconstruct/API según el plan definitivo. |

No hay justificación actual para código en Abstractions o React. No se modifica el estado nativo a implementation_required por mera mención de un repo en el prompt: la reconciliación debe acompañar el plan final y su evidencia.

### Decisiones que bloquean su parte dependiente

Q-01 aprobada: añadir resolutores propios de Producción, DocuArchi y Migración. Q-02 aprobada: conservar la política actual de eliminación RA. Q-03 aprobada: permisos propios de firma RA/MIG/COR, denegados por defecto y sin herencia WF/GD; códigos candidatos `ra.firma.digital`, `mig.firma.digital` y `gcor.firma.digital`. Fuentes físicas, SQL y emisión siguen como trabajo técnico; las decisiones aprobadas no se reabren.

### Efectos concretos de Q-01

Decisión Q-04: conservar perfiles/administración actuales en SCRUM-503. La alternativa documental RBAC del documento 10 se difiere a una segunda versión; no ampliar aquí el proveedor RBAC ni migrar concesiones. Q-05 aprueba los seis campos de historial; el usuario aplicó los scripts de firma/historial y la evidencia 015 verificó las nueve columnas. No repetir ALTER ni confundir estructura presente con emisión/backend implementados.

- Ampliar el catálogo/modelo de resolución de ContextoDocumental y registrar resolutores sobre sus interfaces existentes. No crear un segundo listado ni una política genérica que conceda acceso por el nombre del módulo.
- Acreditar en cada recorrido actor/relaciones, documento o referencia de entrada y gabinete desde fuentes propias. Los campos de entrada definitivos se fijarán tras caracterizar esas fuentes; no se inventan tablas de Producción/Migración ni se acepta un gabinete del cliente como autorización.
- DocuArchi reutiliza sus políticas de acceso/consulta existentes y la identidad DA acreditada; su resolución no redefine permisos por usuario/grupo y gabinete.
- Conservar la compatibilidad del alias SourceModule=PRODUCCION bajo ResolutionSource=RADICACION. La nueva resolución explícita de Producción tendrá su propio recorrido, sin cambiar silenciosamente el alias histórico.
- CONSULTA sigue siendo modo de lectura, separado del origen de resolución. Resolver un nuevo módulo desde Consulta no habilita sus mutaciones.
- El PATCH de tipología WF/RA y los ejecutores de almacenamiento no se amplían por esta aprobación. Cada acción conserva sus permisos, restricciones e integración propios.
- Agregar pruebas de resolución positiva/negativa, cruce de identidades y gabinetes, contextos contradictorios y regresión WF/RA/CONSULTA. React continúa como consumidor de contexto inspeccionado, sin cambios en este prompt backend.

El permiso propio de historial, la identidad de versión, maestros de restaurar/eliminar y reconciliación WF se investigan como cierres técnicos explícitos. No emitir permisos ni presentar una combinación pendiente como entrega completa. No aplicar DDL, concesiones o E2E real de escritura durante el refinamiento.

## Base técnica para el plan de ejecución

El usuario delega adelantar contrato, especificaciones y tareas. Se adopta como base de trabajo la [propuesta 12](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/12-Propuesta-Contrato-Listado-Segun-Frontend.md), contrastada con el consumidor real en 018. Estas decisiones documentales no se etiquetan como aprobaciones funcionales nuevas del usuario ni autorizan escrituras reales. Los límites Q-01..Q-05 se conservan. El [plan y aceptación 13](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/13-Plan-Tareas-Y-Aceptacion.md) y [traspaso frontend 06](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/06-Documento-Tecnico-Frontend.md) concretan entregables y dependencias.

| Decisión | Base de diseño para tareas | Requisitos |
|---|---|---|
| D-01 | Conservar ambas rutas, AppResponses y casing; negociación opcional DocumentActionsVersion ausente/1/2. Versiones no soportadas usan validación/catalogo existente; no exponer acciones v2 al consumidor anterior. | RQ-03/04/11/16 |
| D-02 | Acreditar referencias de cada origen, incluidas clave PR compuesta y MIG sin radicado, antes de implementarlas. Proteger el predicado de servidor en filas y total, conservando ENLASE WF/RA y alias PRODUCCION→RA. | RQ-01/09/13 |
| D-03 | Mantener Id/RowId, Values/Cells, ID/gabinete/origen y Meta.DocumentContext aunque CanDelete=false. No inventar identidades ni propiedades de autorización del cliente. | RQ-02/04 |
| D-04 | Meta.DocumentActions contiene los seis ActionIds de la propuesta 12: Authorized, Eligibility, IntegrationStatus, CanPrepare, CanExecute y ReasonCode. Fallo técnico no concede ni fabrica denegación funcional. | RQ-03/06/10 |
| D-05 | Reutilizar documento_menu, acciones_avanzadas, Children y Request plano. Filtrar por capacidades de cada fila; unión de descriptores no concede todas las filas. Mantener abrir/eliminar y handlers explícitos nuevos sin fallback /action. | RQ-03/04/17 |
| D-06 | Consumir perfiles actuales, nueve campos aprobados y concesiones específicas; conservar agregados históricos sin usarlos para ampliar autoridad. Probar inicios Gestor/WF y renovación realmente disponibles. Sin RBAC nuevo ni ALTER repetidos. | RQ-05/09/14 |
| D-07 | Resolver actor/propiedad por servidor y separar maestros generales y excepciones WF para cada operación; no heredar permisos de una acción a otra. | RQ-06/15 |
| D-08 | Evaluar tipología como lectura y adaptar selección al PATCH exacto SCRUM-500. No extender escritura a GR/PR/DA/MIG por acceso al listado. | RQ-07/08 |
| D-09 | Preparar puertos de firma/historial/reemplazo/versiones sin nuevos escritores; distinguir selección pendiente y ejecutor desconectado. Retirar alta simulada de Agregar y conservar H03 como dependencia externa del reemplazo real. | RQ-10/12/14/15 |
| D-10 | Preservar causa disponible y compatibilidad HTTP/message/Code; diagnóstico seguro correlacionado en Production, con evidencia ERR-01..08 de ejecución. | RQ-11 |
| D-11 | Mantener responsabilidades y DI modular; DTO/modelos primero, Repository/Services después, API e integración Core al final. Reconciliar plan nativo sin crear PRs vacíos ni alterar configuraciones privadas. | RQ-09/12/13 |
| D-12 | Entregar documentación propia y traspaso FE; LEG/DOC/ERR con evidencia vigente. E2E reales supervisadas y resultados propios, separados de inventarios, JSON ficticios y dobles. | RQ-12/16/17 |

La propuesta usa meta.ResponseVersion existente y meta.Metadata para DocumentActionsVersion/ActionsConfigKey, también con cero filas. IncludeConfig=false requiere configuración coincidente en el consumidor; la primera adaptación React mantiene true. Ninguna clave/version de configuración autoriza operaciones. Los DTO compartidos de tabla no necesitan campos documentales nuevos cuando sus diccionarios actuales bastan.
