## Context

- Jira issue key: SCRUM-490
- Jira summary: BE-01 — Corregir el contexto documental de las tres entradas al workbench
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-490

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-ea4b380d859c847a62ea2887876888f8 Fuente: Docs/Architecture/Radicacion/Core/ContextoDocumentalWorkbench/01-BE-contexto-canonico-tres-entradas.md # BE-01 — Corregir el contexto documental de las tres entradas al workbench

Estado: prompt de implementación para un SCRUM independiente aún no asignado. No es una implementación ni aprobación runtime. Dependencia coordinada: [FE-01](02-FE-consumo-contexto-canonico.md).

## ROL ESPERADO

Actúa como arquitecto backend y desarrollador senior .NET. Inspecciona el código implementado, contratos serializados, consumidores React y legado antes de editar. Trabaja en el coordinador D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore y en los hermanos DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository y MiApp.Models únicamente según el delta necesario.

Lee sus AGENTS locales y transporta explícitamente [AGENTS del coordinador](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). No hay herencia automática hacia hermanos.

## OBJETIVO

Entregar un contexto documental autoritativo y coherente después de registrar, tomar un pendiente y recuperar el asignado. Conservar separados ID concreto del trámite, clasificación, dirección, plantilla y tipología seleccionada. Corregir el ID suministrado a tipologías y completar la dirección faltante de la toma, sin ampliar la corrección a otros módulos.

## ALCANCE

Implementar funciones nuevas y modificadas C# de producción en las APIs backend existentes indicadas. Modificar DTOs, servicios y repositorios necesarios para su contrato documental; React se inspecciona como consumidor y se implementa por FE-01.

## CONTEXTO COMPROBADO

El radicado2600466700130 tiene estado302, tarea1116, plantilla67 y tipo_doc_entrante298 FACTURA CONTRATACION SERVICIO. Su tipo_tramite vale1. Son dos conceptos diferentes:298 es la clave del trámite;1 es su clasificación. La lectura HTTP de estado-activo entrega IdTipoTramite1 y nombre de factura. Tipologías V2 devuelve15opciones con298, dos con1 y ocho de TUTELAS con3. Estos datos se reconsultan antes de probar: el radicado existente no es un fixture de mutación.

No se capturó la petición del navegador que mostró TUTELAS. No afirmar que el frontend envió3 como hecho comprobado. El defecto backend confirmado es la confusión entre clasificación e identificación.

Los contratos y pruebas de SCRUM-319 documentaron el mapeo antiguo. Actualizar sus referencias mediante enlaces y revisión de compatibilidad; no presentar una compilación o una prueba que repite ese mapeo como evidencia funcional.

## APIS Y CONTRATO

Conservar rutas, autenticación JWT/claims, métodos, HTTP status y envoltura AppResponses existentes:

    POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1
    POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
    GET  /api/radicacion/pendientes/estado-activo

La toma recibe IdTareaWorkflow opcional compatible; no trasladar el control del trámite o dirección al cliente. Estado activo no recibe un consecutivo: resuelve usuario/plantilla autorizados. El alta conserva su request, ReturnRegistraRadicacion, EstadoAsignacion, Alertas y MetadataOperativa. IdPlantilla del request está marcado JsonIgnore en el DTO actual; no convertirlo en autoridad cliente.

Contrato canónico relevante, ilustrado con el trámite298; nunca fijar estos valores en el código:

    "ContextoDocumental": {
      "IdTipoTramite": 298,
      "TipoPlantillaTramite": "RADICACION ENTRANTE",
      "NombreTramite": "FACTURA CONTRATACION SERVICIO"
    }

Conservar los demás campos documentales existentes. IdTipoTramite debe representar la clave concreta que espera Tipologías V2: id_Tipo_Doc_Entrante para entrante y la clave saliente correspondiente en recorridos salientes existentes. No reemplazar la clasificación persistida tipo_tramite ni modificarla en BD.

TipoPlantillaTramite se obtiene de la dirección persistida: tipo_plantilla_radicado1 se traduce a RADICACION ENTRANTE y2 a RADICACION SALIENTE, conforme al contrato de estado-activo. Valor no soportado no se convierte silenciosamente en entrante. No deducir dirección desde ID de trámite, Interna/Externa o Nuevo/Anexo/Relacionado.

TipoPlantillaId y PlantillaId conservan su significado publicado y valores de su dominio; ninguno recibe298 por conveniencia. El ID de tipología seleccionado, por ejemplo44 Factura, permanece separado del ID de trámite298.

En el alta incorporar ContextoDocumental tipado a partir de los registros confirmados. Inspeccionar los indicadores e identificadores que React necesita para entrada directa al workbench y entregar únicamente hechos que el servidor pueda acreditar. Documentar el camino directo y la recuperación por estado-activo; no fabricar estado0, flags documentales o Workflow cuando la modalidad no los genera. Mantener operativo el fallback existente durante una entrega escalonada.

No cambiar silenciosamente todas las propiedades llamadas IdTipoTramite del sistema: el cambio se limita al contexto documental de estas tres operaciones. Registrar explícitamente la corrección semántica del campo publicado y evidencia de consumidores; si aparece otro consumidor incompatible, resolverlo en diseño antes de implementar una ruptura.

## ARCHIVOS Y RECORRIDO A INSPECCIONAR

Rutas relativas a cada repositorio:

- MiApp.Repository/Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs: actualmente proyecta tde.tipo_tramite AS id_tipo_tramite.
- MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs: IdTipoDocEntrante ya existe; IdTipoTramite usa COALESCE(tde.tipo_tramite,0). Determinar qué consumidores internos requieren cada dato antes de cambiar la proyección.
- MiApp.Services/Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs: mapeo de contexto y dirección.
- MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs: respuesta de toma no asigna TipoPlantillaTramite.
- MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs y MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs: resultado de alta y límites transaccionales.
- MiApp.DTOs/DTOs/Radicacion/Tramite/RegistrarRadicacionEntranteDtos.cs, TomarRadicadoPendienteDtos.cs y RadicacionPendienteEstadoActivoDto.cs.
- DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs y RadicacionPendientesController.cs.
- MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs: el parámetro idTipoTramite filtra la FK concreta de la lista de chequeo. ContextoTipologiaResolverService prioriza un ID explícito positivo.
- React, solo lectura desde este prompt: hooks/useRegistrarRadicacion.ts, hooks/useTomarRadicadoPendiente.ts, services/radicacionPendientes.service.ts y components/CapDocument.tsx, bajo src/modules/radicacion.

Legado de referencia, solo lectura: D:/imagenesda/DocuachiNet/DocuArchiNet. Class_ra_rad_estados_modulo_radicacion.vb obtiene DG_ID_TRAMITE mediante retorna_id_tipo_tramite_radicado; WebServiceRadicacion.asmx.vb y ra_dig_tipos_docum_lista_chequeo.vb usan ese ID en la FK del trámite. Contrastar implementaciones, no copiar su manejo de errores o sesión al backend moderno.

## RESTRICCIONES CRITICAS

- Alcance productivo: corregir APIs existentes y sus DTOs/services/repositorios. Rutas canónicas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/, MiApp.DTOs/DTOs/<Dominio>/<Componente>/, MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/, concretadas arriba.
- Controller delega al servicio/caso de uso, sin SQL ni acceso directo a repositorio. Services no contiene SQL. Repository reutiliza QueryOptions y DapperCrudEngine; no crear un helper paralelo para estas lecturas. DI modular existente, sin composición nueva en Program.cs.
- No acoplar Radicación al repositorio de Tipologías para resolver su contexto. El contexto se obtiene del radicado persistido y su configuración; Tipologías se consulta después por el consumidor existente.
- No cambiar escritura del alta, propietario, consecutivos, fechas, exclusión de activo, transiciones0/1/2, selección ni marcadores Workflow por esta corrección.
- No cambiar filtros de bandeja, terminación, permisos, contratos de carga/almacenamiento, tipologías persistidas o configuración de tipo_doc_entrante. No reparar registros históricos automáticamente.
- No rellenar IDs o direcciones con defaults positivos para evitar el bloqueo. Ante configuración incoherente, conservar un rechazo seguro o contexto no utilizable documentado, sin deshacer de forma ficticia un alta ya confirmada ni permitir que el cliente la repita.
- Conservar estructuras y casing existentes: envoltura success/message/data/meta/errors y DTOs PascalCase. No aplicar una transformación global de JSON para resolver este cambio.
- MySQL actual del equipo de pruebas; sin Docker ni nuevas tareas CI. No imprimir conexiones, credenciales, documentos, JWT o claves de idempotencia. Proteger cambios locales ajenos y registrar su conservación.

## APLICABILIDAD Y CONTRATO DE ERRORES

Tipo: API existente. Modificar el contrato y manejo de errores de las tres operaciones únicamente dentro del alcance descrito.

Scope ERR: existing_api_errors, porque se amplía/corrige el contrato de estas APIs. Leer y aplicar ERR-01 a ERR-08 durante diseño, implementación y pruebas, no solo como texto:

Separar el código público errors[].Code y el mensaje funcional UserMessage del diagnóstico disponible. Conservar message y meta.RequestId. Exigir Sanitizacion antes de truncar; prohibir ex.Message crudo, SQL, secretos, rutas absolutas, stack traces y datos personales/documentales. Publicar solo descripciones controladas.

- ERR-01/02: conservar errors[].Code estable, errors[].UserMessage funcional, significado de message y meta.RequestId. Publicar diagnóstico HTTP útil y sanitizado con Stage, Operation, TechnicalCode y TechnicalDetail disponibles en meta.Metadata, o demostrar equivalencia del mecanismo existente. No inventar causas.
- ERR-03: preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluso resultados fallidos sin excepción. Distinguir causa principal de fallos secundarios de rollback/compensación.
- ERR-04: sanitizar antes de truncar. Prohibidos ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales. Preferir descripciones controladas.
- ERR-05: correlacionar respuesta y logs por requestId; incluir stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente, sin material sensible.
- ERR-06: mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automáticamente.
- ERR-07: inspeccionar consumidores, serializadores y resolución de HTTP status. Exigir evidencia de compatibilidad de message, Code, status, casing y respuesta de éxito. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory o equivalente; no migrar APIs ajenas.
- ERR-08: ejecutar pruebas de contrato HTTP serializado, propagación, sanitización antes del truncado, correlación, Production y compatibilidad. Cubrir causa conocida/desconocida, resultado fallido sin excepción y fallo secundario cuando exista. Un PASS textual no acredita runtime.

Registrar apiErrorReview en architecture-review.json con exactamente ERR-01..08, código/prueba/resultado, hashes actuales, comando y explicación del comportamiento observado. Si falta evidencia no declarar aprobación integral. Documentar el punto en que se confirma el alta y el comportamiento ante fallo posterior de construir contexto: nunca ocultar persistencia ni reintentar una mutación automáticamente.

## LEGIBILIDAD OBLIGATORIA

LEG-NORMA: aplicar Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md, LEG-01 a LEG-08.
LEG-NOMBRES: exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.
LEG-ALCANCE: funciones nuevas y modificadas; mantener Async cuando corresponde, sin renombrado general del histórico intacto.
LEG-XML: documentar con XML útil encima de métodos públicos y privados, interfaces y constructores incluidos primarios. Exigir summary del propósito, param reales no vacíos y returns significativo cuando aplica; describir errores y efectos reales pertinentes.
LEG-EXCEPCIONES: justificar por miembro nombres impuestos por framework, dependencia o contrato compatible; XML sigue obligatorio.
LEG-EVIDENCIA: inspeccionar código y registrar revisión semántica por miembro y SHA256 vigente en architecture-review.json.codeReadabilityReview. El control textual no acredita el significado del código.

## SECUENCIA Y TAREAS

1. Inventariar contrato actual y consumidores; contrastar SQL/proyecciones, DTO, serializador y mapeadores React. Identificar cuándo se confirma cada mutación.
2. Documentar el contrato canónico de las tres entradas y el cambio semántico acotado del ID, incluyendo modalidades con/sin Workflow y respuesta sin activo.
3. Corregir lectura/mapeo de estado activo usando la clave concreta persistida y conservando clasificación para sus consumidores internos.
4. Completar toma con ID concreto y dirección persistida; mantener versión, propietario, plantilla, tarea y transición1→0.
5. Incorporar contexto confirmado en el resultado de alta sin perder campos, estado ni trazabilidad de una mutación ya persistida.
6. Unificar el mapeo canónico donde haya lógica compartida apropiada, mediante interfaz existente o capacidad pequeña propia; no crear un framework de contexto.
7. Ejecutar contrato/regresión/errores/E2E; entregar a FE-01 cuerpos HTTP y commits revisados, contratos y límites.

## PRUEBAS OBLIGATORIAS

- Fixture con ID concreto distinto de clasificación, por ejemplo ID37/clasificación1, y otro trámite de clasificación1 con catálogo diferente. Evitar falsos positivos usando solo ID1.
- Mismo documento: POST alta, GET activo y POST toma después del envío autorizado a pendiente producen igual ID/dirección/nombre/ruta acreditados; no reusar resultados obsoletos.
- Tipologías V2 recibe el ID concreto y devuelve exclusivamente su configuración; no agregar filas ni cambiar el endpoint para disimular un ID incorrecto.
- Entrante/saliente existentes: dirección canónica exacta. Ausente, nula o no soportada no se transforma silenciosamente.
- Caso sin Workflow/modalidad de soporte documental: contexto se resuelve sin fabricar tarea; conservar la política vigente de respuesta y carga.
- Mantener rechazo por propietario/plantilla/activo incompatible, no duplicar tareas ni estados y conservar documentos/relaciones/fechas.
- Contratos anteriores compatibles; el alta conserva ReturnRegistraRadicacion y metadata; revisar clientes frente a propiedad aditiva y semántica corregida.
- HTTP real serializado Production para las tres operaciones, junto con ERR-01..08. No basta probar el objeto C# ni exigir la cadena SQL antigua que causaba el defecto.
- E2E real coordinada con FE-01 sobre un radicado nuevo propio: alta, entrada documental, catálogo, paso a pendiente/toma, reentrada y recuperación del asignado; misma identidad del trámite y dirección en los tres recorridos. Adjuntar un documento propio con tipología válida y verificar su registro, relación y ausencia de efectos inesperados. Acreditar la UI solo si se ejecuta.
- Antes de mutaciones E2E, obtener autorización del usuario para fixture/efectos y verificar disponibilidad del activo; no liberar el radicado0130 ni otro activo automáticamente. No borrar evidencia de rechazos ni repetir POST inciertos: reconciliar primero con BD y claves/intenciones.
- Reutilizar infraestructura de pruebas/host/JWT existente y MySQL local; pruebas aisladas pueden usar esquemas sintéticos propios. Registrar lo que no se pudo ejecutar.

## DOCUMENTACION TECNICA

documentation-local-policy: v1. code-readability-policy: v1.

Al asignar el SCRUM real crear carpeta propia en Docs/Radicacion/Tramite/Core. Convención obligatoria: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/; SCRUM-000 expresa el patrón y no es un ticket real. Documentar 01-Resumen.md, 02-Cambios-Tecnicos.md, contrato/matriz de compatibilidad, 05-Pruebas.md y evidencias. Enlazar esta exploración y las carpetas previas de SCRUM-319,409,485,487; no acumular este cambio en ellas.

Aplicar DOC-01..08: inspección previa, alcance/repositorios explícitos, inventario de APIs/DTOs/interfaces/implementaciones y firmas reales, casos de uso, cuatro diagramas canónicos y adicionales requeridos, convención code_/external_/concept_, trazabilidad y validación estructural Roslyn. Ejecutar validación solo local al final, sin CI; conservar comando, reporte y pendientes. La prueba documental no acredita por sí sola comportamiento completo.

Ubicar documentacion existente y actualizarla con enlaces a la entrega propia; solicitar ruta solo si, después de buscar, no se encuentra una ubicación verificable. Documentar funciones, parametros, retorno y errores. Incluir 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md. Los cuatro diagramas requeridos son Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md, con Mermaid y firmas reales.

Conservar [ApiController], [Authorize] y AppResponses<T>. Controller: no SQL, no acceso directo a repositorios; delegar a service/use case. Contrastar Swagger/OpenAPI con request/response y códigos HTTP existentes. Si se necesita ajustar DI, reutilizar el extension method modular existente: patrón DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs; Program.cs solo mantiene la llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration), sin registros individuales.

Ejecutar build, unit y focal, además de contract/DI/repository según impacto. Realizar inventario local E2E con evidencia antes de extender el arnés de Tools/e2e-agent para los tres recorridos; conservar resultados y justificación del fixture. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible en logs o evidencias.

## CRITERIOS DE ACEPTACION

1. Las tres entradas entregan el mismo trámite concreto y dirección canónica, sin valores fijos.
2. La clasificación persistida y otros IDs conservan su dominio; no hay cambio global de parámetros homónimos.
3. Toma no deja dirección ausente y el alta permite resolver contexto confirmado sin adivinación cliente.
4. La consulta tipológica recibe el ID correcto y devuelve su catálogo/política; no se sustituyen las relaciones configuradas.
5. Regresión, HTTP Production, errores y E2E real documentados; ningún PASS inventado ni garantía absoluta de cero regresión.
6. Entrega backend compatible y coordinada con FE-01; publicación/merge y cierre integral solo cuando corresponda, sin automatizarlos desde este prompt.

## ENTREGABLE FINAL

Archivos y funciones modificados con motivo, contrato antes/después y muestras HTTP sanitizadas; mapa de consumidores, compatibilidad y orden de integración; resultados de pruebas/E2E con registros creados; revisión ERR/LEG/DOC vigente, riesgos y pendientes. Un PASS de prompt-review solo valida instrucciones textuales y no resuelve el incidente. OPSXJ-MANAGED-END:opsxj-prompt-ea4b380d859c847a62ea2887876888f8

## Approach

## Diseño de implementación SCRUM-490

- D-01 / RQ-01: el ID documental es la FK concreta del estado persistido; `tipo_tramite` conserva su clasificación y no se actualiza. La dirección se resuelve exclusivamente desde `tipo_plantilla_radicado` (1 entrante, 2 saliente, otro/nulo sin dirección). El estado usa actualmente una sola columna de FK también en el recorrido saliente; no se inventa una columna saliente en esta tabla.
- D-02 / RQ-02: reutilizar el DTO `RadicacionPendienteContextoDocumentalDto` y un mapeador pequeño de servicio para alta documental/activo/toma. Preservar identidades de plantilla y tipología y los campos anteriores. Los repositorios siguen usando QueryOptions/DapperCrudEngine.
- D-03 / RQ-03: el alta de modalidades backend 2/3 incorpora contexto tipado desde los valores de Q08 confirmados. Repository transporta hechos de persistencia y Services aplica el mapeador común e indicadores documentales. No añadir una consulta posterior de activo que pueda devolver otro documento. La modalidad 1 continúa por Workflow con la tarea/ruta/traspaso existentes: no requiere contexto RADICACION ni estado 0. Preservar el fallo parcial ya implementado, sus datos del alta y el mensaje de no volver a radicar; sólo agregar regresión, sin nueva API de recuperación.
- D-04 / RQ-04: no modificar rutas, autenticación, casing ni semántica de códigos HTTP. La corrección semántica del ID es acotada a estos tres contextos. React se inspecciona como consumidor; su corrección corresponde a FE-01.
- D-05 / RQ-05: aplicar ERR-01..08 en las fronteras afectadas, reutilizando diagnósticos existentes de alta/toma. Estado-activo debe transportar la causa disponible internamente y publicar sólo diagnóstico controlado con correlación. No propagar texto del proveedor ni inventar causas ausentes.
- D-06 / RQ-06: validar con IDs distintos de clasificación, direcciones 1/2/no soportadas, modalidad soporte sin Workflow, contratos HTTP Production y regresión. La E2E real con datos operativos requiere autorización concreta de fixture y efectos; las pruebas MySQL con esquemas sintéticos propios se ejecutan separadamente.
- D-07 / RQ-07: documentar en `Docs/Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench/`, enlazando exploración y SCRUM-319/409/485/487. Evidencia local DOC/LEG/ERR vigente, sin nuevas tareas CI.
- D-08 / RQ-08: trabajar en `.tmp/scrum490-workspaces/` con clones locales independientes actualizados desde origin/main. Conservar índices, ramas y archivos de los checkouts hermanos originales. Core mantiene pruebas y documentación centralizadas. Models/Abstractions son dependencias de contexto. API tiene un delta probado y acotado: diagnóstico seguro del catch de RegistrarEntrante con logger compatible; no hay rutas ni DI nuevos.

La reconstrucción final del workspace aislado terminó con Build/API PASS y dos advertencias de guard/doctor; Restore SKIPPED. Se conservaron reporte, commits y fuentes finales. Esto no sustituye las pruebas runtime ni la E2E operativa pendiente.

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-490-be-01-corregir-el-contexto-documental-de.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contrato aditivo compatible y revisión LEG |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | pruebas SQL/commit y revisión ERR/LEG |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | contrato HTTP y revisión ERR/LEG |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Services | Production y compatibilidad del catch |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | DOC/LEG/ERR, E2E operativa y adopción del plan |

Plan operativo adoptado con autorización explícita del usuario («autorizado», en respuesta a la propuesta de conciliación de SCRUM-490). Se corrige el bootstrap que declaró satélites traceability_only, conservando el original, la propuesta y los hashes en Docs/Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench/Evidencias/ConciliacionPlan. Se mantienen issueKey, changeName y flowRunId. sync.md y orchestration-state.json declaran los cuatro repositorios funcionales y las dependencias del PR Plan. El PR coordinador #761 se recupera con su URL real; no se inventan PRs, checks, merges o aprobaciones. La autorización permite esta adopción puntual; los gates y el orden de dependencias se ejecutan nuevamente sin ForceIncompleteTasks ni desactivar controles.

Orden compatible: publicar primero el DTO aditivo; Repository depende del DTO; Services consume esas proyecciones; API consume el helper del servicio; Core integra pruebas y documentación. Models y Abstractions no tienen delta funcional. Los cuatro commits locales y las bases remotas están en el manifiesto de evidencias; no se presentan como PRs publicados.

## Aclaraciones confirmadas con el usuario

- Modalidad 1: Workflow directo; fuera de la obligación de contexto documental RADICACION. El frontend limpia el contexto y no consulta estado-activo cuando acredita continuidad con tarea/ruta y booleano de traspaso.
- Modalidades 2/3: el contexto documental RADICACION sí requiere clave concreta y dirección. sourceModule=WORKFLOW del panel de documentos no cambia el discriminador de tipologías RADICACION.
- Fallo parcial posterior al commit: preservar el comportamiento backend/frontend existente. No hay defecto nuevo demostrado ni requerimiento de recuperación automática.
- Revisión estática del frontend en D:/imagenesda/React/DocuArchiCore.react, HEAD 0a4bb6a1, con package-lock.json ajeno modificado. No se editó React ni se acreditó ejecución UI.

## Matriz operativa adicional y hallazgo resuelto

Por autorización del usuario se amplió la verificación: duplicidad con activo, flujo 22/nodo inicial 170 distinto de actividad 91, soporte de modalidad 3, Workflow directo de modalidad 1, rechazo de flujo inexistente y descarga física del PDF. Sólo fixtures propios, conservados en pendiente cuando requieren liberar la cuenta; se registraron respuestas y resultados uno a uno. La rama de flujo sin actividad inicial devolvía Code/UserMessage null; se añadió CrearValidacionActividadInicialWorkflow exclusivamente allí, con el mismo 400/message y diagnóstico seguro. No se migra el conjunto de validaciones históricas. Services final: c2a9fb14fb1521f4636d073604aeaa67e004369f. Véanse 08-Matriz-E2E-Operativa.md y evidencias de antes/después; regresión final 280 aprobadas, 0 fallidas y 1 omitida.
